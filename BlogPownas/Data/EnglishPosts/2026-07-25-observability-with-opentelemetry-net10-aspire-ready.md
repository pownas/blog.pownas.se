---
title: 'Observability with .NET 10 and OpenTelemetry: From Zero to Aspire-Ready'
date: '2026-07-25T12:20:00+02:00'
translationId: 2026-07-25-observerbarhet-med-open-telemetry
tags: ["programmering", "csharp", "dotnet", "arkitektur", "observerbarhet"]
---

Building distributed systems and microservices without proper visibility is like driving a car blindfolded. When something goes wrong, you don't want to frantically search isolated text files on five different servers. You want a coherent story showing *who* made the call, *what* happened, and *why* it took so long.

In .NET 10, **OpenTelemetry (OTel)** is the absolute gold standard for this. It is an open, vendor-neutral standard that lets you collect **Traces**, **Logs**, and **Metrics** without locking yourself into specific platforms such as Datadog or Dynatrace.

In this guide, we'll build a complete, production-ready observability pipeline in .NET 10—from basic architecture to smart enrichers. By the time we're done, your application will be completely ready to plug seamlessly into tools such as the **.NET Aspire Dashboard**.

<!--more-->
---

## The architecture: How everything fits together

Before diving into the code, it's important to understand the flow. Your application creates diagnostic data through .NET's built-in classes. OpenTelemetry listens to these sources, packages the data, and sends it onward over a standardized protocol (OTLP) to your chosen instrumentation tool.

```mermaid
graph TD
	subgraph AppApplication["Your .NET 10 Application"]
		AppCode[Business logic / services]
		AppCode -->|ActivitySource| OTelTrace[OpenTelemetry Tracing]
		AppCode -->|ILogger| OTelLog[OpenTelemetry Logging]
		AppCode -->|Meter / Counter| OTelMetric[OpenTelemetry Metrics]
	end

	subgraph OpenTelemetry Pipeline
		OTelTrace -->|Correlates via TraceId| OTLP[OTLP Exporter]
		OTelLog -->|Includes TraceId & scopes| OTLP
		OTelMetric -->|Aggregates metrics| OTLP
	end

	subgraph Observability["Observability backends"]
		OTLP -->|Sends data| Aspire[Connect directly: .NET Aspire / Jaeger / Prometheus]
	end

	style AppApplication fill:#f9f9f9,stroke:#333,stroke-width:2px
	style OpenTelemetry Pipeline fill:#e1f5fe,stroke:#0288d1,stroke-width:2px
	style Observability fill:#efebe9,stroke:#5d4037,stroke-width:2px

```

### The three pillars we configure:

1. **Traces (Activity):** Draws the timeline. Shows exactly how long each method and external API call takes.
2. **Logs (ILogger):** Tells the story of specific events. Automatically correlated with the current timeline through a unique `TraceId`.
3. **Metrics (Meter):** Shows your application's health over time (for example, orders processed per minute or CPU usage).

---

## Step 1: Skip magic strings – Central diagnostics

Hard-coding the names of your tracing sources throughout the application leads to bugs. We'll create a central, static class to keep track of our sources. This ensures both your business logic and your setup code speak exactly the same language.

Create the file `ApplicationDiagnostics.cs`:

```csharp
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace EnterpriseTelemetry.Diagnostics;

public static class ApplicationDiagnostics
{
	// The service name that identifies us in dashboards
	public const string ServiceName = "EnterpriseOrderApi";
	public const string ServiceVersion = "1.0.0";

	// Our central source for tracing
	public static class Orders
	{
		public const string SourceName = "Enterprise.Orders.Core";
		public static readonly ActivitySource Source = new(SourceName, ServiceVersion);
	}

	// Our central source for performance metrics
	public static class Metrics
	{
		public const string MeterName = "Enterprise.Orders.Metrics";
		public static readonly Meter OrderMeter = new(MeterName, ServiceVersion);

		// Example of a global counter for created orders
		public static readonly Counter<long> OrdersCreatedCounter =
			OrderMeter.CreateCounter<long>("orders.created.count", description: "Total number of orders created");
	}
}

```

### 🔍 What did we just create? (A deep dive into `ApplicationDiagnostics`)

It's easy to get lost among all the new concepts. Let's break down exactly what the class does and why it isn't a built-in standard class:

`ApplicationDiagnostics` is a **custom-developed class** (an architectural pattern). We create it as a "single source of truth" so we don't have hard-coded text strings scattered throughout the application. Under the hood, however, it uses three very important built-in .NET classes from the `System.Diagnostics` namespace:

* **`ActivitySource` (the tracing source):** This is the actual "radio station." It is tightly coupled to OpenTelemetry. When your application does something interesting, we tell this source to start a new activity. By specifying the name `Enterprise.Orders.Core`, OpenTelemetry in `Program.cs` can easily tune in to the right frequency and listen for traces.
* **`Meter` (the meter class):** This is .NET's built-in engine for collecting numerical data over time. It acts as an umbrella or collection point for all your specific performance meters within a domain.
* **`Counter<T>` (the counter):** A specific kind of meter that can only count up (or be reset). Perfect for business events such as *"number of orders placed,"* *"number of emails sent,"* or *"number of failed logins."*

By packaging these in a central class, we get **type safety**. If you misspell a raw text string in a traditional setup, you won't notice until traces are missing from your dashboard. Here, the compiler catches it immediately, before you've even had a chance to run the code.

---

## Step 2: Create middleware for automatic enrichment

For logs and traces to be truly valuable in an enterprise environment, we need to know the *context*—for example, which customer ID (`tenant.id`) or user ID triggered the call.

We'll build custom ASP.NET Core Middleware that uses **Primary Constructors** to extract these claims from the user's token and stamp them on the active trace, as well as in **Baggage** (metadata that is automatically carried in HTTP headers to the next microservice).

Create the file `TelemetryEnrichmentMiddleware.cs`:

```csharp
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using OpenTelemetry;

namespace EnterpriseTelemetry.Middleware;

public class TelemetryEnrichmentMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context)
	{
		// Get the activity that ASP.NET Core already started for this HTTP request
		Activity? currentActivity = Activity.Current;

		if (currentActivity is not null && context.User.Identity?.IsAuthenticated == true)
		{
			// Extract information from the user's claims (for example, from a JWT)
			string? userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			string? tenantId = context.User.FindFirst("tenant_id")?.Value;

			if (userId is not null)
			{
				// Set a local tag (visible on this specific trace)
				currentActivity.SetTag("app.user.id", userId);
				// Set baggage (propagated over the network to the next microservice)
				Baggage.SetBaggage("user.id", userId);
			}

			if (tenantId is not null)
			{
				currentActivity.SetTag("app.tenant.id", tenantId);
				Baggage.SetBaggage("tenant.id", tenantId);
			}
		}

		// Continue to the next step in the application pipeline
		await next(context);
	}
}

```

---

## Step 3: Wire everything together in `Program.cs`

Now we use .NET 10's streamlined builder pattern to configure OpenTelemetry. We enable automatic instrumentation for incoming HTTP calls (`AspNetCore`) and outgoing calls (`HttpClient`), and configure logging and metrics.

Replace the contents of your `Program.cs`:

```csharp
using System.Diagnostics;
using EnterpriseTelemetry.Diagnostics;
using EnterpriseTelemetry.Middleware;
using EnterpriseTelemetry.Services;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure shared resource information for all telemetry
var resourceBuilder = ResourceBuilder.CreateDefault()
	.AddService(ApplicationDiagnostics.ServiceName, serviceVersion: ApplicationDiagnostics.ServiceVersion)
	.AddEnvironmentVariableDetector();

// 2. Configure OpenTelemetry (traces & metrics)
builder.Services.OpenTelemetry()
	.WithResources(res => res.AddResource(resourceBuilder.Build()))
	.WithTracing(tracing =>
	{
		tracing
			.AddSource(ApplicationDiagnostics.Orders.SourceName) // Listen to our custom source
			.AddAspNetCoreInstrumentation(options => options.RecordException = true)
			.AddHttpClientInstrumentation()
			.AddOtlpExporter(); // Sends data through standard OTLP (for example, to the Aspire Dashboard)
	})
	.WithMetrics(metrics =>
	{
		metrics
			.AddMeter(ApplicationDiagnostics.Metrics.MeterName) // Listen to our meter class
			.AddAspNetCoreInstrumentation()
			.AddHttpClientInstrumentation()
			.AddRuntimeInstrumentation() // CPU, memory, and threads at no extra cost
			.AddOtlpExporter();
	});

// 3. Configure OpenTelemetry logging
builder.Logging.ClearProviders(); // Clear the default providers if you want full control
builder.Logging.AddOpenTelemetry(options =>
{
	options.SetResourceBuilder(resourceBuilder);
	options.IncludeFormattedMessage = true;
	options.IncludeScopes = true; // Very important! Includes LogScopes and baggage in the log
	options.ParseStateValues = true;
	options.AddOtlpExporter();
});

// Register our own services
builder.Services.AddScoped<OrderProcessingService>();

var app = builder.Build();

app.UseHttpsRedirection();

// Register our middleware AFTER auth but BEFORE endpoints
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TelemetryEnrichmentMiddleware>();

// Simple endpoint for testing the flow
app.MapPost("/api/orders", async (OrderProcessingService orderContext) =>
{
	var orderId = Guid.NewGuid();
	await orderContext.CreateOrderAsync(orderId);
	return Results.Accepted($"/api/orders/{orderId}", new { Id = orderId });
});

app.Run();

```

---

## Step 4: Use it in your business logic (with Primary Constructors)

Now that the infrastructure is in place, we can focus on writing clean business code. We use a **Primary Constructor** to easily access `ILogger` and retrieve our `ActivitySource` statically for maximum performance.

Create the file `OrderProcessingService.cs`:

```csharp
using System.Diagnostics;
using EnterpriseTelemetry.Diagnostics;

namespace EnterpriseTelemetry.Services;

// A clean class definition thanks to the primary constructor in modern C#
public class OrderProcessingService(ILogger<OrderProcessingService> logger)
{
	public async Task CreateOrderAsync(Guid orderId)
	{
		// Start an activity (span) for this operation.
		// If no dashboard is listening, 'activity' is automatically null, saving CPU and memory.
		using Activity? activity = ApplicationDiagnostics.Orders.Source.StartActivity("CreateOrder");

		// Set searchable tags for the trace
		activity?.SetTag("order.id", orderId.ToString());

		// Write a structured log. TraceId is automatically injected in the background.
		logger.LogInformation("Starting order creation for {OrderId}.", orderId);

		try
		{
			// Simulate validation and database work
			await Task.Delay(80);
			activity?.AddEvent(new ActivityEvent("OrderValidatedInDatabase")); // Timestamped sub-step

			await Task.Delay(40);

			// Increment our global metrics counter
			ApplicationDiagnostics.Metrics.OrdersCreatedCounter.Add(1,
				new KeyValuePair<string, object?>("order.status", "Success"));

			logger.LogInformation("Order {OrderId} was saved successfully.", orderId);
		}
		catch (Exception ex)
		{
			// If something fails, mark the trace as corrupted and log the details
			activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
			activity?.RecordException(ex);

			logger.LogError(ex, "A serious error occurred while creating order {OrderId}.", orderId);
			throw;
		}
	}
}

```

---

## Next step: Connect .NET Aspire

The great thing about this implementation is that you've built the application entirely according to cloud-native standards. You aren't using any proprietary or hard-coded SDKs.

Since we use `.AddOtlpExporter()`, the application listens for standardized environment variables (such as `OTEL_EXPORTER_OTLP_ENDPOINT`). This means that if you later want to add **.NET Aspire** to your solution, you only need to add your project to an Aspire AppHost. Aspire will then automatically inject the correct addresses, and your application will immediately start streaming traces, metrics, and logs directly into the award-winning **Aspire Dashboard** without you needing to change a single line of the code we've just written!

---

## Read more and explore further

To dig even deeper into how .NET's diagnostics engine and OpenTelemetry work, the following official resources are recommended:

* [Microsoft Learn: .NET Observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
* [OpenTelemetry.io: Official documentation for .NET C#](https://opentelemetry.io/docs/languages/net/)
* [Microsoft Learn: Introduction to the .NET Aspire Dashboard](https://www.google.com/search?q=https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/dashboard)
* [Microsoft Learn: Understanding log scopes (Log Scopes) in .NET](https://www.google.com/search?q=https://learn.microsoft.com/en-us/dotnet/core/extensions/logging%3Ftabs%3Dcommand-line%23log-scopes)
