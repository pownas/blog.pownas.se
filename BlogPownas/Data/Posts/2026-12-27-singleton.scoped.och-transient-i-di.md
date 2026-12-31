---
title: "Singleton, Scoped och Transient – så fungerar livslängder i ASP.NET Core DI"
date: 2026-12-27
tags: ["dotnet", "aspnet-core", "dependency-injection", "csharp", "arkitektur"]
description: "En praktisk genomgång av de tre livslängderna i ASP.NET Cores Dependency Injection-container – när ett objekt skapas, vem som delar det och vilka fallgropar du ska undvika."
---

# Singleton, Scoped och Transient i ASP.NET Core DI

I ASP.NET Core styr du livslängden på dina tjänster (services) i Dependency Injection-containern med tre olika metoder: **`AddSingleton`**, **`AddScoped`** och **`AddTransient`**. Valet avgör *när* ett objekt skapas, *vem* som delar det och *när* det städas bort (disposas).

En bra tumregel från Khalid Abuhakmehs genomgång av ämnet är enkel: **är du osäker, välj Scoped**. Använd Singleton när tjänsten är trådsäker (ofta för att den är tillståndslös) och särskilt när den är dyr att skapa.

---

## Snabb översikt

| Egenskap | `AddSingleton` | `AddScoped` | `AddTransient` |
| :--- | :--- | :--- | :--- |
| **Skapas** | Första gången den efterfrågas, eller när en färdig instans skapas utanför containern och registreras | Första gången den efterfrågas inom varje nytt scope | Varje gång den efterfrågas |
| **Delas mellan** | Hela applikationen, alla anrop och trådar | Ett scope (normalt **ett HTTP-anrop**) | Ingen – varje mottagare får en helt egen instans |
| **Städas bort (Disposed)** | När rot-containern stängs ned om containern äger instansen. En instans som skickas direkt till `AddSingleton(instance)` städas av den som skapade den. | När scopet avslutas (HTTP-anropet är klart) | När scopet avslutas (eller vid nedstängning om den hämtades från rot-containern) |
| **Typisk användning** | Konfiguration, cachar, `IHttpClientFactory`, tillståndslösa hjälpklasser | `DbContext`, unit-of-work, användarkontext per anrop | Lättviktiga, tillståndslösa tjänster, builders och mappers |

---

## De tre livslängderna i praktiken

Om du registrerar tre klasser med ett unikt ID (`Guid`) som genereras i konstruktorn, plus en `Consumer`-klass som i sin tur tar in en `Scoped` och en `Transient`:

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

Om du anropar `/` två gånger ser resultatet ut så här (dina ID:n blir andra, men mönstret är alltid detsamma):

* **Anrop 1:** `singleton: 1cfa3a08`, `scoped: 6f95ae55`, `transient: 5b5e6eab`, `consumerScoped: 6f95ae55`, `consumerTransient: 3ab67a09`
* **Anrop 2:** `singleton: 1cfa3a08`, `scoped: 07531b77`, `transient: e46018f6`, `consumerScoped: 07531b77`, `consumerTransient: 0fd05285`

**Vad händer här?**
1. **Singleton (`1cfa3a08`)** är exakt samma instans i båda anropen.
2. **Scoped (`6f95ae55` / `07531b77`)** byter ID mellan anrop 1 och 2, men *inom* samma anrop får både endpointen och `Consumer` exakt samma instans.
3. **Transient** får ett helt nytt ID varenda gång – även inom samma HTTP-anrop (`5b5e6eab` i endpointen vs `3ab67a09` i `Consumer`).

---

## Vad betyder "Scope" utanför ett HTTP-anrop?

I webb-endpoints skapar ASP.NET Core automatiskt ett scope för varje inkommande HTTP-anrop och kastar det när anropet är klart.

Om du däremot kör kod i en **`BackgroundService`** finns inget HTTP-anrop och därmed inget automatiskt scope. Där ska du istället injicera **`IServiceScopeFactory`** (som är säker att använda som Singleton) och skapa ett eget scope per arbetsuppgift:

```csharp
await using var scope = factory.CreateAsyncScope();
var scoped = scope.ServiceProvider.GetRequiredService<ScopedId>();
```

*(Använd `CreateAsyncScope()` när tjänsterna implementerar `IAsyncDisposable`, vilket till exempel Entity Frameworks `DbContext` gör.)*

---

## Viktiga fallgropar att ha koll på

* **Captive Dependency (fångna beroenden):** Uppstår när en tjänst med längre livslängd håller kvar en med kortare livslängd – klassikern är en **Singleton** som tar in en **Scoped** tjänst i konstruktorn. Då skapas Singleton-tjänsten bara en gång och "fångar" den allra första Scoped-instansen för evigt, så att alla användare delar den.
  * I *Development*-miljö fångar ASP.NET Core detta och kraschar vid start (`ValidateScopes` och `ValidateOnBuild` är påslagna).
  * I *Production* är dessa kontroller avstängda som standard, så buggen kan smyga sig in tyst om du inte aktiverar validering eller testar ordentligt.
  * *Lösning:* Gör mottagaren Scoped/Transient, eller injicera `IServiceScopeFactory`.
* **Transient i Singleton:** Om du injicerar en Transient-tjänst i en Singleton klagar inte ASP.NET Core, men i praktiken *blir* den som en Singleton eftersom den bara skapas en gång.
* **Städning (`IDisposable`):** DI-containern ansvarar för att kalla på `Dispose()` – du ska inte lägga injicerade tjänster i `using`-block själv. En lurig fallgrop är om du hämtar en **`IDisposable` Transient direkt från rot-containern** (t.ex. `app.Services` eller i en Singleton). Då håller rot-containern kvar instansen i minnet ända tills hela applikationen stängs ned.
* **Trådsäkerhet i Singletons:** Eftersom många samtidiga anrop använder samma instans måste en Singleton vara trådsäker (använd t.ex. oföranderlig data, `ConcurrentDictionary`, `Interlocked` eller lås). Per-anrop-data som "inloggad användare" hör alltid hemma i en Scoped-tjänst.
* **`DbContext`:** `AddDbContext()` registrerar automatiskt kontexten som **Scoped**, eftersom `DbContext` inte är trådsäker. Behöver du komma åt databasen från en Singleton ska du använda `IDbContextFactory` (`AddDbContextFactory`) och skapa kortlivade kontexter.

---

## Källor & vidare läsning

* [Khalid Abuhakmeh – Singleton vs Scoped vs Transient in ASP.NET Core](https://khalidabuhakmeh.com/posts/singleton-vs-scoped-vs-transient-aspnet-core/)
* [Microsoft Learn – Dependency injection in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
