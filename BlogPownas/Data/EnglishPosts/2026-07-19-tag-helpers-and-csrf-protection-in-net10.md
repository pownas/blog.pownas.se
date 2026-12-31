---
title: 'From Chaos to Clean Code: Tag Helpers and Bulletproof CSRF Protection in .NET 10'
date: '2026-07-19T20:56:00+02:00'
translationId: 2026-07-19-tag-helpers-och-csrf-skydd-net10
tags: ["programmering", "csharp", "dotnet"]
---

When you step into modern web development with .NET 10 and ASP.NET Core MVC, there is one specific line in your `_ViewImports.cshtml` file that lays the foundation for your entire frontend architecture:

```csharp
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

In short, this is the starting signal that activates **Tag Helpers** in your Razor views. Without that line, all your clever HTML tags (such as `<a asp-action="...">` or `<form asp-controller="...">`) are just dead text that the server ignores.

In this deep dive, we'll take a closer look at how Tag Helpers work under the hood, how to harden your applications with **Anti-Forgery Tokens**, and how to avoid the classic production failure where users are kicked out of forms after server restarts.

<!--more-->
---

## Decoding the line (the syntax)

The directive consists of three strategic parts that tell the rendering engine exactly what to load:

```text
@addTagHelper  *,  Microsoft.AspNetCore.Mvc.TagHelpers
	 │         │                  │
	 │         │                  └── 3. Vilket bibliotek (assembly)
     │         └── 2. Vilka klasser
     └── 1. Instruktionen
```

1. **`@addTagHelper`**: This is a Razor directive that instructs the server-side rendering engine: *"Now I want to register components that are allowed to go in and modify or extend ordinary HTML code."*
2. **`*` (the asterisk)**: This is a wildcard meaning "everything." It specifies that we want to register all Tag Helpers available in the specified library.
3. **`Microsoft.AspNetCore.Mvc.TagHelpers`**: This is the name of Microsoft's official library (assembly) containing all the built-in Tag Helpers for forms, routing, cache-busting, and validation.

---

## The practical difference: Then vs. now

To understand the magic, we can compare what an ordinary form for saving an e-service (for example, a building permit case) looks like with the old and new syntax.

### Without Tag Helpers (old .NET Framework / Html Helpers)

Here we use the traditional, somewhat clumsy C# syntax that breaks up the HTML flow and makes the code hard for frontend developers to read:

```csharp
@using (Html.BeginForm("Spara", "Bygglov", FormMethod.Post))
{
	@Html.AntiForgeryToken()
	@Html.TextBoxFor(m => m.FastighetsBeteckning, new { @class = "form-control" })
}

```

### With Tag Helpers in .NET 10

When the directive is enabled, .NET scans your HTML on the server *before* it is sent to the browser. If it finds an attribute that starts with `asp-`, a Tag Helper steps in and transforms the code into valid HTML5.

You write clean, beautiful HTML:

```html
<form asp-controller="Bygglov" asp-action="Spara" method="post">
	<input asp-for="FastighetsBeteckning" class="form-control" />
</form>

```

---

## The 3 best built-in Tag Helpers you get immediately

As soon as the line is in `_ViewImports.cshtml` (preferably placed centrally in your view structure, for example `/Features/Shared/Views/_ViewImports.cshtml` if you use vertical slices/features), you get access to three invaluable features:

### 1. Dynamic routing (`asp-controller` / `asp-action`)

Instead of hard-coding URLs such as `/Bygglov/Spara`, you use `asp-action="Spara"`. If you change your routing attributes in the C# controller or in `Program.cs` in the future, .NET will automatically update all links across the site the next time they are rendered.

### 2. Automatic CSRF protection

Security should be easy. As soon as you write `<form method="post">` (and have Tag Helpers enabled), .NET will automatically inject a hidden Anti-Forgery token into your HTML. You can't forget it.

### 3. Smart cache-busting (`asp-append-version`)

By adding `asp-append-version="true"` to static assets such as images, scripts, or stylesheets, you solve the problem of stale browser caches:

```html
<script src="~/js/site.js" asp-append-version="true"></script>

```

This calculates a unique SHA-256 hash based on the file's contents. If you update your JavaScript file, the hash in the URL changes immediately, and the customer gets the latest code without having to perform a manual "hard refresh" (Ctrl+F5).

---

## Hardening Anti-Forgery Tokens (CSRF protection)

In enterprise environments, the default settings are rarely enough. To achieve the highest possible level of security, you need to configure and harden the underlying cookies that carry the validation data.

By passing a configuration object to `builder.Services.AddAntiforgery()` in your `Program.cs`, you can lock down the application as much as possible:

```csharp
// Program.cs

builder.Services.AddAntiforgery(options =>
{
	// 1. Dölj att det är .NET som används (Security through obscurity)
	options.FormFieldName = "__Host-VerificationToken";

	// 2. Sätt en specifik header för AJAX/Fetch-anrop
	options.HeaderName = "X-XSRF-TOKEN";

	// 3. Säkra upp den underliggande cookien maximalt
	options.Cookie.Name = "__Host-Antiforgery";
	options.Cookie.HttpOnly = true;
	options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Kräver HTTPS
	options.Cookie.SameSite = SameSiteMode.Strict;           // Blockera cross-site anrop
});

```

### Why do these settings make the application more secure?

* **The `__Host-` prefix (Cookie Prefixes):** This activates a strict security mechanism in modern browsers. The browser will refuse to accept or send this cookie unless the request is made over an encrypted HTTPS connection, and it also prevents subdomains from manipulating or reading the cookie's value. This prevents *Subdomain Takeover* attacks.
* **`HttpOnly = true` (Stop XSS theft):** This instructs the browser that the cookie may only be read by the server. JavaScript (`document.cookie`) is completely denied access. If your application is affected by an XSS vulnerability (Cross-Site Scripting), an attacker still cannot steal your sensitive session/antiforgery cookie through an injected script.
* **`SameSite = SameSiteMode.Strict`:** In the default mode (`Lax`), cookies are sent when a user clicks an external link to your site. With `Strict`, your antiforgery cookie is *never* sent when the request originates from another domain. This effectively removes the foundation of how a CSRF (Cross-Site Request Forgery) attack is executed.

---

## The hidden production problem: Data Protection API

The .NET component that encrypts and signs your Anti-Forgery tokens is called the **Data Protection API**. If you don't configure it explicitly, .NET generates a temporary encryption key in the server's main memory (RAM).

> ⚠️ **Critical production failure:**
> If your server restarts (or if you run in a scaled environment such as Docker/Kubernetes with multiple instances behind a load balancer), a new, unique encryption key will be generated. The result? All tokens generated *before* the restart immediately become invalid. Users in the middle of a long form will suddenly see a cryptic error message: `400 Bad Request / CSRF token missing`.

To solve this, you must tell .NET exactly where to save the keys permanently and how to encrypt them so they survive both restarts and deployments. Here are the three most common architectural patterns for enterprise environments:

### Option 1: Shared network folder (best for local Windows servers / IIS)

If you run on traditional Windows servers in an Active Directory, you can store the key files as encrypted XML files in a secure, central network location:

```csharp
using Microsoft.AspNetCore.DataProtection;
using System.IO;

builder.Services.AddDataProtection()
	// 1. Spara nycklarna på en permanent central lagringsplats
	.PersistKeysToFileSystem(new DirectoryInfo(@"\\intern-lagring\app-keys\production\"))

	// 2. Skydda filerna med Windows interna kryptering (Active Directory / Windows Data Protection)
	// Detta gör att endast kontot som applikationen faktiskt körs som kan dekryptera nycklarna.
	.ProtectKeysWithDpapiNG();

```

### Option 2: Azure Key Vault & Blob Storage (best for cloud/containers)

If you run the application in the cloud or in containers, a local file path is a bad idea. Instead, you let a storage account hold the files while Azure Key Vault handles the encryption:

```csharp
using Microsoft.AspNetCore.DataProtection;
using Azure.Identity;

builder.Services.AddDataProtection()
	// Spara nyckelfilerna i en säker Blob Container i Azure
	.PersistKeysToAzureBlobStorage(new Uri("[https://mystorage.blob.core.windows.net/keys/auth-keys.xml](https://mystorage.blob.core.windows.net/keys/auth-keys.xml)"), new DefaultAzureCredential())

	// Kryptera nyckelfilerna med en nyckel i Azure Key Vault
	.ProtectKeysWithAzureKeyVault(new Uri("[https://myvault.vault.azure.net/keys/dataprotection-key](https://myvault.vault.azure.net/keys/dataprotection-key)"), new DefaultAzureCredential());

```

### Option 3: Database storage via Entity Framework Core (simple infrastructure)

If you want to avoid external file shares or cloud services, you can save the keys directly in a table in your existing SQL database.

1. Install the NuGet package: `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore`
2. Implement `IDataProtectionKeyContext` on your `DbContext`:

```csharp
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class MyDbContext : DbContext, IDataProtectionKeyContext
{
	public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

	// Denna tabell kommer automatiskt att hålla dina Data Protection-nycklar
	public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;
}

```

3. Enable storage in your `Program.cs`:

```csharp
builder.Services.AddDataProtection()
	// Spara säkert i databasen via ditt befintliga DbContext
	.PersistKeysToDbContext<MyDbContext>();

```

---

## How does the key lifecycle work under the hood?

Once you have enabled a permanent storage location, .NET takes care of the rest automatically through the following lifecycle:

1. **First startup:** .NET generates a master key with a default lifetime of 90 days and saves it encrypted in your chosen storage location.
2. **On restart / new release:** The application starts, loads the existing key from the permanent source, and continues validating all active user tokens seamlessly. Users notice absolutely nothing.
3. **Automatic key rotation:** After about 60 days, .NET creates a new key in the background. Once the 90 days have passed, the new key becomes active for *creating* new tokens, but the old key is kept in the archive so the application can *decrypt* older tokens that are still in circulation on clients.

*Remember: Make sure the service account running your web application (for example, `IIS_IUSRS` or your specific container identity) has full permissions (Read/Write/Create) on the storage location or database you choose. Otherwise, the application will throw a critical exception during startup.*

---

## Learn more about the topic (Microsoft Learn references)

If you want to dig even deeper into the architecture and see more advanced configuration options, the following official documentation from Microsoft Learn is recommended:

* [Introduction to Tag Helpers in ASP.NET Core](https://www.google.com/search?q=https://learn.microsoft.com/aspnet/core/mvc/views/tag-helpers/intro) – An introduction to how Tag Helpers work and how they differ from classic HTML Helpers.
* [Prevent Cross-Site Request Forgery (XSRF/CSRF) attacks in ASP.NET Core](https://www.google.com/search?q=https://learn.microsoft.com/aspnet/core/security/anti-request-forgery) – A detailed guide to configuring tokens, handling AJAX calls, and securing your form structures.
* [Configure ASP.NET Core Data Protection](https://www.google.com/search?q=https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview) – Everything you need to know about setting up encryption keys, specifying application names, and controlling expiration times.
* [Key storage providers in ASP.NET Core](https://www.google.com/search?q=https://learn.microsoft.com/aspnet/core/security/data-protection/implementation/key-storage-providers) – Technical specifications for implementing key storage in Azure, Entity Framework Core, Redis, and the file system.
