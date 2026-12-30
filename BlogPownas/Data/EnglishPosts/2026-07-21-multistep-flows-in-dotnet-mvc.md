---
title: 'Multistep Flows in .NET: Sequential Views and Isolated State Management'
date: '2026-07-21T13:56:00+02:00'
translationId: 2026-07-21-flerstegsfloden-i-dotnet-mvc
tags: ["programmering", "csharp", "dotnet", "mvc", "arkitektur"]
---

Building e-services and multistep flows (wizards) in ASP.NET Core MVC is a common task in enterprise applications. But when a flow grows from three to ten steps, it quickly becomes a challenge to keep views, specific validation models, and state management in order. If everything is spread across generic folders, developers quickly lose track of things.

By combining principles from **Vertical Slice Architecture** with a strict **sequential naming convention** and a robust distributed session architecture, we can create a structure that is self-explanatory, high-performance, extremely maintainable, and ready for production in the cloud.

<!--more-->
---

## 1. Visual architecture: The power of sequential views

The simplest but most powerful step for improving readability is to name views sequentially with a clear index prefix (`Steg0_`, `Steg1_`, etc.). When a developer, tester, or architect opens the folder, they can immediately see exactly what the user journey looks like in the browser without having to dig into the controller's routing logic.

When an e-service grows and requires complex state management, its own specific data models, or helper classes, we isolate it in its own dedicated folder under `Features`.

### Folder structure for small vs. large services

Here are two concrete examples. `FelanmalanInfrastruktur` is a smaller, linear service where everything fits directly in the folder. `AnsokanOmBygglov` is a much more complex service with many steps and an internal `Models/` folder to encapsulate specific data models.

```plaintext
Features/
│
├── FelanmalanInfrastruktur/           # Mindre tjänst - allt direkt i mappen
│   ├── FelanmalanController.cs
│   ├── FelanmalanViewModel.cs
│   ├── Steg0_Start.cshtml             # Information och villkor
│   ├── Steg1_Karta.cshtml             # Välj plats på karta
│   ├── Steg2_Beskrivning.cshtml       # Beskriv felet och bifoga bild
│   ├── Steg3_Kontaktuppgifter.cshtml  # Vem anmäler?
│   └── Steg4_Kvitto.cshtml            # Tack-sida med ärendenummer
│
└── AnsokanOmBygglov/                  # Större tjänst - med intern modell-mapp
	├── BygglovController.cs
	├── BygglovWizardState.cs          # Håller ordning på hela flödet i sessionen
	│
	├── Models/                        # SPECIFIKA MODELLER FÖR DENNA TJÄNST
	│   ├── FastighetModel.cs          # Används i steg 1
	│   ├── RitningarModel.cs          # Används i steg 2
	│   └── BygglovInskickatResult.cs  # Används för kvittot
	│
	├── Steg0_Start.cshtml             # BankID-inloggning och introduktion
	├── Steg1_Fastighet.cshtml         # Sök fram fastighetsbeteckning
	├── Steg2_Atgard.cshtml            # Vad ska byggas? (Nybyggnad, tillbyggnad)
	├── Steg3_Ritningar.cshtml         # Ladda upp situationsplan, fasadritning
	├── Steg4_Granskning.cshtml        # Sammanfattning innan inskick
	└── Steg5_Kvitto.cshtml            # Tack för din ansökan!

```

---

## 2. Central configuration in Program.cs (.NET 10)

To use sessions in the application, we need to register the right services and add the right middleware to our request pipeline. Session state in ASP.NET Core is fundamentally built on top of a cache interface (`IDistributedCache`).

When developing locally, an in-memory cache is usually sufficient. Here's how to set up a secure and optimized session in `Program.cs` using modern .NET 10 syntax:

```csharp
// Fil: Program.cs
var builder = WebApplication.CreateBuilder(args);

// 1. Registrera en lagringsplats för cachen (In-memory under lokal utveckling)
builder.Services.AddDistributedMemoryCache();

// 2. Konfigurera sessionshanteringen med strikta säkerhetsinställningar
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(30); // Tidsgräns för inaktivitet
	options.Cookie.HttpOnly = true;                 // Skyddar mot XSS-attacker genom att dölja cookien för JavaScript
	options.Cookie.IsEssential = true;               // Gör att sessionen fungerar även om användaren inte godkänt cookies (GDPR essential)
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. Aktivera sessions-middleware i rätt ordning (MÅSTE ligga före routing/endpoints)
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Aktiverar sessionen för inkommande requests

app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

```

---

## 3. Scalability in web farms (out-of-process session state)

The default configuration with `AddDistributedMemoryCache()` stores session state in the specific web server's working memory. If your application grows and is deployed across multiple servers (a so-called web farm / load-balanced environment), a problem arises: if the user submits Step 1 to Server A, and the next click (Step 2) is routed to Server B by the load balancer, that server won't find the user's session. The user is then kicked out or forced to start over.

To solve this, we move the session **out of process (OutProc)** to a shared, central data source. This makes the application completely stateless and easy to scale linearly.

### Option A: Persistent storage in SQL Server

If you want sessions to survive application restarts and server deployments, and have extremely stable storage, a SQL database is an excellent choice.

1. Create the cache table in your SQL database through the .NET CLI using the `sql-cache` tool:

```bash
dotnet tool install --global dotnet-sql-cache
dotnet sql-cache create "Data Source=DITT_SERVER_NAMN;Initial Catalog=SessionsDb;Integrated Security=True;" dbo AppSessionCache

```

2. Replace `AddDistributedMemoryCache()` in `Program.cs` with the SQL cache:

```csharp
builder.Services.AddDistributedSqlServerCache(options =>
{
	options.ConnectionString = builder.Configuration.GetConnectionString("SqlCacheConnection");
	options.SchemaName = "dbo";
	options.TableName = "AppSessionCache";
});

```

### Option B: High-performance storage in Redis

For extremely high-performance e-services with millions of simultaneous clicks, an in-memory key-value database such as Redis is recommended. Configuration is easy using the `Microsoft.Extensions.Caching.StackExchangeRedis` NuGet package:

```csharp
builder.Services.AddStackExchangeRedisCache(options =>
{
	options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
	options.InstanceName = "E Tjanster_";
});

```

---

## 4. Smart data modeling for multistep flows

As a user navigates through the steps, we don't want to lose information from earlier steps, while still keeping validation strong and accurate on each screen.

In modern .NET, the most elegant solution is to separate **small, specific models for each step** (for strict validation in the view) from a **shared flow model** (for session/state).

### Step 1: The specific step model

Each individual form gets a focused model. This makes data validation (`ModelState.IsValid`) accurate and isolated to the requirements of that particular step.

```csharp
// Fil: Features/AnsokanOmBygglov/Models/FastighetModel.cs
using System.ComponentModel.DataAnnotations;

public class FastighetModel
{
	[Required(ErrorMessage = "Du måste ange en fastighetsbeteckning.")]
	public string FastighetsBeteckning { get; set; } = string.Empty;

	[Range(1, 5, ErrorMessage = "Minst en ägare måste väljas.")]
	public int AntalAgare { get; set; }
}

```

### Step 2: The aggregate flow model (`WizardState`)

For the application to remember all the data throughout the journey, create an aggregate class for the entire e-service. This is the class that is serialized and saved in the session after each successful step.

```csharp
// Fil: Features/AnsokanOmBygglov/BygglovWizardState.cs
using MinMvcApplikation.Features.AnsokanOmBygglov.Models;

public class BygglovWizardState
{
	public FastighetModel? FastighetStep { get; set; }
	public RitningarModel? RitningarStep { get; set; }

	// Flagga för att hålla koll på om granskningen är godkänd och redo att skickas in
	public bool IsReadyToSubmit => FastighetStep != null && RitningarStep != null;
}

```

---

## 5. Clean flow control in the controller

Thanks to the new naming and separation, the code in your controller becomes highly logical, linear, and easy to read. You retrieve the state, map it to the view, and then direct the user to the next view in the sequence:

```csharp
// Fil: Features/AnsokanOmBygglov/BygglovController.cs
using Microsoft.AspNetCore.Mvc;
using MinMvcApplikation.Features.AnsokanOmBygglov.Models;

namespace MinMvcApplikation.Features.AnsokanOmBygglov;

public class BygglovController(UserSessionContext sessionContext) : Controller
{
	private const string SessionKey = "Bygglov_Wizard_State";

	[HttpGet]
	public IActionResult Steg1_Fastighet()
	{
		// Hämta befintligt tillstånd eller skapa ett nytt om de börjar om
		var state = sessionContext.Get<BygglovWizardState>(SessionKey) ?? new BygglovWizardState();
		var model = state.FastighetStep ?? new FastighetModel();

		return View("Steg1_Fastighet", model);
	}

	[HttpPost]
	public IActionResult Steg1_Fastighet(FastighetModel model)
	{
		if (!ModelState.IsValid)
		{
			return View("Steg1_Fastighet", model); // Visa felmeddelanden på steg 1
		}

		// Spara undan datan för Steg 1 i det stora flödesobjektet
		var state = sessionContext.Get<BygglovWizardState>(SessionKey) ?? new BygglovWizardState();
		state.FastighetStep = model;
		sessionContext.Set(SessionKey, state);

		// Skicka användaren vidare till nästa logiska steg!
		return RedirectToAction(nameof(Steg2_Atgard));
	}
}

```

---

## Benefits in production and maintenance

Architecting your e-services this way provides immediate benefits in production:

1. **No searching when fixing bugs:** When an administrator or tester reports *"There's an error in the review step of the Building Permit service,"* you know exactly which file to open in the entire repository within a second: `AnsokanOmBygglov/Steg4_Granskning.cshtml`. No searching, no confusion.
2. **Encapsulated complexity:** Changes to the validation or logic of an individual step are isolated and don't risk breaking functionality in other parts of the user journey.
3. **Web farm-ready:** By decoupling the session from local server memory and moving it to SQL Server or Redis, your system can easily handle traffic spikes without data loss during deployment or server crashes.
4. **Visual storyboard:** The folder structure acts as a direct visual map of the e-service flow, significantly simplifying onboarding for new developers.

---

## References & further reading

* **Microsoft Learn:** [Session and state management in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/app-state?view=aspnetcore-10.0)
* **Microsoft Learn:** [Distributed caching in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/distributed?view=aspnetcore-10.0)
* **Vertical Slice Architecture:** [Jimmy Bogard - Vertical Slice Architecture](https://jimmybogard.com/vertical-slice-architecture/)
* **Martin Fowler:** [Patterns of Enterprise Application Architecture (State Patterns)](https://martinfowler.com/eaaCatalog/)

```