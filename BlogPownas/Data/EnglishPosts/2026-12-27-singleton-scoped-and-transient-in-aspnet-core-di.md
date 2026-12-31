---
title: "Singleton, Scoped, and Transient: Understanding Lifetimes in ASP.NET Core DI"
date: 2026-12-27
translationId: 2026-12-27-singleton.scoped.och-transient-i-di
tags: ["dotnet", "aspnet-core", "dependency-injection", "csharp", "arkitektur"]
description: "A practical guide to the three lifetimes in ASP.NET Core's dependency injection container: when objects are created, who shares them, and which pitfalls to avoid."
---

# Singleton, Scoped, and Transient in ASP.NET Core DI

In ASP.NET Core, you control the lifetimes of services in the dependency injection container with three methods: **`AddSingleton`**, **`AddScoped`**, and **`AddTransient`**. The choice determines *when* an object is created, *who* shares it, and *when* it is cleaned up (disposed).

A useful rule of thumb from Khalid Abuhakmeh's overview is simple: **when in doubt, choose Scoped**. Use Singleton for a thread-safe service—often because it is stateless—and especially when it is expensive to create.

---

## Quick overview

| Property | `AddSingleton` | `AddScoped` | `AddTransient` |
| :--- | :--- | :--- | :--- |
| **Created** | The first time it is requested. An instance passed directly to `AddSingleton(instance)` already exists when it is registered. | The first time it is requested within each new scope | Every time it is requested |
| **Shared between** | The entire application, across all requests and threads | One scope (normally **one HTTP request**) | Not shared—each consumer gets its own instance |
| **Disposed** | When the root container shuts down if the container owns the instance. The creator manages instances passed directly to `AddSingleton(instance)`. | When the scope ends (after the HTTP request completes) | When the scope ends (or at shutdown if it was resolved from the root container) |
| **Typical uses** | Configuration, caches, `IHttpClientFactory`, stateless helper classes | `DbContext`, unit of work, per-request user context | Lightweight, stateless services, builders, and mappers |

---

## The three lifetimes in practice

Suppose you register three classes with a unique ID (`Guid`) generated in their constructors, plus a `Consumer` class that takes a `Scoped` and a `Transient`:

```csharp
builder.Services.AddSingleton<SingletonId>();
builder.Services.AddScoped<ScopedId>();
builder.Services.AddTransient<TransientId>();
builder.Services.AddTransient<Consumer>();

app.MapGet("/", (SingletonId s, ScopedId sc, TransientId t, Consumer c) => new
{
	singleton = s.Id,
	scoped = sc.Id,
	transient = t.Id,
	consumerScoped = c.Scoped.Id,
	consumerTransient = c.Transient.Id
});
```

If you call `/` twice, the results look like this (your IDs will differ, but the pattern is the same):

* **Request 1:** `singleton: 1cfa3a08`, `scoped: 6f95ae55`, `transient: 5b5e6eab`, `consumerScoped: 6f95ae55`, `consumerTransient: 3ab67a09`
* **Request 2:** `singleton: 1cfa3a08`, `scoped: 07531b77`, `transient: e46018f6`, `consumerScoped: 07531b77`, `consumerTransient: 0fd05285`

**What is happening here?**
1. **Singleton (`1cfa3a08`)** is the exact same instance in both requests.
2. **Scoped (`6f95ae55` / `07531b77`)** gets a different ID between requests, but within the same request both the endpoint and `Consumer` receive the exact same instance.
3. **Transient** gets a completely new ID each time—even within the same HTTP request (`5b5e6eab` in the endpoint versus `3ab67a09` in `Consumer`).

---

## What does "scope" mean outside an HTTP request?

In web endpoints, ASP.NET Core automatically creates a scope for each incoming HTTP request and disposes of it when the request is complete.

If you run code in a **`BackgroundService`**, however, there is no HTTP request and therefore no automatic scope. In that case, inject **`IServiceScopeFactory`** (which is safe to use in a Singleton) and create a scope for each unit of work:

```csharp
await using var scope = factory.CreateAsyncScope();
var scoped = scope.ServiceProvider.GetRequiredService<ScopedId>();
```

*(Use `CreateAsyncScope()` when services implement `IAsyncDisposable`, as Entity Framework's `DbContext` does, for example.)*

---

## Important pitfalls to watch for

* **Captive dependency:** This happens when a service with a longer lifetime holds on to one with a shorter lifetime. The classic example is a **Singleton** that takes a **Scoped** service in its constructor. The Singleton is created only once and captures the first Scoped instance indefinitely, so all its consumers share that instance.
  * In the *Development* environment, ASP.NET Core catches this and fails at startup (`ValidateScopes` and `ValidateOnBuild` are enabled).
  * In *Production*, these checks are disabled by default, so the bug can slip in silently unless you enable validation or test carefully.
  * *Solution:* Make the consumer Scoped or Transient, or inject `IServiceScopeFactory`.
* **Transient in a Singleton:** ASP.NET Core does not complain if you inject a Transient service into a Singleton, but in practice it behaves like a Singleton because it is only created once.
* **Disposal (`IDisposable`):** The DI container calls `Dispose()` for services it owns, so you should not put injected services in `using` blocks yourself. A tricky pitfall is resolving an **`IDisposable` Transient directly from the root container** (for example, from `app.Services` or inside a Singleton). The root container keeps that instance in memory until the application shuts down.
* **Thread safety in Singletons:** Since many concurrent requests use the same instance, a Singleton must be thread-safe (for example, use immutable data, `ConcurrentDictionary`, `Interlocked`, or locks). Per-request data such as the "logged-in user" belongs in a Scoped service.
* **`DbContext`:** `AddDbContext()` registers the context as **Scoped** by default because `DbContext` is not thread-safe. If a Singleton needs database access, use `IDbContextFactory` (`AddDbContextFactory`) and create short-lived contexts.

---

## Sources & further reading

* [Khalid Abuhakmeh – Singleton vs Scoped vs Transient in ASP.NET Core](https://khalidabuhakmeh.com/posts/singleton-vs-scoped-vs-transient-aspnet-core/)
* [Microsoft Learn – Dependency injection in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
