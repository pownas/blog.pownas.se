---
title: 'Get a handle on your code: A guide to OpenTelemetry, Traces, and Spans in .NET 10'
date: '2026-06-16T22:52:00+02:00'
translationId: 2026-06-16-open-telemetry
tags: ["csharp", "dotnet", "programmering"]
---

In modern distributed systems, traditional error logging is rarely enough. When a request from a user passes through an API gateway, two microservices, and a database, and something goes wrong—how do you know where the bottleneck or crash occurred?

The answer is **Observability**, and the industry standard for it is **OpenTelemetry (OTel)**. In this guide, we'll break down the central concepts of *Traces* and *Spans*, and look at how to implement them in .NET 10.

<!--more-->

## What are Traces and Spans?
Before we dive into the code, we need to understand the vocabulary. OpenTelemetry is built around three pillars: Traces, Metrics, and Logs. When we want to follow a request through a system, we look at Traces.
 * **Trace:** A trace represents the entire journey of a specific request or operation through your system. Think of it as a receipt for everything that happened from the moment the user clicked a button until the response was returned.
 * **Span:** A trace consists of one or more spans. A span represents a single logical operation within that trace. It could be a database query, an HTTP call to another service, or a heavy computation in the code.

Each span contains important metadata, such as a start time, end time, status (ok/error), and custom attributes (tags) that help provide context (e.g. user.id or order.id).

### How do they fit together?

When a request comes in, a "Root Span" is started. When that code in turn calls other methods or services, "Child Spans" are created. Together, they form a hierarchical tree, which we can visualize like this:

```mermaid
gantt
	title Example of a trace through a distributed system
	dateFormat X
	axisFormat %s

	section API Gateway
	Root Span (Receive request) :a1, 0, 100

	section Order Service
	Validate order (Child Span 1) :a2, 10, 30
	Save to DB (Child Span 2)  :a3, 30, 80

	section Payment Service
	Charge payment (Child Span 3)     :a4, 40, 75

```

Another way to look at it is through the service hierarchy:

```mermaid
graph TD
	A[Trace: Aggregated request] --> B(Span: API Gateway)
	B --> C(Span: Order Service)
	C --> D(Span: Database - SQL Insert)
	C --> E(Span: Payment Service)
	E --> F(Span: External bank API)

	classDef default fill:#f9f9f9,stroke:#333,stroke-width:2px;
	classDef root fill:#d4edda,stroke:#28a745,stroke-width:2px;
	class A root;

```
## .NET 10 and OpenTelemetry
One of the greatest advantages of .NET is how deeply OpenTelemetry is integrated into the platform. Instead of using a specific OTel SDK to create spans, .NET uses its built-in classes in System.Diagnostics.

In the .NET world, the terminology is a little different, but the concepts are identical:
 * A **Tracer** (OTel) corresponds to an ActivitySource in .NET.
 * A **Span** (OTel) corresponds to an Activity in .NET.

### 1. Setup and configuration
To get started in a new .NET 10 project, you need to add a few NuGet packages. Central Package Management (CPM) is strongly recommended for larger solutions, but the packages you need are:
 * OpenTelemetry.Extensions.Hosting
 * OpenTelemetry.Instrumentation.AspNetCore
 * OpenTelemetry.Instrumentation.Http
 * OpenTelemetry.Exporter.Console *(or OTLP for exporting to systems such as Jaeger, Aspire Dashboard, or Datadog)*

In your Program.cs, set up OpenTelemetry:

```csharp
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// 1. Define the service name and version
var resourceBuilder = ResourceBuilder.CreateDefault()
	.AddService(serviceName: "MyOrderService", serviceVersion: "1.0.0");

// 2. Configure OpenTelemetry
builder.Services.AddOpenTelemetry()
	.WithTracing(tracerProviderBuilder =>
	{
		tracerProviderBuilder
			.SetResourceBuilder(resourceBuilder)
			// Automatically instrument incoming HTTP requests
			.AddAspNetCoreInstrumentation()
			// Automatically instrument outgoing HTTP requests
			.AddHttpClientInstrumentation()
			// Listen for our custom spans
			.AddSource(Telemetry.SourceName)
			// Export to the console for demonstration
			.AddConsoleExporter(); 
	});

var app = builder.Build();

app.MapGet("/order", () => 
{
	// This request automatically gets a root span from ASP.NET Core
	return Results.Ok("Order processed");
});

app.Run();

```
### 2. Create custom Spans in your code
Automatic instrumentation is fantastic, but often you want to add specific business logic to your traces. For this, we create a central ActivitySource and initialize our own Activity objects (spans).
```csharp
using System.Diagnostics;

// Create a central class for our telemetry
public static class Telemetry
{
	public const string SourceName = "MyOrderService.Domain";
	// ActivitySource is the instance that creates our spans
	public static readonly ActivitySource ActivitySource = new(SourceName);
}

public class OrderProcessor
{
	public void ProcessOrder(int orderId, string customerName)
	{
		// Start a new span. It automatically becomes a child span
		// when called from within the context of, for example, an API request.
		using var activity = Telemetry.ActivitySource.StartActivity("ProcessOrder");

		// Add metadata that makes the trace searchable in your monitoring system
		activity?.SetTag("order.id", orderId);
		activity?.SetTag("customer.name", customerName);

		try
		{
			// Add a specific event (log) to the timeline
			activity?.AddEvent(new ActivityEvent("Starting order validation"));

			// Simulate some business logic...
			Thread.Sleep(50); 

			activity?.AddEvent(new ActivityEvent("Order validated and complete"));

			// Mark the trace as successful
			activity?.SetStatus(ActivityStatusCode.Ok);
		}
		catch (Exception ex)
		{
			// If something goes wrong, record the error in the trace
			activity?.SetStatus(ActivityStatusCode.Error, "Processing failed.");
			activity?.RecordException(ex);
			throw;
		}
	}
}

```

## Summary
Introducing OpenTelemetry into your .NET 10 applications isn't just a "nice-to-have"—it's a fundamental architectural decision that enables you to operate and maintain complex systems. By understanding how *Traces* give you the big picture and how *Spans* give you the details, combined with .NET's built-in Activity API, you can build observability in from the start.


## OpenTelemetry – Concepts and standards
These sources confirm the industry standard and how the concepts are defined independently of programming language.
 * [**Traces and Spans (OpenTelemetry Docs)**](https://opentelemetry.io/docs/concepts/signals/traces/)
   Describes the basic concepts of distributed tracing. The source formally defines what a *Trace* and a *Span* are, how they form a hierarchy with parent/child relationships, and how attributes and events work.
 * [**Observability Primer (OpenTelemetry Docs)**](https://opentelemetry.io/docs/concepts/observability-primer/)
   Provides the general theory behind "Observability" and why traditional error logging is not enough in distributed systems and microservices.
 * [**Context Propagation (OpenTelemetry Docs)**](https://opentelemetry.io/docs/concepts/context-propagation/)
   Explains the mechanics of how a "Trace Context" (such as Trace ID and Span ID) is sent between services (often via HTTP headers) to tie the different parts of a request together into a single Trace.

## Microsoft Learn – Implementation in .NET
Microsoft's documentation confirms how the .NET team chose to integrate OpenTelemetry through built-in classes in System.Diagnostics.
 * [**.NET Observability with OpenTelemetry (Microsoft Learn)**](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
   Microsoft's main observability guide. It confirms the central architecture: .NET uses System.Diagnostics to generate telemetry, and OpenTelemetry acts as the "Collector" to export the data.
 * [**Add distributed tracing instrumentation (Microsoft Learn)**](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
   The source for the code examples on creating custom Spans. The guide covers "Best practices" for creating a static ActivitySource and how to use using blocks with StartActivity().
 * [**Distributed tracing in System.Net libraries (Microsoft Learn)**](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/telemetry/tracing)
   Confirms how the framework (such as ASP.NET Core and HttpClient) is already instrumented out of the box, which means automatic instrumentation can capture incoming and outgoing HTTP traffic.

### Terminology: .NET vs OpenTelemetry
Because .NET's tracing API existed before OpenTelemetry became a finished standard, Microsoft uses somewhat different class names. This table (based on the "Add distributed tracing instrumentation" guide above) maps them to each other:
| OpenTelemetry concept | .NET class (System.Diagnostics) | Explanation |
|---|---|---|
| **Tracer** | ActivitySource | The factory/instance that creates and manages your spans. |
| **Span** | Activity | Represents a specific operation and its lifecycle. |
| **Span Attribute** | Activity.SetTag() | Key/value pair for sending metadata (e.g. order ID). |
| **Span Event** | Activity.AddEvent() | A timestamped log event within a specific span. |
