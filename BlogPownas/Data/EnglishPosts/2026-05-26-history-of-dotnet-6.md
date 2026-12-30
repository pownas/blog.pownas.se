---
title: 'The history of .NET 6 – The mature LTS version'
date: '2026-05-26T11:37:00+02:00'
translationId: 2026-05-26-historien-om-dotnet-6
tags: ["csharp", "dotnet", "programmering"]
---

This is the third post in my blog series about “The history of .NET.” Here we explore the new features in modern .NET 6.0 and C# 10, released in November 2021. An enormous performance boost in an LTS release that revolutionized web development through the introduction of Minimal APIs.

<!--more-->

## .NET 6 – The mature LTS version: A deep dive into C# 10, Minimal APIs, and Hot Reload

If .NET 5 was the starting point for Microsoft’s new, unified era, **.NET 6** (released at the end of 2021) was the version where everything fell into place, stabilized, and became ready for large-scale production. As an **LTS version** (Long Term Support), it gave businesses the confidence they needed to finally migrate away from the old .NET Framework.

Together with **C# 10**, Microsoft went all the way in removing unnecessary boilerplate and introduced features that fundamentally changed how we build web applications.

Here we cover the biggest new features, performance gains, and hidden pitfalls you need to watch out for when upgrading.

---

## 🚀 1. C# 10 and the new streamlined project templates

C# 10 was released along with .NET 6. If you create a new console app or web project in .NET 6, you are met with a radical change: `Program.cs` contains almost no code at all. This was made possible by three major language features:

### 1.1. Global Usings & Implicit Usings

Tired of having ten lines of `using System;`, `using System.Linq;` at the top of *every* file?

* **Global Usings:** You can now write `global using System.Net.Http;` in a single file, making it available throughout the entire project.
* **Implicit Usings:** The compiler automatically adds the most common namespaces based on the type of project you are running (e.g., web or console).

### 1.2. File-scoped Namespaces

Instead of wrapping your entire class in braces for a namespace (which shifts all your code one indentation level to the right), you can now declare your namespace on a single line with a semicolon.

**Before:**

```csharp
namespace MittProgram
{
	public class Kund { }
}

```

**Starting with C# 10:**

```csharp
namespace MittProgram; // Snyggt, rent och sparar indentation!

public class Kund { }

```

### 1.3. Record Structs

In C# 9, we got `record`, which was a class (reference type) under the hood. C# 10 introduced **`record struct`**, which gives you the same convenient benefits (immutability and value-based equality) but as a **value type** (struct). It is perfect for small, high-performance data structures where you want to avoid heap allocations.

---

## 🌐 2. Minimal APIs – The revolution in web development

This is probably the biggest architectural innovation in ASP.NET Core since its inception. Before .NET 6, you had to create an entire controller architecture with classes, attributes, and injections just to build a simple API endpoint.

With **Minimal APIs**, C# 9’s *Top-level statements* are combined with ASP.NET Core so you can build microservices in just a few lines of code directly in `Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Ett fullt fungerande API-endpoint på en enda rad!
app.MapGet("/api/hallo", () => new { Meddelande = "Hej från Minimal APIs!" });

app.Run();

```

**Why it’s good:** It lets .NET compete with Node.js and Python in how quickly you can set up small, lightweight microservices, while retaining the .NET platform’s incredible performance.

---

## ⚡ 3. Productivity and performance under the hood

.NET 6 pushed the boundaries of how fast an application can run – and how quickly a developer can work.

* **Hot Reload:** No more restarting the application every time you change a line of code or update a Blazor component. With Hot Reload (via Visual Studio or the `dotnet watch` CLI tool), your code changes are applied directly to the running app without losing its current state.
* **Built-in Arm64 support:** .NET 6 introduced full native support for Apple Silicon (M1/M2/M3 chips) and Windows Arm64, giving a huge performance boost to developers running macOS.
* **Dynamic PGO (Profile-Guided Optimization):** The JIT compiler got smarter. It analyzes how your code runs in real time (tier 0) and then recompiles the most frequently used code paths into highly optimized machine code (tier 1).
* **Super-fast FileStream:** The entire `System.IO.FileStream` was rewritten from scratch for Windows, eliminating blocking during asynchronous I/O and making file handling dramatically faster.

---

## ⚠️ 4. Things to consider when upgrading (critical breaking changes)

When migrating a project to .NET 6 from .NET Core 3.1 or .NET 5, there are a few hidden behavioral changes you need to watch out for:

### 4.1. `System.Drawing.Common` becomes Windows-specific! (Important for Docker/Linux)

This is by far the most common pitfall when migrating. If you use `System.Drawing.Common` to generate images, QR codes, or handle graphics on a Linux server (or in a Linux-based Docker container), your code will crash with a `PlatformNotSupportedException` in .NET 6.

* **Solution:** Microsoft recommends migrating to cross-platform libraries such as *ImageSharp*, *SkiaSharp*, or *Microsoft.Maui.Graphics*.

### 4.2. Unhandled errors in `BackgroundService` crash the app

In earlier versions of .NET, a background thread (`BackgroundService` or `IHostedService`) could crash silently without the main application stopping. Starting with .NET 6, background services follow normal error-handling conventions: if a background service throws an unhandled exception, **the entire application shuts down**.

* **Solution:** Make sure you have robust `try-catch` blocks inside your background services’ `ExecuteAsync` methods.

### 4.3. `WebRequest` and `WebClient` are marked obsolete

The old classes `WebRequest`, `WebClient`, and `ServicePoint` are now officially marked `Obsolete`. They are no longer maintained and will be removed completely in future versions.

* **Solution:** Replace them entirely with `HttpClient`.

### 4.4. `IAsyncEnumerable` in System.Text.Json

If you pass an `IAsyncEnumerable<T>` to `JsonSerializer`, .NET 6 will now serialize it asynchronously as a JSON array. This is great for performance, but if your older code expected different behavior, it could break integrations.

---

## 🎯 Summary

While .NET 5 redrew the map, .NET 6 built the highways. With features such as **Minimal APIs**, **Hot Reload**, and the streamlined compiler features in **C# 10**, .NET development became more enjoyable, faster, and more modern than ever.

If you have applications still running on older platforms, upgrading to the latest .NET 10 (with all the new features from .NET 5+) is the best investment you can make for both your system’s performance and your team’s enjoyment of coding!

---

## The history behind .NET

*In the next part of the blog series, we continue our journey into November 2022. That was when .NET 7 and C# 11 were released – a release focused on uncompromising innovation and raw performance. We will take a closer look at how Microsoft cut startup times in the cloud with Native AOT and how we finally got rid of escape characters in JSON thanks to raw string literals...*

Previous post covering the full history of .NET:

* [The story behind .NET](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet)
* [The history of .NET 5 – The starting point of the modern era](https://blog.pownas.se/2026/05/25/historien-om-dotnet-5)

---

Sources:
* [What's new in .NET 6 (Swedish - Microsoft Learn)](https://learn.microsoft.com/sv-se/dotnet/core/whats-new/dotnet-6)
* [What's new in .NET 6 (English - Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-6)
* [Breaking changes in .NET 6 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/compatibility/6.0)
* [Breaking changes in ASP.NET Core 6 (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/6/overview)
* [.NET and .NET Core release lifecycle (.NET platform support)](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core#lifecycle)

```