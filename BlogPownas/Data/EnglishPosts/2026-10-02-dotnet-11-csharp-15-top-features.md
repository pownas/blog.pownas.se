---
title: '.NET 11 & C# 15: The 11 Biggest New Features You Need to Know'
date: '2026-10-02T18:23:00+02:00'
translationId: 2026-10-02-dotnet-11-nyheter
tags: ["programmering", "csharp", "dotnet", "nyheter"]
---

What does .NET 11 mean for us as developers?

With the release of **.NET 11** and **C# 15**, Microsoft continues its long-term investment in two main pillars: **developer productivity** (cleaner syntax and a more powerful type system) and **extreme performance gains under the hood** (without you needing to rewrite your code).

In this article, we'll cover the 11 most important new features from Ed Andersen's popular video walkthrough. We'll look at what each feature means in practice and directly compare what the code looked like **before .NET 11** with how it is written **today**.

<!--more-->
---

* **Based on:** Ed Andersen's walkthrough *"Top 11 New Features in .NET 11"*  
* **Reading time:** about 8 minutes  

## Quick overview & key takeaways

> 💡 **3 quick takeaways:**
> 1. **C# 15 becomes more expressive:** Discriminated Unions (`union`), closed class hierarchies (`closed`), and labeled loops (`break label;`) address old language limitations.
> 2. **ASP.NET Core gets faster and more flexible:** Lightning-fast bypass with `[ShortCircuit]`, built-in Zstandard compression, and asynchronous validation in Minimal APIs.
> 3. **A CoreCLR revolution under the hood:** Async state machines now live directly in the CLR runtime—resulting in cleaner stack traces and lower memory allocations.

---

## 1. Collection Expression Arguments (C# 15)
⏱️ **Timestamp in the clip:** `00:00:06`

### What's new?
Collection expressions (introduced in C# 12 with `[...]`) are evolving in C# 15. You can now pass **constructor arguments** directly inside the brackets. This makes it possible to explicitly set an initial capacity while spreading (`..`) existing elements or adding new ones.

### Why is it useful?
Previously, you had to choose between the cleaner new `[...]` syntax or manually instantiating a `List<T>` with a capacity to avoid memory reallocations. Now you get the best of both worlds!

#### 🔴 Before .NET 11
```csharp
// Previously: either manual capacity OR a collection expression
var list = new List<int>(100);
list.AddRange(existingItems);
list.Add(10);
list.Add(20);
```

#### 🟢 With .NET 11 & C# 15
```csharp
// C# 15: Capacity + spread operator in the same expression!
List<int> list = [capacity: 100, ..existingItems, 10, 20];
```

---

## 2. Built-in Union Types in C# 15
⏱️ **Timestamp in the clip:** `00:01:29`

### What's new?
C# finally gets full-fledged **Discriminated Unions** (sum types) through the `union` keyword. A variable of a union type can contain exactly one of the specified types.

### Why is it useful?
The compiler forces you to handle **all** cases in a `switch` expression (exhaustive pattern matching). If someone adds a new type to the union in the future, you'll immediately get a compile error if you forgot to handle it.

#### 🔴 Before .NET 11
```csharp
// Previously: complex class hierarchies and the need for a default case (_)
public abstract record Result;
public record Success(string Data) : Result;
public record Failure(string Error) : Result;

var msg = result switch {
	Success s => s.Data,
	Failure f => f.Error,
	_ => throw new InvalidOperationException() // Must be included!
};
```

#### 🟢 With .NET 11 & C# 15
```csharp
// C# 15: Clean union declaration and guaranteed exhaustiveness!
public union Result = Success(string Data) | Failure(string Error);

var msg = result switch {
	Success s => s.Data,
	Failure f => f.Error
	// No '_' needed! The compiler knows all cases are covered.
};
```

---

## 3. Closed Class Hierarchies (`closed`)
⏱️ **Timestamp in the clip:** `00:02:24`

### What's new?
The `closed` keyword lets you restrict inheritance of an abstract class or interface to only **its own assembly (project)**.

### Why is it useful?
It prevents external consumers of your library from creating subclasses that you don't control. This simplifies API design and gives the compiler the opportunity to make performance optimizations such as *de-virtualization*.

#### 🔴 Before .NET 11
```csharp
// Previously: used internal constructors as a "hack"
public abstract class Shape {
	internal Shape() { } // Prevents external inheritance
}
public class Circle : Shape { }
```

#### 🟢 With .NET 11 & C# 15
```csharp
// C# 15: Clear intent with 'closed'
public closed abstract class Shape { }

public class Circle : Shape { } // Allowed in the same assembly
// External projects get a compile error if they try to inherit from Shape!
```

---

## 4. Extension Indexers
⏱️ **Timestamp in the clip:** `00:03:08`

### What's new?
The new `extension` block in C# 15 builds on extension methods. Now you can also add **indexers** (`this[...]`) to existing types from external libraries or the .NET standard library.

### Why is it useful?
It lets you write much more intuitive and "clean" code when working with collections and strings.

#### 🔴 Before .NET 11
```csharp
// Previously: limited to regular extension methods
public static class StringExtensions {
	public static char GetCharOrDefault(this string str, int idx, char fallback)
		=> idx < str.Length ? str[idx] : fallback;
}

// Usage:
char c = "DotNet".GetCharOrDefault(10, '?');
```

#### 🟢 With .NET 11 & C# 15
```csharp
// C# 15: Extension indexers through an extension block
public implicit extension StringExtensions for string {
	public char this[Index idx, char fallback] {
		get => idx.GetOffset(this.Length) < this.Length ? this[idx] : fallback;
	}
}

// Usage: Natural indexer syntax!
char c = "DotNet"[10, '?']; // Returns '?'
```

---

## 5. Labeled Break & Continue
⏱️ **Timestamp in the clip:** `00:04:00`

### What's new?
Labeled loops let you name an outer loop and break out of it or continue it directly from an inner, nested loop.

### Why is it useful?
No more clumsy `bool found = true;` flags or awkward `goto` statements in matrices and nested algorithms.

#### 🔴 Before .NET 11
```csharp
// Previously: required extra flags or goto
bool breakOuter = false;
for (int i = 0; i < 10; i++) {
	for (int j = 0; j < 10; j++) {
		if (grid[i, j] == target) {
			breakOuter = true;
			break;
		}
	}
	if (breakOuter) break;
}
```

#### 🟢 With .NET 11 & C# 15
```csharp
// C# 15: Break out of the outer loop directly with a label
outer: for (int i = 0; i < 10; i++) {
	for (int j = 0; j < 10; j++) {
		if (grid[i, j] == target) {
			break outer; // Exits both loops immediately!
		}
	}
}
```

---

## 6. Native C Union Support (`cunion`)
⏱️ **Timestamp in the clip:** `00:04:55`

### What's new?
Built-in syntax for C unions when interoperating with native code (C/C++/Rust via P/Invoke).

### Why is it useful?
It replaces error-prone attributes such as `[StructLayout(LayoutKind.Explicit)]` and manual `[FieldOffset(0)]` declarations.

#### 🔴 Before .NET 11
```csharp
// Previously: manual memory layout with attributes
[StructLayout(LayoutKind.Explicit)]
public struct NativeValue {
	[FieldOffset(0)] public int IntValue;
	[FieldOffset(0)] public float FloatValue;
}
```

#### 🟢 With .NET 11 & C# 15
```csharp
// C# 15: Native cunion syntax built directly into the language
public cunion struct NativeValue {
	public int IntValue;
	public float FloatValue;
}
```

---

## 7. `[ShortCircuit]` in ASP.NET Core MVC
⏱️ **Timestamp in the clip:** `00:05:41`

### What's new?
The `[ShortCircuit]` attribute is now available in traditional MVC Controllers (it was previously available for Minimal APIs). It makes the request skip the entire middleware pipeline (for example, session, heavy logging, auth) for specific endpoints.

### Why is it useful?
It provides huge performance gains for lightweight calls such as `healthz`, `robots.txt`, or static files.

#### 🔴 Before .NET 11
```csharp
// Previously: executed all middleware in the app before returning a response
public class HealthController : Controller {
	[HttpGet("/healthz")]
	public IActionResult Health() => Ok("OK");
}
```

#### 🟢 With .NET 11
```csharp
// .NET 11: Skips the heavy pipelines entirely!
[ShortCircuit]
public class HealthController : Controller {
	[HttpGet("/healthz")]
	public IActionResult Health() => Ok("OK");
}
```

---

## 8. Asynchronous Validation in Minimal APIs
⏱️ **Timestamp in the clip:** `00:07:01`

### What's new?
The new `AsyncValidationAttribute` allows asynchronous validation directly during parameter binding in Minimal APIs.

### Why is it useful?
Previously, validation attributes were strictly synchronous. If you needed to check whether an email address existed in the database, you had to either use synchronous blocking (which harms scalability) or write manual validation code inside the handler.

#### 🔴 Before .NET 11
```csharp
// Previously: risked thread starvation with synchronous blocking (.Result)
public class UniqueEmailAttribute : ValidationAttribute {
	protected override ValidationResult IsValid(object val, ValidationContext ctx) {
		var exists = CheckDbAsync(val).GetAwaiter().GetResult(); // Dangerous!
		return exists ? new ValidationResult("Already in use") : ValidationResult.Success;
	}
}
```

#### 🟢 With .NET 11
```csharp
// .NET 11: I/O-friendly asynchronous validation
public class UniqueEmailAttribute : AsyncValidationAttribute {
	public override async ValueTask<ValidationResult> IsValidAsync(
		object? value, ValidationContext context, CancellationToken ct) {

		bool exists = await CheckDbAsync(value, ct);
		return exists ? new ValidationResult("Already in use") : ValidationResult.Success!;
	}
}
```

---

## 9. Zstandard (zstd) Compression
⏱️ **Timestamp in the clip:** `00:08:13`

### What's new?
Native support for Meta's **Zstandard (zstd)** in ASP.NET Core Response Compression.

### Why is it useful?
Zstandard offers dramatically better compression speed and lower CPU load than GZip and Brotli, with nearly the same compression ratio.

#### 🔴 Before .NET 11
```csharp
// Previously: limited to Brotli and GZip out of the box

```

#### 🟢 With .NET 11
```csharp
// .NET 11: Zstandard available natively!
builder.Services.AddResponseCompression(options => {
	options.Providers.Add<ZstandardCompressionProvider>();
});
```

---

## 10. Dynamic Output Caching Policy Provider
⏱️ **Timestamp in the clip:** `00:09:18`

### What's new?
The introduction of the `IOutputCachePolicyProvider` interface in ASP.NET Core.

### Why is it useful?
It lets you dynamically evaluate incoming HTTP requests, user roles, or tenant IDs at runtime to decide how and what should be cached, instead of using static rules.

#### 🔴 Before .NET 11
```csharp
// Previously: rules configured statically at application startup
builder.Services.AddOutputCache(options => {
	options.AddPolicy("StandardPolicy", b => b.Expire(TimeSpan.FromSeconds(60)));
});
```

#### 🟢 With .NET 11
```csharp
// .NET 11: Dynamic evaluation at runtime!
builder.Services.AddSingleton<IOutputCachePolicyProvider, DynamicTenantCacheProvider>();
```

---

## 11. Runtime Native Async in CoreCLR
⏱️ **Timestamp in the clip:** `00:10:15`

### What's new?
Handling of `async/await` moves from being generated by the C# compiler as heavy C# structures (`IAsyncStateMachine`) to running **natively in the CoreCLR runtime**.

### Why is it useful?
1. **Up to 35% fewer memory allocations** for async-heavy applications.
2. **Improved stack traces:** No more cumbersome, unclear `AsyncMethodBuilderCore` lines when an exception is thrown.

#### 🔴 Before .NET 11 (hard-to-read stack trace on error)
```text
System.Exception: Something went wrong!
  at Program.<Main>$d__0.MoveNext() in Program.cs:line 12
  at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TMethodBuilder](TMethodBuilder& stateMachine)
  --- End of stack trace from previous location ---
  at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()
```

#### 🟢 With .NET 11 (crystal-clear native stack trace)
```text
System.Exception: Something went wrong!
  at Program.CalculateDataAsync() in Program.cs:line 18
  at Program.Main() in Program.cs:line 5
```

---

## Summary: What should you do now?

.NET 11 and C# 15 clearly show that Microsoft continues to refine C# into one of the world's most modern and versatile languages. By combining functional power (Discriminated Unions) with high-performance low-level control (C unions and Runtime Async), we get tools that make code both safer and faster.

* If you build **web APIs**: Take a closer look at `[ShortCircuit]` and `ZstandardCompressionProvider` for quick performance gains.
* If you build **complex domain logic**: Start planning how `union` and `closed` can make your domain model completely safe.

Source: [Watch Ed Andersen’s full original video on YouTube for more visual examples](https://www.youtube.com/watch?v=Qxy8-cKE5pQ).
