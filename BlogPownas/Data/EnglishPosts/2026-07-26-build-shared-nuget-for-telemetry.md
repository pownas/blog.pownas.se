---
title: 'Make Telemetry Easy: Build a Shared NuGet Package for .NET Aspire and OpenTelemetry'
date: '2026-07-26T22:20:00+02:00'
translationId: 2026-07-26-gemensamt-nuget-for-telemetry
tags: ["programmering", "csharp", "dotnet", "arkitektur", "observerbarhet"]
---

Imagine that you lead an organization with around 20 different applications and microservices. You want perfect observability—structured JSON logging, distributed tracing, and performance metrics. But you *don't* want to force every product team to become an expert in OpenTelemetry architecture, Serilog configuration, or DevOps pipelines.

The solution? Build an internal NuGet package (for example, `Company.Telemetry`) that packages your organization's best practices. Best of all, by sticking strictly to .NET standards such as `ILogger` and `Activity`, product teams can log just as they normally do, while our package handles the magic under the hood—whether they run locally with **.NET Aspire** or in production against a central **OpenTelemetry Collector**.

In this blog post, we'll go through exactly how to build this package.

<!--more-->
---

## Why standards win in the long run

The most common mistake when centralizing logging is to introduce custom, proprietary logging libraries or force teams to inject third-party classes into their services. That creates a hard dependency (vendor lock-in) that is painful to get out of.

Instead, by building the package around Microsoft's built-in abstractions, we get the best of both worlds:

* **`ILogger` & `ILogger<T>`:** A standardized interface for application logs.
* **`System.Diagnostics.Activity`:** .NET's equivalent of an OpenTelemetry "Span." Used to trace flows and measure time.
* **Serilog as the engine:** We use Serilog in the background for its powerful "Enrichers" and flexible JSON formatting, but hide it completely from the end user.

---

## The architecture: Local vs. production

To give developers a great experience, we want different behavior depending on the environment:

1. **Local development (Development):** We want the app to communicate seamlessly with **.NET Aspire**. Aspire automatically injects environment variables for OTel endpoints and gives developers a great real-time dashboard for logs and traces.
2. **Test & production (Cloud/On-Prem):** We want to stream binary telemetry via gRPC/OTLP to a central OpenTelemetry Collector (which in turn forwards data to, for example, Elastic, Grafana, Jaeger, or Datadog). We also want to separate ordinary application logs from strict **Audit logs** (security logs).

---

## The implementation: Create your shared package

Create a new class library in .NET and add references to OpenTelemetry, Serilog, and the associated instrumentation. Here's the source code for your central extension method, which product teams will call.

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Collections.Generic;

namespace Company.Telemetry;

public static class TelemetryExtensions
{
	public static WebApplicationBuilder AddCompanyTelemetry(this WebApplicationBuilder builder, string applicationName)
	{
		var isDev = builder.Environment.IsDevelopment();

		// 1. Hantera OTel-ändpunkter dynamiskt
		// I .NET Aspire injiceras "OTEL_EXPORTER_OTLP_ENDPOINT" automatiskt lokalt.
		string otlpEndpoint = isDev
			? Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "http://localhost:4317"
			: builder.Configuration.GetValue<string>("Telemetry:OtlpEndpoint")
			  ?? throw new InvalidOperationException("Måste konfigurera Telemetry:OtlpEndpoint i produktion!");

		var resourceBuilder = ResourceBuilder.CreateDefault()
			.AddService(applicationName)
			.AddTelemetrySdk();

		// 2. Konfigurera Serilog-motorn
		Log.Logger = new LoggerConfiguration()
			.MinimumLevel.Information()
			.MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
			.MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
			.Enrich.FromLogContext()

			// Vanliga apploggar till konsolen
			.WriteTo.Conditional(
				logEvent => !logEvent.Properties.ContainsKey("IsAudit"),
				sink => sink.Console(isDev
					? new Serilog.Formatting.SystemConsole.SystemConsoleThemeFormatter()
					: new Serilog.Formatting.Compact.RenderedCompactJsonFormatter()))

			// Audit-loggar isoleras till en säker fil lokalt som backup
			.WriteTo.Conditional(
				logEvent => logEvent.Properties.ContainsKey("IsAudit"),
				sink => sink.File(new Serilog.Formatting.Compact.CompactJsonFormatter(), "logs/audit/audit-.json"))

			// Skeppa allt centralt via standardiserad OTLP (OpenTelemetry Protocol)
			.WriteTo.OpenTelemetry(options =>
			{
				options.Endpoint = otlpEndpoint;
				options.Protocol = Serilog.Sinks.OpenTelemetry.OtlpProtocol.Grpc;
				options.ResourceAttributes = new Dictionary<string, object> { ["service.name"] = applicationName };
			})
			.CreateLogger();

		builder.Host.UseSerilog();

		// 3. Konfigurera OpenTelemetry (Traces & Metrics)
		builder.Services.AddOpenTelemetry()
			.WithResourceBuilder(resourceBuilder)
			.WithTracing(tracing => tracing
				.AddAspNetCoreInstrumentation(o => o.Filter = (ctx) => !ctx.Request.Path.StartsWithSegments("/health"))
				.AddHttpClientInstrumentation() // Automatisk distribuerad spårning över HTTP
				.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint)))
			.WithMetrics(metrics => metrics
				.AddAspNetCoreInstrumentation()
				.AddHttpClientInstrumentation()
				.AddRuntimeInstrumentation() // CPU, Minne och GC-statistik direkt ur lådan
				.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint)));

		return builder;
	}
}

```

### Handle audit logging securely

To make it easy for developers to write formal audit logs (which require strict traceability) without having to configure Serilog tags manually, we create an extension method on Microsoft's `ILogger`:

```csharp
using Microsoft.Extensions.Logging;

namespace Company.Telemetry;

public static class LoggerExtensions
{
	public static void LogAudit(this ILogger logger, string action, string userId, object details)
	{
		// Vi använder strukturerad loggning för att skicka med IsAudit som metadata
		logger.LogInformation(
			"{@AuditLog} utförd av {UserId}. Aktion: {Action}",
			new { IsAudit = true, Details = details },
			userId,
			action);
	}
}

```

---

## How product teams use the package

For developers on your product team, the implementation is ridiculously simple. They install your internal NuGet package and add **a single line of code** to their `Program.cs`.

```csharp
var builder = WebApplication.CreateBuilder(args);

// Aktiverar Serilog, OpenTelemetry, Aspire-integration och Audit-hantering direkt
builder.AddCompanyTelemetry("BillingServiceAPI");

var app = builder.Build();
// ...

```

When they want to write an ordinary log or start a trace (Span), they just use .NET's own standard classes:

```csharp
// Vanlig applogg - hamnar i rätt flöde tack vare paketet
_logger.LogInformation("Behandlar betalning för order {OrderId}", orderId);

// Skapa en explicit spårning för prestandamätning i t.ex. Aspire Dashboard eller Jaeger/Grafana
using var activity = myActivitySource.StartActivity("ProcessPayment");

```

And when they need to write a formal security log:

```csharp
_logger.LogAudit("RefundIssued", currentUserId, new { Amount = 500, OrderId = orderId });

```

---

## Sources and references for further reading

To learn more about the technology and keep up to date with the latest standards, the following official documentation is recommended:

* **Microsoft Learn - .NET Observability:** [Official guide to logging, metrics, and traces in modern .NET applications](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel).
* **.NET Aspire Telemetry:** [How .NET Aspire handles OpenTelemetry and automatically sets up dashboards](https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/telemetry).
* **OpenTelemetry Standard:** [The official specification for OTLP (OpenTelemetry Protocol)](https://opentelemetry.io/docs/specs/otlp/).
* **Serilog OpenTelemetry Sink:** [Documentation on how Serilog streams structured data directly to an OTel receiver](https://github.com/serilog/serilog-sinks-opentelemetry).

```