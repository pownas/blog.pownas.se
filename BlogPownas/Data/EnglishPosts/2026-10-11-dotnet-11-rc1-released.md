---
title: .NET 11 RC1 Is Here
date: '2026-10-11T10:48:00+02:00'
translationId: 2026-10-11-dotnet-11-rc1
tags: ["programmering", "csharp", "dotnet", "opentelemetry", "observerbarhet"]
---

.NET 11 RC1 is here: From C# 15 Discriminated Unions to Runtime Async and Built-in Telemetry

The **.NET 11 Release Candidate 1 (RC1)** milestone has been officially released with a so-called *Go-Live license*. This means the framework is now feature-complete, stable, and ready for evaluation in production environments.

For those of you who have followed my blog series on the ecosystem's development—from [The History of .NET (from .NET Framework to .NET 10)](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet) to my preview in [The Story of .NET 11](https://blog.pownas.se/2026/05/31/historien-om-dotnet-11/)—the RC1 release is the perfect checkpoint. We can now see exactly which features make it into the code as **C# 15** becomes the default.

<!--more-->
---

In this article, we'll take a deep dive into the most important new features, illustrate architectural benefits with Mermaid diagrams, and summarize what this means for modern enterprise and government applications.

---

## 1. C# 15: Discriminated Unions and Closed Hierarchies

The single biggest language feature in C# 15 is **Discriminated Unions (`union`)**. In complex domains (for example, case management, finance, or e-services), developers have long had to model state using class inheritance, optional `null` fields, or external enums. This often leads to invalid states in memory.

With `union`, the type and data are combined into a closed structure where the compiler guarantees that **all cases are handled during pattern matching (Exhaustive Pattern Matching)**.

### Code example: Domain modeling for a workflow

```csharp
// C# 15: Definiera ett strikt tillståndsflöde
public union ÄrendeStatus
{
	public record Inkommet(DateTime MottagetDatum, string AvsändareId);
	public record UnderBehandling(string HandläggareId, DateTime Påbörjad);
	public record KompletteringKrävs(string Skäl, DateTime SistaSvarsdatum);
	public record Beslutat(bool Beviljad, string BeslutsDokumentRef, DateTime BeslutsDatum);
}

public class ÄrendeTjänst
{
	public string SkapaNotifikation(ÄrendeStatus status) => status switch
	{
		ÄrendeStatus.Inkommet i 
			=> $"Ärendet mottogs {i.MottagetDatum:yyyy-MM-dd}.",
		ÄrendeStatus.UnderBehandling u 
			=> $"Handläggs av {u.HandläggareId}.",
		ÄrendeStatus.KompletteringKrävs k 
			=> $"Komplettera senast {k.SistaSvarsdatum:yyyy-MM-dd}. Skäl: {k.Skäl}",
		ÄrendeStatus.Beslutat b 
			=> $"Beslut fattat {b.BeslutsDatum:yyyy-MM-dd}. Utfall: {(b.Beviljad ? "Beviljad" : "Avslagen")}" 
		// Om ett nytt fall läggs till i unionen ger kompilatorn ett byggfel här!
	};
}

```

### Comparison: Older patterns vs. C# 15 Unions

```mermaid
graph TD
	subgraph S1["Äldre Mönster: Öppen Klass / Null-fält"]
		A1["Klass: Ärende"] --> B1["Status Enum: Inkommet | Beslutat"]
		A1 --> C1["Property: HandläggareId (nullable)"]
		A1 --> D1["Property: BeslutsDatum (nullable)"]
		A1 -. "Risk" .-> E1["Skapar 'omöjliga' tillstånd: Status=Inkommet men har BeslutsDatum!"]
	end

```

```mermaid
graph TD
	subgraph S2["C# 15: Discriminated Unions"]
		A2["Union: ÄrendeStatus"] --> B2["Record: Inkommet data"]
		A2 --> C2["Record: UnderBehandling data"]
		A2 --> D2["Record: Beslutat data"]
		A2 -. "Kompilatorgaranti" .-> E2["Varje tillstånd äger ENBART sin relevanta data"]
	end

```

---

## 2. Built-in Observability & OpenTelemetry in Libraries

One of the strongest trends since .NET 9 and 10 has been moving monitoring logic from heavy third-party libraries directly into the framework's core. In .NET 11 RC1, we see this in full effect:

1. **`MemoryCache` Metrics:** `IMemoryCache` now has built-in OpenTelemetry metrics (`dotnet.cache.requests`, `dotnet.cache.evictions`). With `TrackStatistics = true`, hit rate and memory pressure are automatically exposed to Prometheus/Grafana.
2. **Declarative tracing via `Microsoft.Extensions.Diagnostics`:** Configure rules for `ActivitySource` and `ActivityListener` through configuration files instead of manual C# code.
3. **Automatic context correlation:** All outgoing HTTP calls and intermediate traces synchronize `TraceId` and `SpanId` according to the W3C Trace Context standard.

```mermaid
sequenceDiagram
	autonumber
	actor Användare
	participant API as ASP.NET Core API
	participant Cache as MemoryCache (OTel)
	participant Ext as Externt API / DB
	participant OTel as OpenTelemetry Collector

	Användare->>API: HTTP POST /ansokan
	Note over API: Activity (TraceId: 0x4bf9) startas
	API->>Cache: GetOrCreate("person_123")
	Cache-->>OTel: Metric: dotnet.cache.requests (Hit/Miss)
	API->>Ext: HTTP GET /person/123 (med traceparent-header)
	Ext-->>API: 200 OK
	API-->>OTel: Exporterar Spans & Logs kopplade till TraceId 0x4bf9
	API-->>Användare: 200 OK (Svar)

```

---

## 3. Runtime Async and performance at the core

In earlier .NET versions, `async/await` relied on the C# compiler generating a complex state machine (struct/class) for every asynchronous method.

In .NET 11, **Runtime Async** is introduced, moving asynchronous execution infrastructure directly into CoreCLR.

```mermaid
flowchart LR
	subgraph Källkod
		Code["async Task<Val> HämtaDataAsync()"]
	end

	subgraph "Tidigare .NET (Kompilator-baserad)"
		Code --> Roslyn1["Roslyn genererar MoveNext() struct"]
		Roslyn1 --> Heap1["Tunga allokeringar & komplexa Stack Traces"]
	end

	subgraph ".NET 11 (Runtime Async)"
		Code --> Roslyn2["Lättviktig IL-instruktion"]
		Roslyn2 --> CoreCLR["CoreCLR hanterar continuation & schemaläggning"]
		CoreCLR --> Perf["Lägre minnes-overhead & renare Stack Traces"]
	end

```

### Benefits in production:

* **Reduced heap allocations:** Fewer short-lived objects burdening the Garbage Collector (GC) in high-call-volume microservices.
* **Clearer stack traces:** Troubleshooting in logs or APM tools shows the actual method calls instead of internally generated `<>c__DisplayClass` structures.

---

## 4. Other important new features in RC1

* **Asynchronous validation in DataAnnotations:** Support for async validation through `AsyncValidationAttribute` and `IAsyncValidatableObject` directly in pipeline data validation, making lookups against external registries easier.
* **New memory streams without copy overhead:** Four new stream types (`ReadOnlyMemoryStream`, `WritableMemoryStream`, `ReadOnlySequenceStream`, `StringStream`) allow reading/writing memory buffers without unnecessary array copying.
* **System.Text.Json extensions:** Built-in support for C# 15 unions, JSON Lines (JSONL), and direct support for IEEE 754 decimal types (`Decimal32`, `Decimal64`, `Decimal128`).
* **Cryptography & transport:** Support for `X25519DiffieHellman` for key exchange, unpadded AES Key Wrap (`EncryptKeyWrap`), and automatic TLS channel binding on Unix/Linux platforms.

---

## Summary: Why upgrade or prepare now?

.NET 11 is an **STS release (Standard-Term Support)** with 2 years of support, making it a great fit for fast-moving teams and modern cloud environments. For organizations with strict governance models, .NET 11 RC1 lays the foundation for what will become the next LTS release (.NET 12).

| Focus area | Benefit of .NET 11 RC1 |
| --- | --- |
| **Code quality** | `union` eliminates invalid states in the domain model and reduces bugs. |
| **Operations & monitoring** | Built-in OpenTelemetry in `MemoryCache` and HTTP simplifies the architecture. |
| **Execution** | Runtime Async provides lower memory allocation and cleaner traceability for errors. |
| **Security** | Modern cryptography APIs and stricter TLS validation directly in Linux containers. |

---

### Relevant sources and further reading

1. **Microsoft Learn:** [What's new in .NET 11 Overview](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/overview)
2. **.NET Blog:** [Announcing .NET 11 Release Candidate 1](https://devblogs.microsoft.com/dotnet/dotnet-11-rc-1/)
3. **InfoQ:** [Microsoft Releases .NET 11 RC1 with Go-Live Support and C# 15](https://www.infoq.com/news/2026/09/dotnet-11-rc-1-release/)
4. **Earlier blog posts by the author:**
* [The History of .NET (from .NET Framework to .NET 10)](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet)
* [The Story of .NET 11](https://blog.pownas.se/2026/05/31/historien-om-dotnet-11/)

```