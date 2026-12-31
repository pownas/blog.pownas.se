---
title: Migrate your ASP.NET MVC 4.8 to .NET 10 – A Complete Guide
date: '2026-07-22T12:40:00+02:00'
translationId: 2026-07-22-migrera-asp-net-framework-v48-till-net10
tags: ["programmering", "csharp", "dotnet", "mvc", "arkitektur", "migrering"]
---

Migrating an ASP.NET MVC application from the old .NET Framework 4.8 to modern **.NET 10** is not just an upgrade—it is a generational shift. You leave the heavy, Windows-bound IIS ecosystem and step into a world of lightning-fast performance, cross-platform support, and remarkably clean code.

It is rarely a "search and replace" operation. To get the most out of .NET 10, you need to rethink how the application starts, how files are handled, and, above all, how you structure your code.

Here is a guide (with code, architecture tips, and references) to make the journey smooth and the result organized into vertical slices.

<!--more-->
---

## 1. Goodbye Global.asax – Hello Program.cs

The old `.csproj` format and its XML tangles are gone, replaced by the minimal SDK-style format. But the biggest change happens at startup. The entire lifecycle based on `Application_Start` in `Global.asax` has been scrapped. In .NET 10, everything happens in `Program.cs` through the **Minimal Hosting API**.

Here you register your built-in Dependency Injection (DI) and build your "middleware pipeline." The order here is critical!

```csharp
var builder = WebApplication.CreateBuilder(args);

// 1. Register services in the DI container
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor(); // Replaces the old HttpContext.Current

var app = builder.Build();

// 2. Build the middleware pipeline (ORDER MATTERS!)
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Shared/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.MapStaticAssets(); // New in .NET 9! Optimized static file handling
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

```

---

## 2. Elegant configuration: appsettings.json and IOptions<T>

`Web.config` and constant type conversions such as `int.Parse(ConfigurationManager.AppSettings["Port"])` are things of the past. Modern .NET uses strongly typed configuration.

Define your settings in `appsettings.json`:

```json
{
  "SmtpSettings": {
	"Server": "smtp.example.com",
	"Port": 587,
	"EnableSsl": true
  }
}

```

Then create a corresponding C# class (`SmtpSettings`). In `Program.cs`, bind them together:

```csharp
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

```

Now you can inject this anywhere—fully type-safe! Together with modern **Primary Constructors** (introduced in C# 12), your controllers become wonderfully clean:

```csharp
// Primary constructor eliminerar all boilerplate-kod!
public class MailController(IOptions<SmtpSettings> smtpOptions) : Controller
{
	public IActionResult Send()
	{
		var port = smtpOptions.Value.Port; // Already an int!
		return View();
	}
}

```

---

## 3. The ghost of System.Web and HttpContext.Current

One of the common migration errors is trying to use `System.Web.HttpContext.Current`. This static "junk drawer" was removed because it caused massive problems in asynchronous flows (`async/await`) and made the code almost impossible to unit test.

Does a service (outside a controller) need access to the web context? Then inject **`IHttpContextAccessor`**.

> **Smart tip:** Create a dedicated wrapper for your session so the rest of the code doesn't have to care about the HTTP context directly.

```csharp
public class UserSessionContext(IHttpContextAccessor httpContextAccessor)
{
	private ISession? Session => httpContextAccessor.HttpContext?.Session;

	public string? GetCurrentUserId() => Session?.GetString("UserId");
	public void SetCurrentUserId(string userId) => Session?.SetString("UserId", userId);
}

```

---

## 4. Lightning-fast assets with MapStaticAssets

In older ASP.NET Core, we used `app.UseStaticFiles()` and relied on `asp-append-version="true"` to cache CSS and JS. Starting with .NET 9 and continuing into .NET 10, Microsoft has introduced **`MapStaticAssets`**.

This feature automatically does two great things at startup and during the build:

* **Fingerprinting:** Generates cryptographic hashes (ETags) based on the file's actual contents for perfect cache-busting.
* **Pre-compression:** Compresses static files to both Gzip and Brotli during compilation, saving a huge amount of CPU power on the server for every request.

---

## 5. The architectural upgrade: Vertical Slices in MVC

If your application contains several "e-services" (for example, building permits and fault reports), stop putting all controllers in one folder and all views in another. That creates unnecessary friction.

Instead, organize the code into **Vertical Slices (Feature Folders)**, where everything related to an e-service lives in the same folder, complete with an internal `Views` folder!

### Folder structure

```text
MinMvcApplikation/       # Project root
│
├── wwwroot/                       # Static files (CSS, JS, images)
|   |   ├── css/                           ## Stylesheets
|   |   ├── fonts/                         ## Fonts
|   |   ├── lib/                           ## Third-party libraries (Bootstrap, jQuery, etc.)
|   |   ├── js/                            ## JavaScript files
|   |   └── images/                        ## Images
│
├── Features/                      # ALL VERTICAL SLICES LIVE HERE
│   │
│   ├── Shared/                            # Shared layouts and error handling
│   │   ├── SharedController.cs            ## Shared controller for shared views
│   │   ├── ErrorController.cs             ## Controller for global errors
│   │   └── Views/                         ## Shared views
│   │       ├── _Layout.cshtml             ### Shared layout for all e-services
│   │       ├── Error.cshtml               ### Shared error view
│   │       ├── Home.cshtml                ### Shared home page
│   │       ├── Kontakt.cshtml             ### Shared contact view
│   │       └── Privacy.cshtml             ### Shared privacy policy
│   │
│   ├── FelanmalanInfrastruktur/           # Smaller e-service
│   │   ├── FelanmalanController.cs          ## Main controller for the flow
│   │   ├── FelanmalanViewModel.cs           ## Holds session state for steps 1–3
│   │   └── Views/                           ## All steps collected and isolated
│   │       ├── Steg0_Start.cshtml             ### Introduction and terms
│   │       ├── Steg1_Karta.cshtml             ### Choose on the map where the issue is
│   │       ├── Steg2_Beskrivning.cshtml       ### Form for describing the issue
│   │       ├── Steg3_Kontaktuppgifter.cshtml  ### Contact details form
│   │       └── Steg4_Kvitto.cshtml            ### Final view with receipt and next steps
│   │
│   ├── AnsokanOmBygglov/                  # The larger e-service
│   │   ├── BygglovController.cs             ## Main controller for the flow
│   │   ├── BygglovWizardState.cs            ## Holds session state for steps 1–3
│   │   ├── Models/                          ## Validation models
│   │   │   ├── FastighetModel.cs              ### Specific validation for step 1
│   │   │   └── RitningModel.cs                ### Specific validation for step 2
│   │   └── Views/                           ## Sequential views for the entire flow
│   │       ├── Steg0_Start.cshtml             ### Introduction and terms
│   │       ├── Steg1_Fastighet.cshtml         ### Property details form
│   │       ├── Steg2_Ritningar.cshtml         ### Drawing upload form
│   │       └── Steg3_Kvitto.cshtml            ### Final view with receipt and next steps
│   │
│   └── Infrastructure/                    # Cross-cutting technology used by several e-services
│       ├── Services/                      ## Services not directly tied to an e-service
│       │   ├── EmailService.cs            ### Sends email via SMTP
│       │   └── PdfGeneratorService.cs     ### Generates PDFs from Razor views
│       ├── Session/                       ## Helpers for session and HttpContext
│       │   ├── SessionExtensions.cs      ### Extensions for strongly typed sessions
│       │   └── UserSessionContext.cs      ### Wrapper around IHttpContextAccessor
│       └── Data/                          ## Database logic and Entity Framework Core
│           ├── FileStorageService.cs      ### Stores files in the file system
│           └── ApplicationDbContext.cs    ### DbContext for the entire application
│
├── appsettings.json    # Configuration file for SMTP, database, logging, etc.
└── Program.cs          # Main file that starts the app and builds the DI container and middleware pipeline

```

### Configure MVC to find the views

To help MVC understand this structure, we add a "View Location Expander" in `Program.cs`:

```csharp
builder.Services.AddControllersWithViews()
	.AddRazorOptions(options =>
	{
		options.ViewLocationFormats.Clear();
		// Look in the e-service Views folder: /Features/{FolderName}/Views/{ViewName}.cshtml
		options.ViewLocationFormats.Add("/Features/{2}/Views/{0}.cshtml");
		// Fall back to shared views
		options.ViewLocationFormats.Add("/Features/Shared/Views/{0}.cshtml");
	});

```

Thanks to sequential names (`Steg1_...`), it becomes clear to every developer on the team how the user journey fits together, right in Solution Explorer.

---

## 6. Projects vs. folders: Keep complexity down

When modernizing, it is tempting to split every feature or infrastructure component into its own `.csproj` project. Don't do that unless you have to.

In small to medium-sized applications, separate projects mostly create boilerplate code, complicated references, and "Razor Class Library" headaches. Our recommendation:

* Keep everything in a single web project.
* Use folders (such as `/Features` and `/Infrastructure`) rigorously.
* Break infrastructure out into its own project only if you know you will soon build a completely independent service (for example, a nightly *Worker Service*) that needs to share the same database logic.

---

## Summary

Moving to .NET 10 is about leaving the old baggage behind. By fully embracing Dependency Injection, replacing `System.Web` with modern patterns, and organizing code around actual features rather than technical layers, you get an application that will be a pleasure to maintain for the next ten years.

Good luck with the migration!

---

## Useful references & further reading

* [Migrate from ASP.NET Framework to ASP.NET Core (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/?view=aspnetcore-10.0) – Migrate from the old .NET Framework to modern .NET 10, step by step.
* [Get started with incremental ASP.NET to ASP.NET Core migration (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/start?view=aspnetcore-10.0) – The official guide to mapping old concepts to new ones.
* [Enable ASP.NET Core Blazor Server support with Yarp in incremental migration (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/inc/blazor?view=aspnetcore-7.0&viewFallbackFrom=aspnetcore-10.0) – Enable Blazor Server in an old MVC application so you can build modern interactive views without replacing the entire platform.
* [Options Pattern in .NET (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/extensions/options) – Learn more about how `IOptions<T>` works for strongly typed configuration.
* [Configuration Options in ASP.NET Core (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0) – Learn more about how configuration works in ASP.NET Core.
* [Access HttpContext in ASP.NET Core (Microsoft Learn)](https://learn.microsoft.com/aspnet/core/fundamentals/http-context) – Why `HttpContext.Current` is gone and how to implement `IHttpContextAccessor` correctly.
* [Optimize static web assets (Microsoft Learn)](https://learn.microsoft.com/aspnet/core/fundamentals/static-files) – Details about `MapStaticAssets` and modern, efficient file handling.
* [Vertical Slice Architecture by Jimmy Bogard](https://jimmybogard.com/vertical-slice-architecture/) – The man behind the pattern explains why we should stop building technical layers and start building concrete features.
