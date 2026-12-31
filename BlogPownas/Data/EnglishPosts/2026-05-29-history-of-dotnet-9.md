---
title: 'The history of .NET 9 – The AI age and next-generation caching'
date: '2026-05-29T09:15:00+02:00'
translationId: 2026-05-29-historien-om-dotnet-9
tags: ["csharp", "dotnet", "programmering"]
---

This is the sixth post in my blog series about “The history of .NET.” Today we step into November 2024, when **.NET 9** and **C# 13** were released. As a feature-rich STS version (Standard-Term Support), Microsoft took the platform straight into the AI era while revolutionizing how we handle distributed data with the new HybridCache system. The focus was on smarter thread safety, cloud optimization, and long-awaited language syntax.

<!--more-->

## .NET 9 – The AI age and next-generation caching: A deep dive into C# 13, HybridCache, and MapStaticAssets

After the huge and stable success of .NET 8 (LTS), Microsoft used **.NET 9** to refine its cloud infrastructure, build native support for AI workloads, and solve architectural problems web developers had struggled with for years.

Together with **C# 13**, we finally got dedicated, performance-optimized types for thread synchronization, while the gap between in-memory caching and distributed caching was completely erased with a single line of code.

Here are the most important new features, architectural improvements, and pitfalls you need to know about in the .NET 9 release.

---

## 🚀 1. C# 13 – Smarter code ergonomics and dedicated thread safety

C# 13 focused on performance under the hood and making existing features more flexible in everyday use.

### 1.1. The new Lock object (`System.Threading.Lock`)
Historically, in C# we have always locked threads by using an arbitrary, empty `object` together with the `lock` keyword. C# 13 finally introduced a dedicated **`System.Threading.Lock`** type.

```csharp
public class KassaService
{
	// The new dedicated lock object
	private readonly Lock _orderLock = new();

	public void HanteraBetalning()
	{
		lock (_orderLock)
		{
			// Critical thread-safe code here
		}
	}
}
```
**Why it’s good:** Under the hood, the new lock object uses much more efficient operating system calls, providing better performance, lower overhead, and compiler warnings if you happen to use the object incorrectly.

### 1.2. `params` for all collection types
Before C# 13, the `params` keyword was strictly limited to regular arrays (`params int[] numbers`). Now you can use `params` with pretty much any collection type, including `List<T>`, `IEnumerable<T>`, and especially **`ReadOnlySpan<T>`**. Using it with Span means the compiler can optimize the call so that no heap memory is allocated during the method call!

```csharp
// Now fully valid with List or ReadOnlySpan!
public void PrintWords(params ReadOnlySpan<string> words)
{
	foreach (var word in words)
	{
		Console.WriteLine(word);
	}
}
```

### 1.3. Indexing from the end in object initializers
C# 11 and 12 gave us powerful indexing, but in object initializers we could not count backward from the end of a collection. C# 13 fixed this with the familiar hat character (`^`):

```csharp
var buffer = new MyBuffer
{
	Data = { [^1] = 0xFF } // Sets the last element in the collection directly during initialization!
};
```

---

## 📦 2. HybridCache & MapStaticAssets – The web stack shifts up a gear

ASP.NET Core 9 introduced two huge changes to how we optimize performance and deliver data to users.

### 2.1. Goodbye cache stampedes with `HybridCache`
Previously, we had to choose between the fast `IMemoryCache` (L1 – local memory) or the scalable `IDistributedCache` (L2 – e.g., Redis). Synchronizing these and protecting the database against so-called *cache stampedes* (when a thousand threads try to fetch the same expired data at once) required a lot of code.

The new **`HybridCache`** solves all this in a single line of code:

```csharp
// Combines L1 (local) and L2 (Redis) automatically and includes built-in cache-stampede protection!
var product = await _hybridCache.GetOrCreateAsync($"product-{id}",
	async token => await _db.GetProductAsync(id, token));
```
It also has built-in support for **Tagging**, which lets you clear hundreds of cache instances at the same time by calling a specific tag (e.g., “clear all products in the coffee category”).

### 2.2. Optimized static files with `MapStaticAssets`
Before .NET 9, we used the standard component `app.UseStaticFiles()`. It has now been replaced by **`app.MapStaticAssets()`**. This feature compresses your files in `wwwroot` (with Gzip and Brotli) at build time and adds unique fingerprints (hashes) to the filenames. This lets browsers cache your CSS and JS files forever without users ending up with old code after a new deployment.

---

## 🌐 3. AI muscle and built-in OpenAPI support

### 3.1. Native AI with `TensorPrimitives`
As AI tools and local models have taken off, .NET 9 introduced powerful libraries in `System.Numerics.Tensors`. With the `TensorPrimitives` class, you can now run advanced mathematical vector operations (the foundation of AI models and search algorithms) with direct hardware acceleration through SIMD instructions.

### 3.2. Convenient LINQ treats: `CountBy` and `AggregateBy`
LINQ received some long-awaited additions for aggregating data without unnecessary memory allocations. The most commonly used is `CountBy`, which saves you from having to use a cumbersome `.GroupBy().Select()` to count occurrences:

```csharp
var dances = new List<string> { "Bugg", "Fox", "Bugg", "WCS", "Fox", "Bugg" };

// Quickly counts the occurrences of each element
foreach (var (dance, count) in dances.CountBy(d => d))
{
	Console.WriteLine($"{dance}: {count} times");
}
// Prints: Bugg: 3, Fox: 2, WCS: 1
```

### 3.3. Built-in OpenAPI (Goodbye Swashbuckle)
Microsoft decided to remove the default support for the classic NuGet package *Swashbuckle* from its project templates. Instead, .NET 9 has its own built-in support for OpenAPI metadata, making JSON specification generation much faster and fully integrated with Minimal APIs.

---

## ⚠️ 4. Things to consider when upgrading (critical breaking changes)

When upgrading your projects to .NET 9, take a close look at these points:

### 4.1. `BinaryFormatter` is completely removed (always throws an exception)
The long journey that began in .NET 5 has now reached its final destination. `BinaryFormatter` has been completely removed from the runtime core for security reasons. If you have older libraries that absolutely must perform binary serialization, the code will crash immediately. You *must* migrate to modern alternatives such as `System.Text.Json` or `Protobuf`.

### 4.2. Stricter DI validation in development
When you run your application in `Development` mode, `HostBuilder` will now automatically set `ValidateOnBuild` and `ValidateScopes` to `true`. This means the app will refuse to start if you have incorrectly registered Dependency Injection services (e.g., if you try to inject a *Scoped* service into a *Singleton*).

### 4.3. Changed behavior in `String.Trim`
The `String.Trim(params char[])` overload was changed to `String.Trim(params ReadOnlySpan<char>)`. For most people, the code works exactly as before and you will not notice anything, but this is a binary breaking change that may affect reflection or older linked external libraries.

---

## 🎯 Summary

.NET 9 showed that the platform is ready for future challenges. By solving classic architectural problems with **`HybridCache`** and **`MapStaticAssets`**, and giving developers built-in tools for **AI performance** and cleaner code through **C# 13**, Microsoft cemented the .NET platform’s position as one of the absolute fastest development environments on the market.

---

## The history behind .NET

*In the next – and for now final – part of our journey, we step into November 2025. It is time to talk about the fresh-off-the-press .NET 10 (LTS). We will take a deep dive into how C# 14, improved source generation, and the introduction of Central Package Management (CPM) set entirely new standards for large-scale system architecture and microservice management...*

Earlier posts in the blog series:

* [The story behind .NET](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet)
* [The history of .NET 5 – The starting point of the modern era](https://blog.pownas.se/2026/05/25/historien-om-dotnet-5)
* [The history of .NET 6 – The mature LTS version](https://blog.pownas.se/2026/05/26/historien-om-dotnet-6)
* [The history of .NET 7 – Focused on extreme performance and innovation](https://blog.pownas.se/2026/05/27/historien-om-dotnet-7)
* [The history of .NET 8 – The fully realized Cloud Native platform](https://blog.pownas.se/2026/05/28/historien-om-dotnet-8)

---

Sources:

* [What's new in .NET 9 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9/overview)
* [What's new in C# 13 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13)
* [Breaking changes in .NET 9](https://learn.microsoft.com/en-us/dotnet/core/compatibility/9.0)
* [Breaking changes in ASP.NET Core 9 (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/9/overview)
* [HybridCache is now GA (.NET Blog)](https://devblogs.microsoft.com/dotnet/hybrid-cache-is-now-ga/)
