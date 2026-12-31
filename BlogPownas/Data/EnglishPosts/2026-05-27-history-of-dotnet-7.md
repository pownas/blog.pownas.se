---
title: 'The history of .NET 7 – Focused on extreme performance and innovation'
date: '2026-05-27T11:23:00+02:00'
translationId: 2026-05-27-historien-om-dotnet-7
tags: ["csharp", "dotnet", "programmering"]
---

This is the fourth post in my blog series about “The history of .NET.” Today we step into November 2022, when .NET 7 and C# 11 were released. Although it was an STS version (Short Term Support), it became one of the most innovation-packed releases, with Microsoft paving the way for cloud-native micro-performance with Native AOT and built-in enterprise tools.

<!--more-->

## .NET 7 – Faster, smarter, and ready for the cloud: A deep dive into C# 11, Native AOT, and Rate Limiting

If .NET 6 was about stability and establishing the unified platform, **.NET 7** was about raw, uncompromising innovation. Since it was an STS version (supported for 18 months), Microsoft used it to roll out groundbreaking technologies that changed how we optimize our applications in the cloud.

Together with **C# 11**, we finally got solutions to old syntax problems we had struggled with for years, while the web stack was enriched with features that previously required external NuGet packages.

Here we cover the biggest highlights and what you need to watch out for when upgrading.

---

## 🚀 1. C# 11 – Ergonomics and smarter code slimming

C# 11 continued along the established path: making the language more modern, safe, and less time-consuming to write.

### 1.1. Raw String Literals
This is without a doubt one of the most beloved features in C# 11. If you have ever tried to paste a JSON or XML object into a C# string, you know how frustrating it is to have to “escape” all the quotation marks (`\"`).

Now you can use at least three quotation marks (`"""`) at the beginning and end. Everything in between is interpreted exactly as written – including quotation marks and line breaks!

```csharp
// No more complicated escaping of quotation marks!
string json = """
{
	"namn": "Coffee",
	"pris": 39
}
""";

```

If you also combine it with string interpolation (`$$"""`), the number of dollar signs determines how many braces are required to evaluate a variable, making it incredibly easy to generate dynamic JSON.

### 1.2. Required Members

In C# 9 and 10, it became popular to use `init` setters and object initializers instead of long constructors. The problem was that the compiler could not force a developer to actually set a value during initialization.

C# 11 solved this with the **`required`** keyword:

```csharp
public class User
{
	public required string Email { get; init; } // MUST be set during creation
	public string? Name { get; set; }
}

// This works perfectly:
var u1 = new User { Email = "test@pownas.se" };

// COMPILER ERROR! The compiler complains because 'Email' is missing:
// var u2 = new User { Name = "Anna" };

```

### 1.3. List Patterns

Pattern matching took another step forward. You can now match arrays and lists against specific sequences of elements, and even use the “slice operator” (`..`) to match the rest of the list.

```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

if (numbers is [1, 2, .. var remaining])
{
	Console.WriteLine("The list starts with 1 and 2!");
}

```

---

## 📦 2. Native AOT – Goodbye JIT compilation!

The biggest architectural innovation under the hood in .NET 7 was the introduction of **Native AOT (Ahead-Of-Time compilation)** for console applications and standalone services.

Normally, C# code is compiled into an intermediate language (IL), which is then JIT-compiled (Just-In-Time) into machine code as the application starts. With Native AOT, the code is compiled directly into native machine code (e.g., an `.exe` file or Linux binary) at build time.

**Benefits in cloud environments (Docker / Kubernetes):**

* **Lightning-fast startup:** The application starts in fractions of a millisecond because no JIT compiler needs to warm up.
* **Minimal memory footprint:** Since the entire .NET runtime does not need to be loaded into memory, applications are extremely lightweight.
* **No external .NET dependency:** The finished binary is completely standalone and can run on machines without the .NET SDK/Runtime installed.

---

## 🌐 3. ASP.NET Core gets enterprise muscle

The web stack gained two long-awaited features that solved problems where we previously had to rely on third-party solutions:

### 3.1. Built-in Rate Limiting

Protecting your APIs against overload or brute-force attacks has become standard. .NET 7 introduced built-in middleware for *Rate Limiting*. You can easily configure algorithms such as *Fixed Window*, *Sliding Window*, or *Token Bucket* directly in `Program.cs`:

```csharp
builder.Services.AddRateLimiter(options =>
{
	options.AddFixedWindowLimiter("StriktPolicy", opt =>
	{
		opt.PermitLimit = 10; // Maximum of 10 requests
		opt.Window = TimeSpan.FromSeconds(60); // Per minute
	});
});

```

### 3.2. Output Caching (real response caching)

Previously there was *Response Caching*, which basically just sent HTTP headers to the browser. With the new **Output Caching**, API responses are cached directly on the server. You can easily control cache eviction and base the cache on specific query parameters or headers, saving enormous amounts of database resources.

---

## ⚠️ 4. Things to consider when upgrading (breaking changes)

Although .NET 7 has high backward compatibility, there are a few changes that can cause issues when upgrading older systems:

### 4.1. Generic Math changes interfaces

With the introduction of *Generic Math* (the ability to use mathematical operators such as `+` and `-` directly on generic types via `static abstract` members in interfaces), several of the built-in numeric types in .NET were restructured. If you have written your own advanced math libraries or implementations of `IFormattable`, you may run into compilation errors due to conflicts.

### 4.2. Changes to source-generated Regex

.NET 7 introduced a new source generator for regular expressions via the `[GeneratedRegex]` attribute. If you migrate to this, how your Regex is compiled changes, which is great for performance but can in rare cases result in subtle behavioral differences with incorrectly formatted strings.

### 4.3. `BinaryFormatter` is further restricted

The phasing out of the unsafe `BinaryFormatter`, which began in .NET 5, continued in .NET 7. Several internal methods in underlying libraries have completely stopped supporting it, meaning old legacy objects that rely on binary serialization will stop working unless you explicitly enable legacy flags in the `.csproj`.

---

## 🎯 Summary

.NET 7 showed that Microsoft is not afraid to move fast. By introducing **Native AOT**, **Raw String Literals**, and built-in features for **Rate Limiting** and **Output Caching**, they made .NET 7 one of the most exciting versions for cloud-native development.

Although .NET 7 was only a temporary stop on the way to the next major stable point (.NET 8), this was where the foundation for the modern, ultra-fast microservice architecture in C# was cemented!

---

## The history behind .NET

*In the next part of the blog series, we take a step toward the next enormous milestone. It is time to talk about .NET 8 – the fully realized LTS version where the cloud became truly “Cloud Native,” and C# 12 introduced primary constructors for everyone...*

Earlier posts in the blog series:

* [The story behind .NET](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet)
* [The history of .NET 5 – The starting point of the modern era](https://blog.pownas.se/2026/05/25/historien-om-dotnet-5)
* [The history of .NET 6 – The mature LTS version](https://www.google.com/search?q=https://blog.pownas.se/2026/05/26/historien-om-dotnet-6)

---

Sources:

* [What's new in .NET 7 (Swedish - Microsoft Learn)](https://learn.microsoft.com/sv-se/dotnet/core/whats-new/dotnet-7)
* [What's new in .NET 7 (English - Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-7)
* [Breaking changes in .NET 7 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/compatibility/7.0)
* [Breaking changes in ASP.NET Core 7 (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/7/overview)
* [Performance Improvements in .NET 7 (Stephen Toub)](https://devblogs.microsoft.com/dotnet/performance_improvements_in_net_7)
* [.NET and .NET Core release lifecycle (.NET platform support)](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core#lifecycle)
