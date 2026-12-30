---
title: 'The history of .NET 8 – The fully realized Cloud Native platform'
date: '2026-05-28T07:01:00+02:00'
translationId: 2026-05-28-historien-om-dotnet-8
tags: ["csharp", "dotnet", "programmering"]
---

This is the fifth post in my blog series about “The history of .NET.” Today we fast-forward to November 2023, when **.NET 8** and **C# 12** burst onto the scene. As a stable LTS release (Long Term Support), it brought Microsoft’s vision for a modern, cross-platform environment together and introduced features that made the platform ready for the cloud architectures and AI of the future. The focus was on “Cloud Native,” full-fledged Blazor, and long-awaited language syntax.

<!--more-->

## .NET 8 – The fully realized Cloud Native platform: A deep dive into C# 12, the Blazor revolution, and Primary Constructors

While .NET 7 served as a fast-moving test bed for new technology (STS), **.NET 8** (LTS) was the version where everything became production-ready at the highest scale. Microsoft’s main focus with this release was **“Cloud Native”** – making .NET applications as small, fast, and resource-efficient as possible to fit perfectly in modern Docker containers and microservice clusters.

Together with **C# 12**, we also got long-awaited ergonomic improvements to the language that dramatically reduced the number of lines of code we need to write in our everyday work.

Here are the biggest new features and pitfalls you need to watch out for in the .NET 8 release.

---

## 🚀 1. C# 12 – Expressive code and cleaner syntax

C# 12 focused on making the language more consistent and removing even more boilerplate that we developers have been annoyed by for years.

### 1.1. Primary Constructors (Primary constructors for everyone!)
In C# 9, primary constructors were introduced exclusively for *records*. C# 12 brought that success to **regular classes and structs**. Now you no longer have to declare private fields and assign them manually in the constructor for Dependency Injection:

```csharp
// Fälten injectas och är tillgängliga i hela klassen direkt!
public class OrderService(IOrderRepository repository, ILogger<OrderService> logger)
{
	public async Task ProcessOrder(int orderId)
	{
		logger.LogInformation($"Processar order {orderId}");
		await repository.MarkAsProcessed(orderId);
	}
}

```

### 1.2. Collection Expressions (unified collections)

Before C# 12, arrays, lists, and spans were created with completely different syntax (`new int[]`, `new List<int>`). Now there is **one** unified way to initialize collections using square brackets (`[]`), and we also got the convenient *spread operator* (`..`) for combining lists.

```csharp
int[] row1 = [1, 2, 3];
List<string> ord = ["kaffe", "kod", "dans"];

// Använd spread-operatorn (..) för att expandera samlingar
int[] combined = [..row1, 4, 5, 6]; // Innehåller: 1, 2, 3, 4, 5, 6

```

### 1.3. Alias any type

You can now use the `using` keyword to create aliases for pretty much any type, including tuples and arrays. It is perfect for tidying up complex data types without having to write an entire class:

```csharp
using Point2D = (int X, int Y); // Skapa ett alias för en tupel

```

---

## 📦 2. Full-fledged Native AOT & cloud optimization

In .NET 7, Ahead-of-Time (AOT) compilation was mostly an experiment for console apps. In .NET 8, it became truly production-ready.

**ASP.NET Core now has full support for Native AOT.** This means you can compile your web API directly into platform-specific machine code. Docker containers for .NET apps went from weighing hundreds of megabytes to being **under 10 MB**, with startup times of a few milliseconds and dramatically reduced memory usage.

### Frozen Collections

For high-performance scenarios, `FrozenDictionary<TKey, TValue>` and `FrozenSet<T>` were introduced. They are optimized for situations where a collection is created once at application startup and then only read (read-only). Reading from a frozen collection is extremely fast compared with a regular `Dictionary`.

---

## 🌐 3. Blazor and Dependency Injection get superpowers

The web and architecture stack received some of its biggest updates in many years.

### 3.1. The new unified Blazor (full-stack Blazor)

Before .NET 8, you had to choose between *Blazor Server* or *Blazor WebAssembly*. .NET 8 erased that boundary completely. You can now mix rendering techniques in the same application:

* **Static Server-Side Rendering (SSR):** Renders plain HTML from the server (fast startup, perfect for public pages).
* **Interactive Auto:** The page starts lightning-fast via Blazor Server, while WebAssembly files are downloaded in the background so the next visit is entirely client-based.

### 3.2. Built-in support for Keyed Services

Finally! After years of relying on third-party libraries such as Autofac, .NET’s built-in Dependency Injection now supports *Keyed Services*. This means you can register several different implementations of the same interface and distinguish them by name (a key):

```csharp
// Registrering i Program.cs
builder.Services.AddKeyedSingleton<ICacheService, RedisCache>("CloudCache");
builder.Services.AddKeyedSingleton<ICacheService, MemoryCache>("LocalCache");

// Användning i en controller/minimal API via [FromKeyedServices]
app.MapGet("/data", ([FromKeyedServices("CloudCache")] ICacheService cache) => {
	// Använder Redis-cachen här
});

```

---

## ⚠️ 4. Things to consider when upgrading (critical breaking changes)

Moving to an LTS version is usually smooth, but .NET 8 has a few sharp edges under the hood:

### 4.1. `System.Text.Json` becomes stricter with hidden fields

To improve performance and prevent security holes during AOT compilation, the JSON serializer has become more strict. For example, `init`-only properties are no longer serialized in the same way if they lack public constructors in more complex hierarchies, and handling circular references requires more explicit configuration.

### 4.2. Changed default behavior for HTTPS ports in Docker

When running .NET 8 in official Ubuntu/Debian-based Docker containers, the default port has changed from port `80` to port `8080`. Microsoft did this so the app could run as a “non-root” user in the container (which is more secure). If you have hard-coded port mappings in your Kubernetes or Docker Compose files, traffic will break unless you update them to `8080`.

### 4.3. DataAnnotations validate more deeply

If you use attributes such as `[Required]` or `[Length]` on complex object hierarchies (nested objects), validation in ASP.NET Core has been tightened. .NET 8 now validates more deeply within objects than before, which can mean that requests that previously “slipped through” suddenly return `400 Bad Request`.

---

## 🎯 Summary

.NET 8 was the version where .NET finally entered the big leagues of modern cloud architectures. By combining **C# 12’s streamlined syntax** with **Native AOT** for the web, **Keyed Services**, and a completely **rebuilt Blazor**, Microsoft gave us the tools required to build lightning-fast, scalable systems with minimal code.

---

## The history behind .NET

*In the next part of our journey, we step into November 2024. It is time to talk about .NET 9 – a release that took the platform straight into the AI age with TensorPrimitives and revolutionized distributed caching with the new, much-anticipated HybridCache system...*

Earlier posts in the blog series:

* [The story behind .NET](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet)
* [The history of .NET 5 – The starting point of the modern era](https://blog.pownas.se/2026/05/25/historien-om-dotnet-5)
* [The history of .NET 6 – The mature LTS version](https://blog.pownas.se/2026/05/26/historien-om-dotnet-6)
* [The history of .NET 7 – Focused on extreme performance and innovation](https://blog.pownas.se/2026/05/27/historien-om-dotnet-7)

---

Sources:

* [What's new in .NET 8 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
* [What's new in C# 12 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12)
* [Breaking changes in .NET 8](https://learn.microsoft.com/en-us/dotnet/core/compatibility/8.0)
* [Breaking changes in ASP.NET Core 8 (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/8/overview)
* [Performance Improvements in .NET 8 (Stephen Toub)](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-8/)

```