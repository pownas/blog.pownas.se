---
title: 'The history of .NET 5 – The starting point of the modern era'
date: '2026-05-25T23:57:00+02:00'
translationId: 2026-05-25-historien-om-dotnet-5
tags: ["csharp", "dotnet", "programmering"]
---

This is the second post in my blog series about “The history of .NET.” However, we are skipping the earliest stages of .NET Framework and .NET Core; you can read about those in the first blog post. Instead, we are jumping straight into modern .NET 5.0 and C# 9. This was when modern dotNET (.NET) finally brought everything together in November 2020.

<!--more-->

## The history of .NET 5 – The starting point of the modern era: A complete overview of the platform revolution and C# 9

When Microsoft released .NET 5 at the end of 2020, it marked the end of a long split in the .NET ecosystem and the beginning of something entirely new. After years of parallel development of the Windows-specific **.NET Framework** and the cross-platform **.NET Core**, everything was merged into a single, unified platform.

To avoid confusion with .NET Framework 4.x, version number 4 was skipped entirely and the word “Core” was dropped. All that remained was **.NET 5** – the foundation for all future .NET development.

Although .NET 5 itself has reached its *End of Support* (since it was an STS version, Short Term Support), its architecture, innovations, and language syntax are very much alive today in successors such as .NET 8 and .NET 10. In this blog post, we take a deep dive into the platform updates, the revolutionary language features in C# 9, and what you need to watch out for regarding compatibility and upgrades.

---

## 1. 🚀 The great platform merger

The goal of .NET 5 was to create **one** runtime and **one** framework that works everywhere: web, cloud, desktop, mobile, IoT, and game development.

### 1.1. The end of .NET Framework and .NET Standard?
* **.NET Framework 4.8** became the last version of the old traditional framework. It is still maintained for system security but is no longer developed further.
* **.NET Standard** was effectively replaced by the new **Target Framework Moniker (TFM)** `net5.0`. Instead of figuring out which .NET Standard version your class library needs to support, it is now enough to specify `net5.0` to share code seamlessly among all .NET 5 applications.
	*(Note: If you still need to share code with old .NET Framework applications, `netstandard2.0` is still the way to go.)*

### 1.2. Framework technologies left behind
As part of the transition to the modern architecture, Microsoft chose not to port some older technologies from .NET Framework. If you are migrating older systems, you need to look at modern alternatives:

<div class="table-container" markdown="1" Whiteout-fix>

| Old technology (.NET Framework) | Recommended modern alternative in .NET 5+ |
| :--- | :--- |
| **ASP.NET Web Forms** | ASP.NET Core Blazor or Razor Pages |
| **Windows Communication Foundation (WCF) Server** | gRPC or the community project CoreWCF (officially supported by MS) |
| **Windows Workflow Foundation (WF)** | Elsa Workflows or CoreWF |

</div>

---

## 2. ✍️ Language updates: C# 9 and F# 5

C# 9 and F# 5 were released alongside .NET 5, giving developers powerful tools to cut unnecessary code and write more declaratively.

### 2.1. C# 9 highlights:

#### 2.1.1. Top-Level Statements
Before C# 9, writing a simple line of text to the console required quite a bit of ceremonial code. You needed a `namespace`, a `class Program`, and a cumbersome `static void Main` method.

**Before (Boilerplate):**
```csharp
using System;

namespace MittProgram
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Hej världen!");
		}
	}
}

```

**Starting with C# 9:**

```csharp
using System;

Console.WriteLine("Hej världen!");

```

The compiler automatically creates the underlying class and `Main` method in the background. This makes C# perfect for smaller microservices, Azure Functions, and script-like code.

#### 2.1.2. Records (data-centric types)

The new **`record`** introduced a reference type that is **immutable** by default and uses **value-based equality**. This means that two entirely different objects are considered equal if they contain exactly the same data.

```csharp
// En hel datamodell definierad på en enda rad!
public record Person(string FirstName, string LastName);

var p1 = new Person("Anna", "Andersson");
var p2 = new Person("Anna", "Andersson");

// Värdebaserad jämförelse (kollar innehållet, inte minnesadressen)
Console.WriteLine(p1 == p2); // Skriver ut: True

// Icke-destruktiv mutation via 'with'-uttrycket
var p3 = p1 with { LastName = "Pettersson" };

```

#### 2.1.3. Init-only setters

If you want properties that are read-only after initialization, but still want to use convenient object initializers instead of long constructors, `init` is the solution.

```csharp
public class Produkt
{
	public int Id { get; init; }      // Kan BARA sättas under själva skapandet
	public string Namn { get; set; }  // Kan ändras när som helst
}

var p = new Produkt { Id = 42, Namn = "Bryggkaffe" };
p.Namn = "Espresso"; // OK!
// p.Id = 99;        // KOMPILATORFEL! Går inte att ändra efter initiering.

```

#### 2.1.4. Advanced pattern matching (relational and logical patterns)

Pattern matching in `switch` expressions took a huge leap forward. You can now use logical words such as `and`, `or`, and `not`, in combination with mathematical relational operators (`<`, `>`, `<=`, `>=`).

```csharp
int speed = 110;

string meddelande = speed switch
{
	< 30 => "Kör sakta",
	>= 30 and <= 70 => "Normal hastighet",
	> 70 and not 120 => "Det går undan",
	_ => "Hög eller kritisk hastighet"
};

```

#### 2.1.5. Source Generators

A huge under-the-hood innovation was Source Generators. They let the compiler inspect your code during compilation and generate additional C# code in real time. This has dramatically reduced the need for slow reflection at runtime in modern applications.

### 2.2. What's new in F# 5

F# (the functional language in .NET) also received a major update with F# 5. The biggest new feature was the introduction of **interpolated strings** (like C# and JavaScript), as well as **typed interpolation**, where the format specification is validated directly by the compiler:

```fsharp
let name = "David"
let age = 36
let message = $"%s{name} is %d{age} years old." // Typsäker formatering!

```

---

## 3. ⚡ Performance and runtime improvements

.NET 5 was known as a distinctive “performance release.” Microsoft optimized almost every corner of the runtime:

* **Garbage collection:** Drastically reduced memory allocations and faster thread handling in large server environments.
* **System.Text.Json:** Added built-in support for C# 9 records, handling of circular references, deserialization of quote characters in numbers, and extension methods directly on `HttpClient` (e.g., `GetFromJsonAsync`), eliminating the need to manually stream and convert JSON strings.
* **ValueTask pooling:** Improved asynchronous performance by reusing internal objects in high-performance loops.
* **Single-file apps:** Improved packaging so that the entire application and its dependencies can be compiled into a single executable file (`.exe`), and aggressive *App trimming* that analyzes the code and discards unused binaries to reduce file size.

---

## 4. ⚠️ Things to consider when upgrading (breaking changes)

Migrating an application from .NET Core 3.1 or an older .NET Framework to .NET 5 involves some changes in application behavior that can lead to bugs if you are not prepared. Here are the most important compatibility aspects:

## 5. 🛠️ Critical runtime and library changes

### 5.1. `Thread.Abort` is obsolete

Calls to `Thread.Abort()` in .NET 5 generate a compiler error (or a `PlatformNotSupportedException` at runtime). This is because the method is directly unsafe for thread safety and application stability. You should instead migrate to modern `CancellationToken` patterns.

### 5.2. `BinaryFormatter` is being phased out for security reasons

Due to serious, fundamental security vulnerabilities (where malicious binary data can be exploited to execute arbitrary code on the server), `BinaryFormatter` has been marked obsolete and blocked in many flows. It is strongly recommended to use `System.Text.Json`, `Protobuf`, or `MessagePack`.

### 5.3. The switch to ICU on Windows (globalization)

Previously, .NET on Windows used *National Language Support (NLS)* for globalization features (such as string sorting and culture-specific comparisons). Starting with .NET 5, all operating systems (including Windows) use **ICU (International Components for Unicode)** by default. This can lead to subtle but noticeable differences in how strings are sorted or how characters are compared in your databases and lists.

### 5.4. Built-in WinRT support removed

The runtime’s previous built-in support for calling WinRT APIs (Windows Runtime) was removed in favor of the *C#/WinRT* toolset. This was done to make the .NET runtime itself completely cross-platform and decoupled from Windows’ internal architecture.

### 5.5. Stricter `JsonSerializer`

Deserialization became stricter. For example, non-public or parameterless constructors are ignored by default during deserialization, which can break older DTO structures if they are not annotated or configured correctly.

---

## 🎯 Summary

.NET 5 was about unifying the platform, cutting historical baggage, and giving developers tools to write extremely clean, modern, high-performance code. The features introduced here – especially **records**, **top-level statements**, and the transition to the unified **`net` TFM structure** – laid the entire foundation for the modern golden age we are experiencing today with .NET 8 and beyond.

If you are running older systems, the steps based on .NET 5’s core principles are the most important architectural springboard you can take to future-proof your applications!

---

## The history behind .NET
*In the upcoming parts of the blog series, I plan to dive into the version updates starting in November 2020. The starting point of the modern era, the day .NET 5 and C# 9 were released and changed how we write C# code forever...*

Previous blog post covering the full history of .NET:
* [The story behind .NET](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet)

---

Sources:
* [What's new in .NET 5 (Swedish - Microsoft Learn)](https://learn.microsoft.com/sv-se/dotnet/core/whats-new/dotnet-5)
* [What's new in .NET 5 (English - Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-5)
* [Breaking changes in .NET 5 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/compatibility/5.0)
* [Breaking changes in ASP.NET Core 5 (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/5/overview)
* [.NET and .NET Core release lifecycle (.NET platform support)](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core#lifecycle)

```