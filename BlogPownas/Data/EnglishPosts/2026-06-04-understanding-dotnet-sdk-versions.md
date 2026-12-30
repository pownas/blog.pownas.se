---
title: 'Understanding .NET SDK Versions: What Is the Difference Between 10.0.108, 10.0.204, and 10.0.300?'
date: '2026-06-04T07:15:00+02:00'
translationId: 2026-06-04-skillnader-mellan-dotnet-sdk
tags: ["csharp", "dotnet", "programmering"]
---

Have you ever looked at the version number of a .NET SDK and wondered why it jumps from `10.0.108` to `10.0.204` instead of following regular semantic versioning (SemVer)?

It's easy to think they're just random numbers, but the truth is that the last three digits of a .NET SDK version hide important information. By understanding how Microsoft packages its development tools, you can both secure your applications and prevent your CI/CD pipelines from suddenly failing.

In this post, we'll explain **Feature Bands** and how best to configure your `global.json` for a stable and secure development environment.

<!--more-->

---

## How .NET SDK versions work (Feature Bands)

Unlike the .NET Runtime (which follows strict SemVer to guarantee backward compatibility), the .NET SDK uses the last three digits (`XYZ` in `Major.Minor.Patch`) to represent **Feature Bands** and the **patch level**.

The structure of an SDK version such as `10.0.204` looks like this:

* **The hundreds digit (X):** Identifies which *Feature Band* the SDK belongs to. Each new feature band is usually released quarterly. They bring updated code analyzers, new C# compiler features, and tighter integration with specific versions of Visual Studio.
* **The last two digits (YZ):** Identify the *patch level* (servicing version). These are released monthly (often on "Patch Tuesday") and contain only security updates and bug fixes within that specific band.

### The three versions in practice

All three of these SDK versions build applications targeting the same underlying runtime (`net10.0`). The difference is entirely in the development tools and the strictness of the compiler:

* **.NET SDK 10.0.108:** Belongs to feature band `1xx` (the first stable band for .NET 10). It is generally shipped with that year's first stable Visual Studio release (e.g. VS 2026 version 18.0). The number `08` means this is the eighth monthly security update for this band.
* **.NET SDK 10.0.204:** Belongs to feature band `2xx` (released about 3 months after the first). It includes new productivity features in CLI/MSBuild, new analyzers, and tighter integration with, for example, Visual Studio 18.4. This is the fourth patch for the `2xx` band.
* **.NET SDK 10.0.300:** Belongs to feature band `3xx` (released another quarter later, tied to Visual Studio 18.6). Since the last two digits are `00`, this is the very first RTM release of the third feature band, which means it has not yet received any subsequent security patches within its own band.

---

## The best `global.json` setting for maximum security

When you set up a `global.json` for your project, you want to strike a perfect balance: **always use the latest security patches**, while **avoiding unexpected build failures** caused by a new feature band introducing stricter code analyzers.

If you have `TreatWarningsAsErrors` enabled in your project (which is best practice), a jump to a new feature band can suddenly flag old coding patterns as errors, and your pipeline can fail on an entirely unrelated Pull Request.

For the optimal balance between deterministic builds and maximum security, the following configuration is recommended:

```json
{
  "sdk": {
	"version": "10.0.108",
	"rollForward": "latestPatch",
	"allowPrerelease": false
  }
}

```

### Why is this the best strategy?

* **`"rollForward": "latestPatch"`**: This forces the .NET CLI to stay within the defined feature band (in this case `1xx`), while automatically picking up the latest monthly security patch installed on the machine or build server (e.g. if `10.0.109` is released). However, it does *not* allow the build to jump to `10.0.204` or `10.0.300`, protecting you from "breaking analyzers."
* **`"allowPrerelease": false`**: Ensures production builds never accidentally roll forward to an Alpha, Beta, or Release Candidate version of a future SDK that happens to be installed in the build environment.

### The strict alternative: Automate everything

If you manage all your SDK updates declaratively using tools like Dependabot or Renovate, or specify the exact version directly in your GitHub Actions (`actions/setup-dotnet`), you can choose to pin the version completely:

```json
{
  "sdk": {
	"version": "10.0.108",
	"rollForward": "disable"
  }
}

```

This gives you 100% deterministic builds, but it requires automated processes to update the string in `global.json` every month when Microsoft releases new security fixes. If you don't have that automation in place, `"latestPatch"` is the safest choice in practice.

---

## Official sources and further reading

Would you like to learn more about how the .NET team designs its versioning? Here are the official sources from Microsoft's documentation:

* **[Overview of .NET SDK versioning](https://learn.microsoft.com/en-us/dotnet/core/tools/sdk-versioning):** Describes in detail how the last three digits of an SDK version represent feature bands and how they map to Visual Studio releases.
* **[global.json overview - Matching rules](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json%3Ftabs%3Dnetcore3x%23matching-rules):** Documents exactly how `rollForward` policies are evaluated and how `allowPrerelease` affects SDK selection during compilation.
* **[How .NET is versioned](https://learn.microsoft.com/en-us/dotnet/core/versions/):** Explains the general principles of versioning across the .NET ecosystem, including the difference between LTS and STS support.
* **[Download .NET 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0):** The official download page and release history, where you can see current tables of released SDK versions and addressed CVE reports.
