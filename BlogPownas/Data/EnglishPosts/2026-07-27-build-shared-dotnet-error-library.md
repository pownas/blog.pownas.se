---
title: 'Taming Error Handling: How to Build a Smart, Shared Error Library in .NET'
date: '2026-07-27T23:55:00+02:00'
translationId: 2026-07-27-delat-nuget-felbibliotek-i-dotnet
tags: ["programmering", "csharp", "dotnet", "arkitektur", "felhantering"]
---

In a growing microservice architecture or an organization with dozens of different applications, error handling quickly turns into the Wild West. One team returns raw strings, another throws generic `500 Internal Server Error` responses for validation errors, and a third invents its own endpoint format. When the architecture grows to around 20 apps with hundreds of unique internal error codes, the lack of consistency becomes a nightmare for both frontend developers and support technicians.

The solution is not to force every developer to write hundreds of lines of repetitive `try-catch` logic. The answer is to centralize the architecture in an internal, shared NuGet library.

Here's a blueprint for building a consistent, extensible, and secure error-handling library based on modern .NET architecture.

<!--more-->
---

## The challenge: Why aren't regular HTTP codes enough?

HTTP status codes are great for coarse-grained categorization (for example, *404 Not Found* or *400 Bad Request*). But in complex business systems, they simply aren't enough. If a user can't complete an order, it could be because:

1. The item is out of stock.
2. The user's payment card has expired.
3. The shipping address is outside the delivery area.

Technically, all three scenarios result in a business rule violation that can be mapped to `400 Bad Request` or `409 Conflict`. But the frontend app needs to know *exactly* what went wrong so it can show the right UI, and support needs a traceable error code.

Our shared library must therefore meet three requirements:

* **Follow standards:** Use **RFC 7807 (Problem Details)** for API responses.
* **Scale across domains:** Handle 100+ internal error codes without code chaos.
* **Be secure:** Protect sensitive internal information in production environments while making troubleshooting easier during development.

---

## The architecture behind the library

A robust error-handling library rests on three technical pillars: **Rich Domain Errors**, a **Centralized Error Translator**, and **Configurable Security**.

### 1. Structure error codes with "Smart Enums"

Dumping 300 error codes into a traditional, flat `enum` makes the code hard to read and maintain. Instead, we use rich objects (`records`) organized into logical domain files. This keeps the internal code, public description, and HTTP status code together in one place.

```csharp
// Shared base type in the library
public record ErrorDetails(string Code, string Description, int HttpStatus);

// Split into separate files per domain, but under the same namespace
public static class UserErrors
{
	public static readonly ErrorDetails NotFound = new("USR_001", "User not found.", 404);
	public static readonly ErrorDetails InvalidEmail = new("USR_002", "The email address has an invalid format.", 400);
}

public static class OrderErrors
{
	public static readonly ErrorDetails InsufficientStock = new("ORD_105", "Insufficient stock.", 409);
}

```

By wrapping these in a custom `BusinessException`, domain logic can throw errors in a semantic and clear way:

```csharp
public class BusinessException : Exception
{
	public ErrorDetails Error { get; }
	public string? InternalMessage { get; }

	public BusinessException(ErrorDetails error, string? internalMessage = null)
		: base(error.Description)
	{
		Error = error;
		InternalMessage = internalMessage;
	}
}

```

### 2. The engine: Centralized handling with `IExceptionHandler`

Starting with .NET 8, we use the `IExceptionHandler` interface to build our global error handler. It catches all unhandled exceptions in the application and translates them into standardized JSON according to RFC 7807.

Here we inject the internal error codes and the unique trace ID (`traceId`) directly into the `Extensions` object:

```csharp
public class GlobalExceptionHandler : IExceptionHandler
{
	private readonly ErrorHandlingOptions _options;
	private readonly ILogger<GlobalExceptionHandler> _logger;

	public GlobalExceptionHandler(ErrorHandlingOptions options, ILogger<GlobalExceptionHandler> logger)
	{
		_options = options;
		_logger = logger;
	}

	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		var traceId = httpContext.TraceIdentifier;
		var problemDetails = new ProblemDetails { Instance = httpContext.Request.Path };
		problemDetails.Extensions.Add("traceId", traceId);

		if (exception is BusinessException busEx)
		{
			problemDetails.Status = busEx.Error.HttpStatus;
			problemDetails.Title = "Business Rule Violation";
			problemDetails.Detail = busEx.Error.Description;
			problemDetails.Extensions.Add("errorCode", busEx.Error.Code);

			// ALWAYS log full details internally
			_logger.LogWarning("Error {Code} (Trace: {TraceId}): {Internal}", busEx.Error.Code, traceId, busEx.InternalMessage);

			if (_options.ExposeInternalMessages && !string.IsNullOrEmpty(busEx.InternalMessage))
			{
				problemDetails.Extensions.Add("internalMessage", busEx.InternalMessage);
			}
		}
		else
		{
			// Unexpected system errors (e.g. NullReferenceException)
			problemDetails.Status = StatusCodes.Status500InternalServerError;
			problemDetails.Title = "An unexpected error occurred";
			problemDetails.Detail = "An internal error occurred. Provide your Trace ID to support.";
			problemDetails.Extensions.Add("errorCode", "SYS_500");

			_logger.LogError(exception, "An unexpected error occurred (Trace: {TraceId})", traceId);

			if (_options.ExposeInternalMessages)
			{
				problemDetails.Extensions.Add("internalMessage", exception.Message);
			}
		}

		httpContext.Response.StatusCode = problemDetails.Status.Value;
		httpContext.Response.ContentType = "application/problem+json";
		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

		return true;
	}
}

```

### 3. Secure public APIs through the Options pattern

Behavior must be configurable. An internal microservice during development should be able to show technical details, while a public API exposed to the internet absolutely must not leak database IDs or stack traces.

By exposing a setting through an Extension Method, the implementation in consuming apps becomes extremely clean:

```csharp
// In the shared library
public class ErrorHandlingOptions
{
	public bool ExposeInternalMessages { get; set; } = false;
}

public static class ErrorHandlingExtensions
{
	public static IServiceCollection AddSharedErrorHandling(this IServiceCollection services, Action<ErrorHandlingOptions>? configure = null)
	{
		var options = new ErrorHandlingOptions();
		configure?.Invoke(options);

		services.AddSingleton(options);
		services.AddExceptionHandler<GlobalExceptionHandler>();
		services.AddProblemDetails();
		return services;
	}
}

```

---

## How applications consume the library

Once the architecture is in place, the barrier to using the library across your 20+ applications is minimal.

In a **public Gateway API**, the default setting (secure mode) is used:

```csharp
// Program.cs
builder.Services.AddSharedErrorHandling();

var app = builder.Build();
app.UseExceptionHandler(); // Aktiverar middleware-komponenten

```

In an **internal microservice** or during local development, developers can enable the convenient error mode:

```csharp
builder.Services.AddSharedErrorHandling(options =>
{
	options.ExposeInternalMessages = builder.Environment.IsDevelopment();
});

```

---

## CI/CD tips: Automated "Living Documentation"

One of the biggest problems with having 100+ unique error codes spread across different domain files is keeping documentation up to date for frontend teams. Since all error codes in the library are declared as `public static readonly ErrorDetails`, you can solve this completely automatically.

Write a unit test in the library's CI/CD pipeline that runs with every release. The test uses **reflection** to scan the library, collect all `ErrorDetails`, and generate a clean Markdown table or JSON file:

```csharp
[Fact]
public void Export_Error_Codes_To_Markdown()
{
	var errorFields = typeof(UserErrors).Assembly.GetTypes()
		.SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static))
		.Where(f => f.FieldType == typeof(ErrorDetails))
		.Select(f => (ErrorDetails)f.GetValue(null)!)
		.OrderBy(e => e.Code);

	var sb = new StringBuilder();
	sb.AppendLine("| Error code | Public description | HTTP status |");
	sb.AppendLine("|--------|--------------------|-------------|");
	foreach (var err in errorFields)
	{
		sb.AppendLine($"| {err.Code} | {err.Description} | {err.HttpStatus} |");
	}

	File.WriteAllText("../../../ERROR_CODES.md", sb.ToString());
}

```

This Markdown file can then be automatically pushed to your internal developer portal or Azure DevOps Wiki with every new version of the NuGet package. No manual documentation is required.

---

## Summary of the benefits

By investing time in a shared error-handling library, you gain several major benefits:

* **Better developer experience (DX):** Developers don't need to think about *how* errors should be returned; they simply throw a semantic exception.
* **Fewer security risks:** Sensitive system details are automatically masked in production through configurable encryption/removal of internal messages.
* **Faster troubleshooting:** Customer service and support can match a client's `traceId` or `errorCode` directly against logs to see exactly what caused the error.

---

## References and further reading

* **RFC 7807 - Problem Details for HTTP APIs:** The official IETF standard for structuring error messages in HTTP responses. [IETF Tools - RFC 7807](https://tools.ietf.org/html/rfc7807).
* **Error handling in ASP.NET Core:** Microsoft's official documentation on implementing `IExceptionHandler` and using `ProblemDetails` in modern .NET applications. [Microsoft Learn - Handle errors in ASP.NET Core web APIs](https://learn.microsoft.com/en-us/aspnet/core/web-api/handle-errors).
* **Ardalis.SmartEnum:** A popular pattern and library in the .NET ecosystem demonstrating the benefits of using rich classes instead of traditional enums. [GitHub - Ardalis.SmartEnum](https://github.com/ardalis/SmartEnum).
