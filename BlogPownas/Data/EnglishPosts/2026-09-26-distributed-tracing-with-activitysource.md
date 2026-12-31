---
title: 'Distributed Tracing in C# with ActivitySource: W3C Trace Context from Web API to Workers'
date: '2026-09-26T06:00:00+02:00'
translationId: 2026-09-26-distribuerad-sparning-med-activitysource
tags: ["programmering", "csharp", "dotnet", "opentelemetry", "observerbarhet"]
---

When a flow passes through a Web API, a message queue, an outbox, and several workers, reading one log at a time isn't enough. With distributed tracing, we can follow work across multiple processes and see where time is spent or where an error occurs.

This article shows how to use .NET's `ActivitySource` together with OpenTelemetry and W3C Trace Context. We'll go from the basic concepts to propagation over HTTP and message queues, and clearly distinguish a `trace-id` from a custom `X-Correlation-ID`.

<!--more-->
---

## 1. The basic model: trace, Activity, and IDs

A **trace** is the entire connected piece of work, for example processing an order from an HTTP call to the final worker. A trace consists of smaller units of work called **spans** in OpenTelemetry. In .NET, a span is represented by `System.Diagnostics.Activity`.

Each Activity normally belongs to the same trace as its parents, but has its own span ID. The parent-child relationships form a tree that can extend across process and system boundaries.

This gives us three IDs that are easy to confuse:

| Concept | Meaning |
| --- | --- |
| `TraceId` | Identifies the overall trace. The same value is normally used in all its spans. |
| `SpanId` | Identifies a single Activity, such as an HTTP call or the work performed by a worker. |
| `ParentSpanId` | Identifies the Activity that started the current one. It is the parent's `SpanId`. |

### Is `TraceId` the same as a correlation ID?

Not automatically. `TraceId` is a field in W3C Trace Context and identifies a technical trace. An `X-Correlation-ID`, on the other hand, is a custom application header whose meaning and format are determined by the system or API contract.

A `TraceId` often works as a correlation key when searching traces and logs. That does not automatically make it the same thing as an incoming `X-Correlation-ID`. If you need both, keep them as separate values and log, for example, `Activity.TraceId` and `correlation.id`. Merge them only if you have explicitly decided that they have the same meaning and meet W3C's requirements for a trace ID.

```text
traceparent:      00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
X-Correlation-ID: 6f9619ff-8b86-d011-b42d-00cf4fc964ff
```

Here, the long hexadecimal value is the trace ID. The GUID is a separate, optional ID for business or API correlation.

An internal `correlation-id` in GUID format is a common and workable choice. Create it once when the case or flow arrives and keep the same value as the work is forwarded through queues, retries, and workers. Don't create a new correlation ID in each service. Propagate it separately, for example as `X-Correlation-ID` over HTTP and as a separate message header.

At the same time, let the tracing system manage `TraceId`. A case can involve several traces, for example when a retry or later callback starts a new trace. The GUID then helps you find all related traces, while each W3C `TraceId` identifies one trace. Treat incoming IDs as external data: validate their format and length, and never put personal data or secrets in an ID. Also avoid using these high-cardinality values as metric labels.

Don't use an ordinary `Guid.ToString("D")` directly as a W3C `trace-id`: the D format contains hyphens and is not a valid W3C field. Even if the GUID is written without hyphens, it's better to let the tracing system own `TraceId` and keep the correlation ID separate. That lets retries, sampling, and new traces work without the business ID controlling the tracing lifecycle.

## 2. W3C `traceparent` – the context that travels with the call

`traceparent` is not just a trace ID. It is the W3C Trace Context header that carries information so the next component can continue the trace and create its own span.

traceparent:  
`{version}`-`{trace-id}`-`{parent-id}`-`{trace-flags}`

Example:
```text
traceparent: 00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
```

| Field | Meaning |
| --- | --- |
| `version` | W3C `traceparent` format version. The most common and current version is `00`. |
| `trace-id` | 16 bytes (32 hexadecimal characters), the same throughout the trace unless the trace is explicitly restarted. The all-zero value is invalid. |
| `parent-id` | 8 bytes (16 hexadecimal characters), the ID of the caller's span. It changes when a new component creates and propagates its span. |
| `trace-flags` | Flags. In version `00`, the `01` bit indicates that the caller has marked the trace as sampled; it does not guarantee that all telemetry is stored. |

When the API receives a call with `traceparent`, its tracing instrumentation creates a server Activity with the same `TraceId` and its own `SpanId`. When the API calls another service, the context is propagated with the current span as the parent. Therefore, `trace-id` normally remains unchanged while `parent-id` is replaced along the chain.

In .NET 5 and later, the W3C format is used by default. Let the framework or OpenTelemetry's propagator create and read the header instead of assembling the string yourself.

## 3. `ActivitySource` creates spans – OpenTelemetry collects them

`ActivitySource` is the API your own code uses to create Activities. By itself, it does not register an exporter or backend. To have spans collected, the application needs a listener—usually the OpenTelemetry SDK—that subscribes to the source.

If no listener is listening, `StartActivity()` can return `null`. Therefore, code that sets tags must handle a missing Activity with `activity?.SetTag(...)`. So, adding an `ActivitySource` without registering its name in OpenTelemetry is not enough to get spans out.

A simplified example for an ASP.NET Core service:

```csharp
builder.Services.AddOpenTelemetry()
	.ConfigureResource(resource => resource.AddService("MyCompany.OrderService"))
	.WithTracing(tracing => tracing
		.AddAspNetCoreInstrumentation()
		.AddHttpClientInstrumentation()
		.AddSource("MyCompany.OrderService")
		.AddOtlpExporter());
```

Install the OpenTelemetry packages corresponding to ASP.NET Core instrumentation, `HttpClient` instrumentation, and the OTLP exporter. Also configure where the OTLP exporter should send telemetry. Each worker process needs corresponding SDK configuration and its own `ActivitySource` names registered.

Usually create one source per component or library and reuse it:

```csharp
private static readonly ActivitySource OrderSource = new("MyCompany.OrderService");

public async Task ProcessOrderAsync()
{
	using var activity = OrderSource.StartActivity("order.process");
	activity?.SetTag("order.id", "8472");

	await DoWorkAsync();
}
```

When the Activity is disposed, it ends. OpenTelemetry can then export its duration, status, and tags according to the configuration.

---

## 4. What does DIGG's REST API profile say?

DIGG's REST API Profile 2.0.0 has a specific requirement area for traceability and correlation. For APIs that follow the profile, W3C Trace Context is the interoperable standard between systems:

1. APIs must support W3C tracing and accept incoming `traceparent`.
2. They must propagate tracing information when calling other systems.
3. If `traceparent` is missing, the API must initiate a new trace.
4. The API should include `traceparent` in the HTTP response so the client can use the value for troubleshooting.
5. `tracestate` can be used for organization-specific tracing information. Alternative IDs, such as `X-Correlation-ID` or `X-Request-ID`, can be complementary, but do not replace `traceparent` between systems.

> Always check the version of the profile that applies to your API. In version 2.0.0, `traceparent` is the standardized tracing mechanism; the profile does not describe `X-Correlation-ID` as a fallback that replaces it.

If your application also receives a custom `X-Correlation-ID`, you can save it as a separate tag in the Activity and in logs. Then search by trace ID when troubleshooting a technical trace, and by correlation ID when following a case or business operation.

---

## 5. The flow through a distributed application

Each service creates an Activity for its work. When work crosses a process boundary, the context is sent in the HTTP header or the message metadata. The receiver reads the context and starts its Activity as a child of the Activity that sent the work.

### Vertical overview

The diagram follows the main flow from top to bottom. `TraceId` normally travels through the chain, while each Activity creates its own `SpanId`.

```mermaid
flowchart TD
	Client["Klient"] --> API["Web API<br/>Server-Activity<br/>ny TraceId om traceparent saknas"]
	API --> Producer["Producer-Activity<br/>traceparent + X-Correlation-ID"]
	Producer --> Queue1["Meddelandekö 1"]
	Queue1 --> Worker1["Worker 1<br/>extrahera kontext<br/>starta Consumer-Activity"]
	Worker1 --> Outbox["Outbox<br/>spara payload och kontext atomärt"]
	Outbox --> Dispatcher["Outbox-processor<br/>återställ kontext"]
	Dispatcher --> External["Extern tjänst<br/>HttpClient propagerar traceparent"]
	External --> Inbox["Callback / Inbox"]
	Inbox --> Worker2["Worker 2<br/>extrahera kontext<br/>starta Consumer-Activity"]
	Worker2 --> Queue2["Meddelandekö 2"]
	Queue2 --> Worker3["Worker 3<br/>extrahera kontext<br/>starta Consumer-Activity"]
```

A callback continues the same trace only if the external service propagates the tracing context. Otherwise, the callback starts a new trace; if needed, use an `ActivityLink` to connect the flows.

### Sequence diagram

A sequence diagram showing how tracing context flows through a distributed application:

```mermaid
sequenceDiagram
	autonumber
	actor Client as Klient / Konsument
	participant API as Web API
	participant Q1 as Meddelandekö 1
	participant W1 as Worker 1
	participant Outbox as Outbox MQ
	participant Ext as Extern Tjänst
	participant Inbox as Inbox MQ
	participant W2 as Worker 2
	participant Q2 as Meddelandekö 2
	participant W3 as Worker 3

	Client->>API: HTTP POST (traceparent och eventuellt X-Correlation-ID)
	Note over API: Server-Activity skapas.<br/>Nytt TraceId om traceparent saknas.
	API-->>Client: 202 Accepted (traceparent enligt DIGG-profilens rekommendation)
	API->>Q1: Publicera meddelande med kontext från Producer-Activity

	Q1->>W1: Konsumera meddelande med traceparent
	Note over W1: Extrahera kontext och starta<br/>Consumer-Activity som barn
	W1->>Outbox: Spara payload och spårningsheaders atomärt

	Outbox->>Ext: HTTP-anrop där HttpClient propagerar kontexten
	Ext-->>Inbox: Callback eller händelse med sin traceparent

	Inbox->>W2: Konsumera från Inbox
	Note over W2: Extrahera kontext och starta<br/>Consumer-Activity som barn
	W2->>Q2: Publicera meddelande med ny Producer-kontext

	Q2->>W3: Konsumera meddelande
	Note over W3: Extrahera kontext, starta Activity,<br/>utför arbete och avsluta den
```

If the external service does not propagate context in its callback, the callback cannot automatically continue the same trace. It may then become a new trace; if the relationship still needs to be visible, the new Activity can be linked to the original context with an `ActivityLink`.

## 6. Implementation in C#

The examples use OpenTelemetry's text-map propagator to serialize and read `traceparent` and `tracestate`. For a message queue, `headers` are metadata fields on the message; the concrete API type depends on the queue library.

Install the packages `OpenTelemetry.Extensions.Hosting`, `OpenTelemetry.Instrumentation.AspNetCore`, `OpenTelemetry.Instrumentation.Http`, and `OpenTelemetry.Exporter.OpenTelemetryProtocol`. Register instrumentation and the `ActivitySource` used by your own code in each process:

```csharp
builder.Services.AddOpenTelemetry()
	.ConfigureResource(resource => resource.AddService("MyCompany.OrderService"))
	.WithTracing(tracing => tracing
		.AddAspNetCoreInstrumentation()
		.AddHttpClientInstrumentation()
		.AddSource("MyCompany.OrderService")
		.AddOtlpExporter());
```

Configure the OTLP endpoint for your collector or observability backend. Register each custom `ActivitySource` in the process where it is used. ASP.NET Core and `HttpClient` instrumentation create spans for the HTTP server and outgoing HTTP calls, respectively, and normally propagate W3C context automatically.

### Propagate context to a message queue

```csharp
using OpenTelemetry;
using OpenTelemetry.Context.Propagation;
using System.Diagnostics;

public static class TracingHelpers
{
	private static readonly TextMapPropagator Propagator = Propagators.DefaultTextMapPropagator;

	public static void InjectTraceContext(IDictionary<string, string> headers)
	{
		var context = new PropagationContext(Activity.Current?.Context ?? default, Baggage.Current);
		Propagator.Inject(context, headers, static (carrier, key, value) => carrier[key] = value);
	}

	public static ActivityContext ExtractTraceContext(IReadOnlyDictionary<string, string> headers)
	{
		var context = Propagator.Extract(default, headers, static (carrier, key) =>
			carrier.TryGetValue(key, out var value) ? new[] { value } : Array.Empty<string>());

		return context.ActivityContext;
	}
}
```

Create the headers dictionary with case-insensitive keys, because HTTP header names are case-insensitive. Adapt injection and extraction to the queue library's header format. The propagator handles the W3C format and invalid incoming values; don't build `traceparent` yourself through string concatenation.

---

### Step 1: Web API – receive and respond with tracing context

ASP.NET Core creates a server Activity for HTTP calls when tracing is enabled. Incoming `traceparent` is handled by the tracing instrumentation. Earlier middleware can validate an incoming `X-Correlation-ID` and put it in `HttpContext.Items`. The following example reuses that value, otherwise the active trace's ID, and creates a GUID only if neither exists:

```csharp
public class DiggTracingMiddleware
{
	private readonly RequestDelegate _next;

	public DiggTracingMiddleware(RequestDelegate next) => _next = next;

	public async Task InvokeAsync(HttpContext context)
	{
		var activity = Activity.Current;
		var correlationId = context.Items["X-Correlation-ID"]?.ToString()
			?? Activity.Current?.TraceId.ToString()
			?? Guid.NewGuid().ToString("N");

		context.Items["X-Correlation-ID"] = correlationId;
		activity?.SetTag("correlation.id", correlationId);

		context.Response.OnStarting(() =>
		{
			if (activity is { IdFormat: ActivityIdFormat.W3C, Id: { } traceparent })
			{
				context.Response.Headers["traceparent"] = traceparent;
			}

			context.Response.Headers["X-Correlation-ID"] = correlationId;
			return Task.CompletedTask;
		});

		await _next(context);
	}
}
```

`HttpContext.Items` applies only to the current HTTP request. Saving the ID there makes it available to the rest of the request pipeline, but does not automatically send it to a queue or the next service. Therefore, add it separately to the message headers, as in the next example. If clients are allowed to supply `X-Correlation-ID`, validate its format and length before putting it in `Items`.

The header is consistently named `X-Correlation-ID` in the examples. The name `correlation.id` below is intentionally an Activity attribute for trace data, not an alternative header.

If the ID must always be a separate business/case ID, create it before the fallback runs, for example in ingress middleware:

```csharp
context.Items["X-Correlation-ID"] ??= Guid.NewGuid().ToString("N");
```

Then the fallback always prioritizes this ID and `TraceId` remains a separate value. The code below also returns `X-Correlation-ID`; do that only if the API contract should expose it. The `traceparent` response is separate and follows the DIGG profile's recommendation.

With this fallback order, `correlationId` will normally be the same as `TraceId` when an Activity exists and no earlier correlation ID has been set. The GUID fallback is used when neither an earlier ID nor an Activity exists. Such a GUID does not become an `Activity.TraceId` and is not automatically connected to any trace. If the ID is meant to represent a business case across multiple traces, set such an ID first and keep it in `Items` and message headers instead of falling back to `TraceId`.

When the API publishes a message, start a Producer Activity and put both the W3C context and the separate correlation ID in the message metadata:

```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
	private static readonly ActivitySource OrderSource = new("MyCompany.OrderService");
	private readonly IQueueService _queueService;

	public OrdersController(IQueueService queueService) => _queueService = queueService;

	[HttpPost]
	public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
	{
		using var activity = OrderSource.StartActivity("orders.publish", ActivityKind.Producer);

		var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["X-Correlation-ID"] = HttpContext.Items["X-Correlation-ID"]!.ToString()!
		};
		TracingHelpers.InjectTraceContext(headers);

		await _queueService.PublishAsync("queue-1", request, headers);

		return Accepted();
	}
}
```

---

### Step 2: Worker consumes and saves to the outbox

The worker process needs its own registered `ActivitySource`. Read the context from the message and use it as the parent context when starting the Consumer Activity. Then save both the payload and outgoing headers in the same outbox transaction.

```csharp
public class Worker1
{
	private static readonly ActivitySource WorkerSource = new("MyCompany.Services.Worker1");
	private readonly IOutboxRepository _outbox;

	public Worker1(IOutboxRepository outbox) => _outbox = outbox;

	public async Task ProcessQueueMessage(QueueMessage message)
	{
		ActivityContext parentContext = TracingHelpers.ExtractTraceContext(message.Headers);

		using var activity = WorkerSource.StartActivity(
			"Worker1.ProcessMessage",
			ActivityKind.Consumer,
			parentContext);

		activity?.SetTag("message.id", message.Id);

		var outboxHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		TracingHelpers.InjectTraceContext(outboxHeaders);
		if (message.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
		{
			outboxHeaders["X-Correlation-ID"] = correlationId;
		}

		await _outbox.SaveAsync(new OutboxMessage
		{
			Payload = message.Body,
			HeadersJson = JsonSerializer.Serialize(outboxHeaders)
		});
	}
}
```

---

### Step 3: The outbox sends an HTTP call

When the outbox processor later sends the call, it extracts the saved context. `HttpClient` instrumentation creates a client span and propagates its context automatically. The custom GUID is a separate header and must be copied manually:

In a real outbox processor, create `OutboxSource` once as `new ActivitySource("MyCompany.Outbox")` and register it in that process's OpenTelemetry configuration.

```csharp
var parentContext = TracingHelpers.ExtractTraceContext(outboxMessage.Headers);
using var activity = OutboxSource.StartActivity("Outbox.Dispatch", ActivityKind.Internal, parentContext);

using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
if (outboxMessage.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
{
	request.Headers.TryAddWithoutValidation("X-Correlation-ID", correlationId);
}

await httpClient.SendAsync(request);
```

Manually setting `traceparent` on `HttpRequestMessage` is normally unnecessary when `HttpClient` instrumentation is enabled. Without that instrumentation, HTTP propagation must be configured another way.

### Step 4: Inbox and the next worker

When a callback or event arrives in the inbox, follow the same pattern: extract the context and start a Consumer Activity. This continues the same trace only if the sender also propagates the correct context.

```csharp
public class Worker2
{
	private static readonly ActivitySource Worker2Source = new("MyCompany.Services.Worker2");

	public async Task ProcessInboxMessage(InboxMessage message)
	{
		var parentContext = TracingHelpers.ExtractTraceContext(message.Headers);

		using var activity = Worker2Source.StartActivity("Worker2.ProcessInbox", ActivityKind.Consumer, parentContext);

		var queue2Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		TracingHelpers.InjectTraceContext(queue2Headers);
		if (message.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
		{
			queue2Headers["X-Correlation-ID"] = correlationId;
		}

		await _queue2.PublishAsync(message.Body, queue2Headers);
	}
}
```

Worker 3 extracts the context in the same way and ends its Activity when the work is complete:

```csharp
public class Worker3
{
	private static readonly ActivitySource Worker3Source = new("MyCompany.Services.Worker3");

	public async Task CompleteProcess(QueueMessage message)
	{
		var parentContext = TracingHelpers.ExtractTraceContext(message.Headers);

		using var activity = Worker3Source.StartActivity("Worker3.Finalize", ActivityKind.Consumer, parentContext);

		activity?.SetTag("status", "success");
	}
}
```

---

## 7. Logs that can be correlated with traces

A log entry describes an event; a span describes a timed unit of work. To find logs from the right part of a flow, the log needs to be connected to the Activity that was active when the log was written.

With OpenTelemetry's .NET logging provider, the log record's built-in `TraceId`, `SpanId`, and `TraceFlags` are automatically populated from `Activity.Current`, if an Activity exists. The Aspire example uses `AddServiceDefaults()` and `IncludeScopes = true`; its `UseTraceContextLogScope()` also adds `trace_id`, `span_id`, `service.name`, `timestamp_utc`, and `correlation_id` as structured scope values. The worker logs corresponding values directly in its log calls.

| Field | Should it be included? | Recommendation |
| --- | --- | --- |
| `trace_id` | Yes, when the log belongs to a trace. | The OpenTelemetry log provider normally puts it in the log record's trace-context fields. Don't also add a duplicate attribute if you can search by the built-in field. |
| `span_id` | Yes, when the log belongs to a specific span. | Identifies the exact unit of work for the log event. It is normally included automatically by the OpenTelemetry provider. |
| `parent_span_id` | Usually not in every log entry. | It is the span's parent relationship and belongs in trace data. The OpenTelemetry log record does not have `ParentSpanId` as a standard field. Add it as a custom structured field if you need to troubleshoot from ordinary text logs or a system without a trace view. Root spans also lack a meaningful parent. |
| `correlation_id` | Yes, if the application has a separate case/flow ID. | Log it as a separate structured attribute. It can group multiple traces and does not replace `TraceId`. |
| `service.name` | Yes, to distinguish services. | With OpenTelemetry, it should normally be set once as a Resource attribute, not repeated in each log call. A scope can be useful for simpler log output. |
| timestamp | Yes, but normally automatic. | The log provider and OpenTelemetry log record have a timestamp. Don't create an extra `timestamp_utc` unless the format or log receiver needs it. |

Log using structured fields and while the correct Activity is active. With Aspire/OpenTelemetry, it is usually enough to write the application's own fields; the provider connects the log to the Activity:

```csharp
logger.LogInformation(
	"Worker processing job {job_id} with correlation {correlation_id}",
	job.JobId,
	job.CorrelationId);
```

If the logs go to a provider without automatic trace correlation, you can, as in the examples, add `Activity.Current?.TraceId`, `SpanId`, and, if needed, `ParentSpanId` as structured fields. First check how the log receiver maps these fields so they don't end up duplicated beside OpenTelemetry's built-in trace fields. `Activity.Current` is reliable only while the Activity is active; background work must receive its trace context and start its own Activity before logging.

In the `Task.Run` example, `traceparent` is captured before the HTTP request ends. The same principle applies: don't log later using a request Activity that has already ended; instead, propagate the context and create the correct Activity in the background work.

## Sources and further reading

To learn more about these concepts and the underlying standards, see the official sources below:

### Microsoft Learn
* [Distributed Tracing Concepts (.NET)](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-concepts) – Overview of how `ActivitySource` and `Activity` work in .NET.
* [Distributed Tracing Instrumentation Walkthrough](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs) – Official guide to creating and using `ActivitySource` in your own classes and libraries.
* [DistributedContextPropagator API Reference](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.distributedcontextpropagator) – Documentation for the .NET class that handles injecting and extracting W3C headers.

### DIGG (Agency for Digital Government)
* [Traceability and correlation in the REST API profile](https://www.dataportal.se/rest-api-profil/sparbarhet-och-korrelation) – Requirements for `traceparent`, propagation, and alternative identifiers.

### Standards & OpenTelemetry
* [W3C Trace Context Specification](https://www.w3.org/TR/trace-context/) – The official standard for `traceparent` and `tracestate`.
* [OpenTelemetry .NET SDK on GitHub](https://github.com/open-telemetry/opentelemetry-dotnet) – Documentation and exporters for OTLP, Jaeger, Zipkin, and more.

### Logging & code examples
* [API: Program.cs](https://github.com/pownas/AspireAppExampleApiServices/blob/master/AspireApp1.ApiService/Program.cs) – Logs in the API with trace and correlation fields.
* [WorkerService2: Program.cs](https://github.com/pownas/AspireAppExampleApiServices/blob/master/AspireApp1.WorkerService2/Program.cs) – Trace context and log scope when receiving and queueing.
* [WorkerService2: Worker.cs](https://github.com/pownas/AspireAppExampleApiServices/blob/master/AspireApp1.WorkerService2/Worker.cs) – Logs within the worker Activity and forwards context.
* [ServiceDefaults: Extensions.cs](https://github.com/pownas/AspireAppExampleApiServices/blob/master/AspireApp1.ServiceDefaults/Extensions.cs) – OpenTelemetry log provider and `UseTraceContextLogScope()`.
* [Log correlation in OpenTelemetry .NET](https://opentelemetry.io/docs/languages/dotnet/logs/correlation/) – Automatically correlating `TraceId` and `SpanId` with log records.
* [OpenTelemetry Logs Data Model](https://opentelemetry.io/docs/specs/otel/logs/data-model/) – Standard fields in OpenTelemetry log records.
* [Serilog Enrichers for OpenTelemetry / Activity](https://github.com/serilog/serilog-enrichers-span) – How to automatically enrich your Serilog logs with `TraceId` and `SpanId`.
* [SerilogTracing](https://github.com/serilog-tracing/serilog-tracing) – A library for emitting tracing data directly through Serilog.
