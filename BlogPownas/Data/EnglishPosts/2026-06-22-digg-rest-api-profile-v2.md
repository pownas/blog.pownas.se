---
title: 'DIGG’s new REST API profile (v2.0.0): Build modern, traceable, and robust APIs in .NET 10'
date: '2026-06-22T22:24:00+02:00'
translationId: 2026-06-22-digg-rest-api-profil-v2
tags: ["webbutveckling", "wcag", "css", "programmering"]
---

Sweden's public sector is being digitized at a rapid pace, and at the heart of this development is the Agency for Digital Government (DIGG). With the launch of [**REST API profile version 2.0.0**](https://www.dataportal.se/rest-api-profil/om-rest-api-profilen) (now on June 16, 2026), the bar has been raised. The focus has shifted from isolated systems to how APIs interact in large, distributed chains across organizational boundaries.

For those of us building systems in the .NET ecosystem, the timing is perfect. With **.NET 10**, we have powerful built-in tools to meet these new, strict requirements. Here, we'll go through the biggest changes in v2.0.0 (and the stricter requirements introduced in 1.2.0) and look at how to implement them in practice in C#.

<!--more-->
---

## 1. The big news: Traceability across system boundaries

When systems are connected in long chains (Client -> Portal -> Gateway -> Service -> Registry), troubleshooting becomes a nightmare without a common thread. Version 2.0.0 introduces an entirely new chapter with strict requirements for [**traceability and correlation**](https://www.dataportal.se/rest-api-profil/sparbarhet-och-korrelation).

DIGG strongly recommends the industry standard **W3C Trace Context** (the `traceparent` header), with the traditional `X-Correlation-ID` as an approved fallback. This must propagate through your *entire* call chain.

### Implementation in .NET 10 with OpenTelemetry

In .NET 10, distributed tracing is a first-class citizen. We don't need to build our own complex frameworks; instead, we plug in OpenTelemetry and create custom middleware to ensure that we also support X-Correlation-ID for older consumers.

**In `Program.cs`:**

```csharp
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

// Aktivera W3C-spårning och skicka vidare i utgående HTTP-anrop automatiskt
builder.Services.AddOpenTelemetry()
	.WithTracing(tracing => tracing
		.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("MyndighetsAPI-Kunder"))
		.AddAspNetCoreInstrumentation()
		.AddHttpClientInstrumentation());

builder.Services.AddControllers();
var app = builder.Build();

// Registrera vår Digg-middleware (se nedan)
app.UseMiddleware<DiggTraceabilityMiddleware>();
app.MapControllers();
app.Run();

```

**Custom middleware (`DiggTraceabilityMiddleware.cs`):**
This ensures that the ID is logged in a structured way and always returned to the client.

```csharp
public class DiggTraceabilityMiddleware
{
	private readonly RequestDelegate _next;

	public DiggTraceabilityMiddleware(RequestDelegate next) => _next = next;

	public async Task InvokeAsync(HttpContext context, ILogger<DiggTraceabilityMiddleware> logger)
	{
		var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault()
							?? System.Diagnostics.Activity.Current?.TraceId.ToString()
							?? Guid.NewGuid().ToString();

		// Lägg till i logg-scopet så det indexeras i Elastic/Seq
		using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
		{
			context.Response.OnStarting(() =>
			{
				context.Response.Headers.TryAdd("X-Correlation-ID", correlationId);
				return Task.CompletedTask;
			});

			await _next(context);
		}
	}
}

```

---

## 2. Standardized error handling: Welcome RFC 9457

The days when every API had its own unique error format are over. Digg now requires errors to be returned according to **RFC 9457** (which replaces the older RFC 7807), with the Content-Type `application/problem+json`.

### Implementation in C#

ASP.NET Core has built-in support through `ProblemDetails`. If you need to handle validation errors and match the profile perfectly (which requires a specific array for invalid parameters), do this:

```csharp
[ApiController]
[Route("v{version:apiVersion}/[controller]")]
public class AnsokningarController : ControllerBase
{
	[HttpPost]
	public IActionResult SkapaAnsokan([FromBody] AnsokanDto request)
	{
		if (request.Personnummer.Length != 12)
		{
			var problem = new ProblemDetails
			{
				Type = "https://api.dataportal.se/errors/valideringsfel",
				Title = "Felaktigt indata i förfrågan",
				Status = StatusCodes.Status400BadRequest,
				Detail = "Fältet 'personnummer' har felaktigt format.",
				Instance = HttpContext.Request.Path
			};

			// DIGG-specifikt tillägg för valideringsfel
			problem.Extensions.Add("invalid-params", new[]
			{
				new { name = "personnummer", reason = "Måste bestå av 12 siffror" }
			});

			return BadRequest(problem);
		}
		return Ok();
	}
}

```

---

## 3. Order and consistency: Naming and "Collections"

The profile's latest updates have significantly tightened URL structures to enforce predictability:

1. **Collections are always plural:** Use `/kunder`, not `/kund`.
2. **Strict kebab-case:** Multi-word resources must be separated by hyphens, e.g. `/beviljade-ansokningar`. No `camelCase` or `snake_case` in URLs.
3. **Major version only in the URL:** Semantic versioning applies. Minor/Patch versions (which are backward compatible) must *not* change the URL.

In .NET, the easiest way to handle this is with the `Asp.Versioning.Mvc` package:

```csharp
// Accepteras av profilen (GET /v2/kunder/123/bestallningar)
[ApiVersion("2.0")]
[Route("v{version:apiVersion}/kunder")]
public class KunderController : ControllerBase
{
	[HttpGet("{id}/bestallningar")]
	public IActionResult GetBestallningar(int id) { ... }
}

```

---

## 4. UUIDv7: A lifesaver for your databases

One detail in the profile that may seem small but has a huge architectural impact is the update to IETF standards. The standard for unique identifiers now points to **RFC 9562**.

This means we are officially encouraged to stop using `UUIDv4` (completely random GUIDs) and instead use **UUIDv7**.

**Why does this matter?**
Random GUIDs create massive index fragmentation in relational databases (such as SQL Server). UUIDv7 combines a timestamp at the beginning with randomness at the end. They are sequential, which allows the database to sort them efficiently, while remaining globally unique and safe to expose externally. In .NET 10 and newer Entity Framework versions, there is excellent support for generating these directly.

---

## 5. Goodbye XML, hello JSON

The profile now strongly recommends `application/json` (with UTF-8 as the obvious default). Support for XML has been downgraded to an optional MAY requirement. To ensure your .NET API doesn't accidentally return something else, and to enforce `camelCase` as recommended by the profile, add this to your configuration:

```csharp
builder.Services.AddControllers(options =>
{
	// Returnera 406 Not Acceptable om klienten envisas med XML
	options.ReturnHttpNotAcceptable = true;
})
.AddJsonOptions(options =>
{
	options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

```

---

## Summary

Following [DIGG's REST API profile v2.0.0](https://www.dataportal.se/rest-api-profil/om-rest-api-profilen) isn't just about compliance—it's about building robust, modern, and operable systems. By integrating distributed tracing from day one, using RFC-standardized error handling, and letting UUIDv7 save your database indexes, you build APIs that will stand the test of time.

*Tip! When your API is ready, don't forget to run your OpenAPI specification through DIGG's validation service (RAP-LP) to double-check that you meet all MUST requirements.*

🔗 [raplp.digg.se](https://raplp.digg.se/), `RAP-LP` (stands for: `REST API profile Lint Processor`)


---

## Sources and further reading

### 1. DIGG & Sweden's Data Portal

These are the official guidelines from the Agency for Digital Government (DIGG) that dictate the requirements for API development in Sweden's public sector.

* **Sweden's Data Portal – About the REST API profile:**
The profile's main page with changelog and keywords.
🔗 [dataportal.se/rest-api-profil/om-rest-api-profilen](https://www.dataportal.se/sv/rest-api-profil/om-rest-api-profilen)
* **The new traceability and correlation requirements in REST API profile version 2.0.0:**
Detailed description of the new traceability and correlation requirements, including why they matter and how to implement them.
🔗 [dataportal.se/rest-api-profil/sparbarhet-och-korrelation](https://www.dataportal.se/rest-api-profil/sparbarhet-och-korrelation)
* **DIGG's validation tool (RAP-LP):** The service for automatically linting OpenAPI specifications against the profile's MUST requirements.
🔗 [Sweden's Data Portal Github / RAP-LP](https://github.com/diggsweden/rest-api-profil-lint-processor)

### 2. Microsoft & .NET documentation

Official documentation on implementing the underlying concepts in modern .NET applications (C#).

* **Distributed tracing in .NET:** Describes how `System.Diagnostics.Activity` and OpenTelemetry handle W3C Trace Context as an integrated part of the framework.
🔗 [learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing)
* **Error handling in web APIs (Problem Details):** Microsoft's guide to how ASP.NET Core handles `ProblemDetails` to provide standardized error messages.
🔗 [learn.microsoft.com/en-us/aspnet/core/web-api/handle-errors](https://learn.microsoft.com/en-us/aspnet/core/web-api/handle-errors)
* **API Versioning in ASP.NET Core:** Documentation for `Asp.Versioning.Mvc`, which handles how to implement URL-based versioning safely and correctly.
🔗 [github.com/dotnet/aspnet-api-versioning](https://github.com/dotnet/aspnet-api-versioning)
* **UUIDv7 support in .NET:** Documentation for the built-in `Guid.CreateVersion7()` method introduced to create database-friendly, time-ordered identifiers.
🔗 [learn.microsoft.com/en-us/dotnet/api/system.guid.createversion7](https://learn.microsoft.com/en-us/dotnet/api/system.guid.createversion7)

### 3. IETF and W3C standards (RFCs)

The international standards documents that Digg's REST API profile now relies on to future-proof public sector IT infrastructure.

* **W3C Trace Context (Level 3):** The standard that defines the `traceparent` header for distributed tracing.
🔗 [w3.org/TR/trace-context/](https://www.w3.org/TR/trace-context/)
* **RFC 9457 – Problem Details for HTTP APIs:** The replacement for RFC 7807. Defines the format for structuring errors in `application/problem+json`.
🔗 [datatracker.ietf.org/doc/html/rfc9457](https://datatracker.ietf.org/doc/html/rfc9457)
* **RFC 9562 – Universally Unique IDentifiers (UUIDs):** The new standard that introduces UUIDv7 for sequential, time-based unique keys.
🔗 [datatracker.ietf.org/doc/html/rfc9562](https://datatracker.ietf.org/doc/html/rfc9562)
* **RFC 9110 – HTTP Semantics:** The modern, updated rules for HTTP methods (GET, POST, etc.) and status codes.
🔗 [datatracker.ietf.org/doc/html/rfc9110](https://datatracker.ietf.org/doc/html/rfc9110)

### 4. Microsoft & OpenAPI (specifically for .NET 8, 9, and 10)

There has recently been a major and important shift regarding OpenAPI (formerly known as Swagger) in .NET, which is highly relevant if you're building for **.NET 9 or .NET 10**.

Starting with .NET 9, Microsoft phased out the third-party library *Swashbuckle* as the default in its templates, and instead built its own fully integrated (and faster) OpenAPI support directly into the framework through the `Microsoft.AspNetCore.OpenApi` package.

* **Overview of OpenAPI in ASP.NET Core:**
The official entry point for how Microsoft handles OpenAPI today. Describes the differences between the new built-in system and older solutions.
🔗 [learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi)
* **Generate OpenAPI documents with built-in .NET tools:**
This guide shows how to use `Microsoft.AspNetCore.OpenApi` to auto-generate the JSON specification required by DIGG's validation tool (RAP-LP).
🔗 [learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents)
* **Customize the OpenAPI document (Transformers):**
*This is by far the most important link for your implementation!* To meet DIGG's requirements (for example, adding documentation for your `X-Correlation-ID` header on all calls), you need to manipulate the specification. This article explains how to write "Document Transformers" and "Operation Transformers" in .NET.
🔗 [learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi)
* **Swagger UI in .NET (Scalar and third parties):**
Since .NET now only generates the *data* itself (the JSON file) in its built-in solution, you need an interface to explore it visually. Microsoft now often recommends the **Scalar** tool instead of the traditional Swagger UI. This documentation explains how to add that interface.
🔗 [learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi#generate-openapi-documents-at-build-time](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi#generate-openapi-documents-at-build-time)

---

**A hot tip:** Because Digg's Lint tool requires a very precisely designed OpenAPI specification, the new "Transformers" in .NET 10 are invaluable. They let you inject global rules (e.g. that `Content-Type: application/problem+json` is *always* the default for 400 and 500 responses) directly into the C# code, so that your specification always stays perfectly in sync with your code and passes [RAP-LP validation](https://raplp.digg.se/) without a hitch!

