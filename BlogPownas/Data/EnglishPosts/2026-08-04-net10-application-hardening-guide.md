---
title: 'Guide to Hardening .NET 10 Applications: From HTTP Headers to HMAC and Passkeys'
date: '2026-08-04T21:55:00+02:00'
translationId: 2026-08-04-net10-hardening
tags: ["programmering", "csharp", "dotnet", "säkerhet"]
---

Security in modern web applications is rarely about a single "silver bullet." It's about **Defense in Depth**—building overlapping layers of security so that if one layer's protection fails, the next is ready to stop the attacker.

With the release of **.NET 10**, Microsoft has introduced several new features for authentication, performance, and telemetry that make it easier than ever to build extremely secure applications—if you configure them correctly.

In this guide, we'll walk through how to harden your **Blazor, MVC, or Web API application in .NET 10**, from the basics to an advanced level.

<!--more-->
---

## 1. Network & security headers (CSP with dynamic nonce)

The default ASP.NET Core templates provide a secure foundation, but they lack HTTP headers to prevent clickjacking (*Clickjacking*), Cross-Site Scripting (XSS), and MIME sniffing.

### Dynamic CSP with Nonce and `MapStaticAssets()`

In .NET 10, the old `UseStaticFiles()` is replaced by `MapStaticAssets()`, which generates unique fingerprints (hashes) for static scripts and stylesheets during compilation. This lets you start using **SRI (Subresource Integrity)** or **script hashing** in your CSP instead of allowing broad `'self'` or `'unsafe-inline'`. The browser then executes only scripts whose SHA-256 hash exactly matches what the server built, and can use **Nonces** and **`'strict-dynamic'`**.

The **Content Security Policy (CSP)** itself is an open W3C standard for browsers, which means that the directives (`default-src`, `connect-src`, etc.) are not owned or changed by Microsoft.

What does change in **.NET 10 and .NET 11** is how **ASP.NET Core and Blazor work with CSP**. The framework makes it easier to build *stricter* policies without resorting to unsafe exceptions.

---

## 2. Built-in Nonce support in ASP.NET Core

Previously, you had to write your own middleware or use a third-party library to generate a unique *cryptographic token* (nonce) per request and include it in both the CSP header and every `<script nonce="...">` tag.

In .NET 10 and later, there is improved built-in support for **Nonces** and the CSP Level 3 concept `'strict-dynamic'`:

```csharp
// Exempel på modern Nonce-generering i .NET 10/11 middleware
app.Use(async (context, next) =>
{
	// Generera en unik nonce per HTTP-begäran
	var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
	context.Items["CSP-Nonce"] = nonce;

	// 'strict-dynamic' gör att skript som laddas av ett betrott nonce-skript automatiskt godkänns
	var csp = $"default-src 'self'; script-src 'nonce-{nonce}' 'strict-dynamic'; style-src 'self' 'nonce-{nonce}'; connect-src 'self' ws: wss:";

	context.Response.Headers.Append("Content-Security-Policy", csp);
	await next();
});

```

---

## 3. WebAssembly without `'unsafe-eval'` (Blazor WASM)

In older Blazor WebAssembly versions, `'unsafe-eval'` or `'wasm-unsafe-eval'` was sometimes needed so the .NET runtime could JIT-compile IL code in the browser.

* **The trend in .NET 10 / .NET 11:** Thanks to ongoing development of **Native AOT for WebAssembly** and an improved IL interpreter in .NET, you can increasingly run fully AOT-compiled Blazor WASM apps.
* **Security benefit:** In some cases, you can remove `'wasm-unsafe-eval'` entirely from your CSP if the app is fully AOT-compiled, locking down the client environment as much as possible.

---

## 4. Trusted Types (CSP Level 3 in Blazor)

One of the biggest security risks in single-page applications (SPAs) is DOM-based XSS when the framework writes strings directly to the DOM (for example, through `element.innerHTML`).

In .NET 10/11, Blazor's internal rendering has been adapted to support the browser's **Trusted Types**:

* Adding `require-trusted-types-for 'script';` to your CSP forces the browser to block all untrusted assignments to dangerous DOM properties.
* Blazor handles the creation of approved "policy objects" internally so the app doesn't crash.

---

### Summary checklist for .NET 10 / 11

| Action | The old way (.NET 6–8) | The new way (.NET 10–11) |
| --- | --- | --- |
| **Inline scripts/styles** | Often used `'unsafe-inline'` | Use **Nonces** or **script hashes** via `MapStaticAssets()`. |
| **WebAssembly execution** | Always required `'wasm-unsafe-eval'` | Aim for **Full AOT** to potentially remove this directive completely. |
| **Dynamic script loading** | Long lists of allowed domains in `script-src` | Use `'strict-dynamic'` together with a Nonce. |
| **DOM XSS protection** | Sanitization in code only | Complement CSP with `require-trusted-types-for 'script'`. |

### Explanation of Blazor-specific CSP directives

| Directive | Value | Why it was required in Blazor .NET 8 |
| --- | --- | --- |
| `connect-src` | `'self' ws: wss:` | SignalR establishes a WebSocket connection between the client and server. Without `ws:` and `wss:`, the connection fails and Blazor Server stops working. |
| `base-uri` | `'self'` | Blazor's router relies on `<base href="/" />` in `App.razor`. Without this directive, an attacker could try to inject an external base tag and redirect the app's resources. |
| `form-action` | `'self'` | Static SSR and *Enhanced Forms* were introduced in .NET 8. When the user submits a form, `form-action` must allow the target URL. |
| `script-src` | `'self' 'wasm-unsafe-eval'` | `.NET 8 WebAssembly` uses WebAssembly-compiled code in the browser. `'wasm-unsafe-eval'` allows WASM execution without opening things up to ordinary unsafe JavaScript `eval()`. |
| `style-src` | `'self' 'unsafe-inline'` | Blazor often uses component-specific inline styles and dynamic style handling during rendering. |

---

🔗 **References:**

* [Microsoft Learn: Enforce HTTPS and SSL in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/enforcing-ssl)
* [OWASP Secure Headers Project](https://owasp.org/www-project-secure-headers/)
* [Microsoft Learn: Static files in ASP.NET Core (MapStaticAssets)](https://learn.microsoft.com/aspnet/core/fundamentals/static-files)

---

## 5. Authentication & Identity: Passkeys in .NET 10

Using passwords is one of the biggest risk factors for phishing and data leaks. .NET 10 has built-in support for **Passkeys (WebAuthn / FIDO2)** directly in ASP.NET Core Identity.

### Benefits of Passkeys:

* **Phishing-resistant:** Authentication is bound to the domain name; the browser refuses to send the key to a fake domain.
* **No passwords to steal:** No hashed passwords are stored in your database that could be stolen in a breach.

### Global authorization policy

Set a "Deny by Default" policy across the entire application so all new endpoints automatically require authentication unless explicitly marked with `[AllowAnonymous]`.

```csharp
builder.Services.AddAuthorizationBuilder()
	.SetFallbackPolicy(new AuthorizationPolicyBuilder()
		.RequireAuthenticatedUser()
		.Build());

```

For Blazor WebAssembly, the **BFF (Backend For Frontend) pattern** is strongly recommended: no tokens are stored in the browser's `LocalStorage`; instead, they are handled through encrypted `HttpOnly`, `SameSite=Strict` cookies on the server.

🔗 **References:**

* [Microsoft Learn: ASP.NET Core Identity Overview](https://learn.microsoft.com/aspnet/core/security/authentication/identity)
* [FIDO Alliance: Passkeys Overview](https://fidoalliance.org/passkeys/)

---

## 6. Web API: Protection against replay attacks (HMAC + Nonce)

For sensitive APIs (for example, financial transactions or integrations between systems), standard JWT is not always enough. An attacker can capture a valid data packet and send it again (*Replay Attack*).

The strongest protection is based on three steps:

1. **Timestamp:** The call must be within ±5 minutes of the server's clock.
2. **Nonce cache:** Each call has a unique random token. If the same Nonce appears again within 5 minutes, the call is blocked immediately in the memory or Redis cache.
3. **HMAC-SHA256 signature:** A cryptographic hash is calculated over all parameters + body and verified in **constant time** to prevent timing attacks.

```
[Inkommande Anrop]
		│
		▼
1. Tidsstämpel inom ±5 min? ───────────No──► [401 Reject & Log Warning]
		│ Yes
		▼
2. Finns Nonce i Cache? ────────────────Yes──► [401 Reject & Log CRITICAL (Replay Attack!)]
		│ No (Spara Nonce i cache)
		▼
3. Stämmer HMAC-signaturen? ────────────No──► [401 Reject & Log Error]
		│ Yes
		▼
[Exekvera API Endpoint]

```

### Implement high-performance security logging in .NET 10

In .NET 10, we use partial methods and `[LoggerMessage]` for zero-allocation logging during attacks:

```csharp
public static partial class SecurityLogExtensions
{
	[LoggerMessage(EventId = 4004, Level = LogLevel.Critical, 
		Message = "REPLAY ATTACK UTPÅCKT! Nonce redan använd. ClientId: {ClientId}, Nonce: {Nonce}, IP: {RemoteIp}")]
	public static partial void LogReplayAttack(this ILogger logger, string clientId, string nonce, string remoteIp);
}

```

When comparing HMAC signatures, always use `CryptographicOperations.FixedTimeEquals()` instead of ordinary string comparisons (`==`) to eliminate microsecond differences that an attacker could measure.

🔗 **References:**

* [OWASP API Security Top 10](https://owasp.org/API-Security/)
* [Microsoft Learn: CryptographicOperations.FixedTimeEquals Method](https://www.google.com/search?q=https://learn.microsoft.com/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals)
* [Microsoft Learn: High-performance logging in .NET](https://www.google.com/search?q=https://learn.microsoft.com/dotnet/core/diagnostics/high-performance-logging)

---

## 7. Infrastructure & container hardening

Code security doesn't matter if the execution environment is wide open.

### Run as "Non-Root" in Docker

.NET 10 containers should always run as unprivileged users. If an attacker manages to execute code through a vulnerability, they must not get root privileges on the host server.

```dockerfile
# Använd den inbyggda opriviligierade användaren i .NET-containers
USER $APP_UID

```

### Kestrel limits for DoS protection

Limit how many resources a single client can consume to prevent *Slowloris* and memory-exhaustion attacks:

```csharp
builder.WebHost.ConfigureKestrel(options =>
{
	options.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // Exempel: Max 10 MB
	options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(15);
	options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
});

```

### Native AOT (Ahead-Of-Time)

In .NET 10, Native AOT support in Web APIs has matured significantly. By compiling the code directly to machine code, the JIT compiler is removed from the runtime environment. This reduces memory usage, speeds up startup, and reduces the attack surface because the code is harder to analyze through reverse engineering.

🔗 **References:**

* [Microsoft Learn: Secure .NET Docker images (Non-root user)](https://www.google.com/search?q=https://learn.microsoft.com/dotnet/core/docker/introduction%23non-root-user)
* [Microsoft Learn: ASP.NET Core Native AOT Deployment](https://learn.microsoft.com/aspnet/core/fundamentals/native-aot)

---

## 8. Supply chain security & data masking (PII)

### NuGet Audit in the build pipeline

Enable automatic dependency auditing directly in your project file (`.csproj`) or in a central `Directory.Build.props`:

```xml
<PropertyGroup>
  <NuGetAudit>true</NuGetAudit>
  <NuGetAuditMode>all</NuGetAuditMode>
  <NuGetAuditLevel>high</NuGetAuditLevel>
</PropertyGroup>

```

This makes the build fail immediately if someone includes a NuGet package with known vulnerabilities.

### Mask sensitive data in logs (PII Redaction)

Use the `Microsoft.Extensions.Compliance.Redaction` package to prevent social security numbers, credit cards, or passwords from being accidentally written to your logs.

```csharp
builder.Services.AddLogging(logging =>
{
	logging.EnableRedaction();
});

```

🔗 **References:**

* [Microsoft Learn: Auditing package dependencies for security vulnerabilities](https://learn.microsoft.com/nuget/concepts/auditing-packages)
* [Microsoft Learn: Telemetry data redaction in .NET](https://www.google.com/search?q=https://learn.microsoft.com/dotnet/core/diagnostics/telemetry-data-redaction)

---

## 9. Complete code example: HMAC + Nonce + Timestamp in .NET 10

Here's a complete, production-safe code example in **.NET 10** for your validation flow.

The example uses modern C# features such as **Primary Constructors** and **structured high-performance logging (`[LoggerMessage]`)**. This means logging is generated at compile time without unnecessary memory allocations (zero allocation), while every error source and potential security attack gets its own unique **EventID** in the application log.

---

### 9.1. High-performance log definitions (`HmacLogMessages.cs`)

By using `[LoggerMessage]`, .NET 10 creates an optimized logger that includes IP address, client ID, path, and nonces as structured searchable fields (ideal for Application Insights, Datadog, or Elasticsearch/OpenSearch).

```csharp
using Microsoft.Extensions.Logging;

namespace MyApi.Security;

public static partial class HmacLogMessages
{
	[LoggerMessage(EventId = 4001, Level = LogLevel.Warning, 
		Message = "HMAC-validering misslyckades: Obligatoriska headers saknas. IP: {RemoteIp}, Path: {Path}")]
	public static partial void LogMissingHeaders(this ILogger logger, string remoteIp, string path);

	[LoggerMessage(EventId = 4002, Level = LogLevel.Warning, 
		Message = "HMAC-validering misslyckades [Steg 1]: Ogiltigt format på tidsstämpel '{Timestamp}'. ClientId: {ClientId}, IP: {RemoteIp}")]
	public static partial void LogInvalidTimestampFormat(this ILogger logger, string timestamp, string clientId, string remoteIp);

	[LoggerMessage(EventId = 4003, Level = LogLevel.Warning, 
		Message = "HMAC-validering misslyckades [Steg 1]: Tidsstämpel utanför godkänt fönster (Time Skew). ClientId: {ClientId}, Tidsdiff: {TimeDiffSeconds}s, IP: {RemoteIp}")]
	public static partial void LogTimeSkewExceeded(this ILogger logger, string clientId, double timeDiffSeconds, string remoteIp);

	[LoggerMessage(EventId = 4004, Level = LogLevel.Critical, 
		Message = "SÄKERHETSVARNING [Steg 2]: Återuppspelningsattack upptäckt (Replay Attack)! Nonce redan använd. ClientId: {ClientId}, Nonce: {Nonce}, IP: {RemoteIp}, Path: {Path}")]
	public static partial void LogReplayAttackDetected(this ILogger logger, string clientId, string nonce, string remoteIp, string path);

	[LoggerMessage(EventId = 4005, Level = LogLevel.Warning, 
		Message = "HMAC-validering misslyckades: Okänd ClientId '{ClientId}'. IP: {RemoteIp}")]
	public static partial void LogUnknownClient(this ILogger logger, string clientId, string remoteIp);

	[LoggerMessage(EventId = 4006, Level = LogLevel.Error, 
		Message = "SÄKERHETSVARNING [Steg 3]: Ogiltig HMAC-signatur (Data ändrad eller fel nyckel). ClientId: {ClientId}, IP: {RemoteIp}, Path: {Path}")]
	public static partial void LogInvalidSignature(this ILogger logger, string clientId, string remoteIp, string path);

	[LoggerMessage(EventId = 4007, Level = LogLevel.Information, 
		Message = "HMAC-validering godkänd. ClientId: {ClientId}, Nonce: {Nonce}")]
	public static partial void LogValidationSuccess(this ILogger logger, string clientId, string nonce);
}

```

---

### 9.2. Client key service (`IClientSecretProvider.cs`)

A simple abstraction for looking up secret keys (in production, these are retrieved from Azure Key Vault, a database, or configuration).

```csharp
namespace MyApi.Security;

public interface IClientSecretProvider
{
	Task<string?> GetSecretAsync(string clientId);
}

public class InMemoryClientSecretProvider : IClientSecretProvider
{
	private readonly Dictionary<string, string> _secrets = new()
	{
		{ "partner_app_a", "KryptografiskHemligNyckelDeladMedKlienten123!" }
	};

	public Task<string?> GetSecretAsync(string clientId)
	{
		_secrets.TryGetValue(clientId, out var secret);
		return Task.FromResult(secret);
	}
}

```

---

### 9.3. Main component: `HmacValidationMiddleware.cs`

This middleware executes your three-step validation flow exactly as shown in the diagram.

```csharp
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace MyApi.Security;

public class HmacValidationMiddleware(
	RequestDelegate next,
	ILogger<HmacValidationMiddleware> logger,
	IMemoryCache cache,
	IClientSecretProvider secretProvider)
{
	private static readonly TimeSpan MaxTimeSkew = TimeSpan.FromMinutes(5);

	public async Task InvokeAsync(HttpContext context)
	{
		var remoteIp = context.Connection.RemoteIpAddress?.ToString() ?? "OKÄND";
		var path = context.Request.Path.Value ?? "";

		// ---------------------------------------------------------------------
		// PRE-CHECK: Läs ut nödvändiga headers
		// ---------------------------------------------------------------------
		if (!context.Request.Headers.TryGetValue("X-Client-Id", out var clientIdHeader) ||
			!context.Request.Headers.TryGetValue("X-Timestamp", out var timestampHeader) ||
			!context.Request.Headers.TryGetValue("X-Nonce", out var nonceHeader) ||
			!context.Request.Headers.TryGetValue("X-Signature", out var signatureHeader))
		{
			logger.LogMissingHeaders(remoteIp, path);
			await RejectAsync(context, "Obligatoriska säkerhets-headers saknas.");
			return;
		}

		string clientId = clientIdHeader.ToString();
		string nonce = nonceHeader.ToString();
		string rawTimestamp = timestampHeader.ToString();
		string providedSignature = signatureHeader.ToString();

		// ---------------------------------------------------------------------
		// STEG 1: Är Tidsstämpeln inom godkänt intervall? (±5 min)
		// ---------------------------------------------------------------------
		if (!long.TryParse(rawTimestamp, out var unixTimestamp))
		{
			logger.LogInvalidTimestampFormat(rawTimestamp, clientId, remoteIp);
			await RejectAsync(context, "Ogiltigt format på X-Timestamp (förväntar unix epoch sekunder).");
			return;
		}

		var requestTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
		var timeDifference = DateTimeOffset.UtcNow - requestTime;

		if (Math.Abs(timeDifference.TotalSeconds) > MaxTimeSkew.TotalSeconds)
		{
			logger.LogTimeSkewExceeded(clientId, timeDifference.TotalSeconds, remoteIp);
			await RejectAsync(context, $"Tidsstämpel utanför tillåtet fönster (±{MaxTimeSkew.TotalMinutes} minuter).");
			return;
		}

		// ---------------------------------------------------------------------
		// STEG 2: Finns (Client-Id + Nonce) i Cachen? (Skydd mot Replay Attack)
		// ---------------------------------------------------------------------
		var cacheKey = $"hmac_nonce:{clientId}:{nonce}";

		if (cache.TryGetValue(cacheKey, out _))
		{
			// CRITICAL LOG: Någon försöker spela upp ett tidigare anrop igen!
			logger.LogReplayAttackDetected(clientId, nonce, remoteIp, path);
			await RejectAsync(context, "Återuppspelningsattack upptäckt. Denna Nonce har redan använts.");
			return;
		}

		// ---------------------------------------------------------------------
		// STEG 3: Stämmer HMAC-signaturen?
		// ---------------------------------------------------------------------
		var secretKey = await secretProvider.GetSecretAsync(clientId);
		if (string.IsNullOrEmpty(secretKey))
		{
			logger.LogUnknownClient(clientId, remoteIp);
			await RejectAsync(context, "Ogiltig klient-identifierare.");
			return;
		}

		// Läs in request body och beräkna SHA256-hash
		string bodyHash = await ComputeBodyHashAsync(context.Request);

		// Bygg upp signaturunderlaget (Canonical String)
		var httpMethod = context.Request.Method.ToUpperInvariant();
		var rawDataToSign = $"{httpMethod}\n{path}\n{unixTimestamp}\n{nonce}\n{bodyHash}";

		// Beräkna HMAC-SHA256
		string expectedSignature = ComputeHmacSha256(rawDataToSign, secretKey);

		// Jämför signaturer i KONSTANT TID för att förhindra Timing Attacks
		byte[] providedBytes = Encoding.UTF8.GetBytes(providedSignature);
		byte[] expectedBytes = Encoding.UTF8.GetBytes(expectedSignature);

		if (!CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes))
		{
			// SECURITY ERROR: Signaturen stämmer inte (innehållet kan ha ändrats i transit)
			logger.LogInvalidSignature(clientId, remoteIp, path);
			await RejectAsync(context, "Ogiltig HMAC-signatur.");
			return;
		}

		// ---------------------------------------------------------------------
		// ALLA STEG GODKÄNDA: Spara Nonce i cachen med TTL = 5 min
		// ---------------------------------------------------------------------
		cache.Set(cacheKey, true, MaxTimeSkew);

		logger.LogValidationSuccess(clientId, nonce);

		// Fortsätt till API-endpointen
		await next(context);
	}

	/// <summary>
	/// Hjälpmetod för att läsa body utan att förstöra strömmen för downstream controllers.
	/// </summary>
	private static async Task<string> ComputeBodyHashAsync(HttpRequest request)
	{
		if (request.ContentLength is null or 0)
		{
			return string.Empty;
		}

		request.EnableBuffering();
		using var sha256 = SHA256.Create();
		var hashBytes = await sha256.ComputeHashAsync(request.Body);

		// Återställ strömmens position så att Controller/API-endpoint kan läsa den
		request.Body.Position = 0;

		return Convert.ToHexString(hashBytes).ToLowerInvariant();
	}

	private static string ComputeHmacSha256(string data, string secret)
	{
		var keyBytes = Encoding.UTF8.GetBytes(secret);
		var dataBytes = Encoding.UTF8.GetBytes(data);

		using var hmac = new HMACSHA256(keyBytes);
		var hash = hmac.ComputeHash(dataBytes);
		return Convert.ToHexString(hash).ToLowerInvariant();
	}

	/// <summary>
	/// Skickar ett strukturerat 401 Unauthorized ProblemDetails-svar.
	/// </summary>
	private static async Task RejectAsync(HttpContext context, string detail)
	{
		context.Response.StatusCode = StatusCodes.Status401Unauthorized;
		context.Response.ContentType = "application/problem+json";

		var problemDetails = new ProblemDetails
		{
			Status = StatusCodes.Status401Unauthorized,
			Title = "HMAC Autentisering Misslyckades",
			Detail = detail,
			Instance = context.Request.Path
		};

		await context.Response.WriteAsJsonAsync(problemDetails);
	}
}

```

---

### 9.4. Registration in `Program.cs`

To activate protection on your API routes, register the services and add the middleware to the pipeline.

```csharp
using MyApi.Security;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrera beroenden
builder.Services.AddControllers();
builder.Services.AddMemoryCache(); // Minnescache för Nonce-lagring
builder.Services.AddSingleton<IClientSecretProvider, InMemoryClientSecretProvider>();

var app = builder.Build();

app.UseHttpsRedirection();

// 2. Koppla Middleware enbart till API-rutter (t.ex. alla anrop under /api)
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), appBuilder =>
{
	appBuilder.UseMiddleware<HmacValidationMiddleware>();
});

app.MapControllers();

app.Run();

```

---

### 9.5. What makes this approach especially good in production:

1. **`[LoggerMessage]` (Zero-Allocation Logging):** Instead of traditional `logger.LogWarning($"Error...")`, which creates string allocations in memory on every call, the source generator creates high-performance logging code in .NET 10.
2. **Critical log EventIDs (4004 & 4006):** Replay attacks and invalid signatures are classified as `Critical` and `Error`, respectively, with unique ID numbers (4004 and 4006). You can easily set alerts in Azure Monitor / Datadog that trigger if these appear.
3. **`CryptographicOperations.FixedTimeEquals`:** Protects against side-channel attacks (*Timing Attacks*), where attackers measure response time in microseconds to guess the signature character by character.
4. **`EnableBuffering()` + `Position = 0`:** Allows the HTTP body to be read for the HMAC hash without destroying the stream for the controller layer.

---

## 10. Summary: .NET 10 hardening checklist

| Area | Action | Status |
| --- | --- | --- |
| **Headers** | Configure CSP with dynamic Nonce, HSTS, and X-Frame-Options | 🔳 |
| **Auth** | Implement Passkeys and set a fallback policy (`RequireAuthenticatedUser`) | 🔳 |
| **API** | Build protection against replay attacks with HMAC, Timestamp, and Nonce cache | 🔳 |
| **Infrastructure** | Run containers as `USER $APP_UID` and set strict Kestrel limits | 🔳 |
| **Logging** | Use `[LoggerMessage]` with EventIDs and data masking (Redaction) | 🔳 |
| **Dependencies** | Enable `<NuGetAudit>true</NuGetAudit>` in the project | 🔳 |


```