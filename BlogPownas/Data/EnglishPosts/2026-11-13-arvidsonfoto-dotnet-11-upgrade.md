---
title: From .NET 10 to .NET 11 in One Evening – How Smoothly ArvidsonFoto.se Upgraded
date: '2026-11-13T18:45:00+02:00'
translationId: 2026-11-13-dotnet-11-migrering-av-arvidsonfoto
tags: ["programmering", "csharp", "dotnet"]
---

When Microsoft released **.NET 11 GA** (General Availability), I was ready. Since I had already run the **RC1** preview in a test environment and prepared the codebase, the actual migration from RC1 to the stable .NET 11 release took just one evening—and the entire site was up and running in production before bedtime.


<!--more-->
---

Here's an overview of what the journey from .NET 10 (via .NET 11 RC1) to the stable .NET 11 release looked like for my dad's nature photography website, [ArvidsonFoto.se](https://arvidsonfoto.se), including the specific configuration changes required and why upgrading to the modern .NET ecosystem has made moving to new versions a real pleasure.

## Why upgrade immediately at release?

For a hobby photography project with thousands of bird images and taxonomic lists, an upgrade is rarely about chasing the very latest language feature. Instead, it is about three things:

1. **Lifecycle management (LCM):** Keeping up with current releases avoids technical debt and large, painful "big bang" migrations every two or three years.
2. **Performance and memory management:** Each .NET version further refines the JIT (Just in time) compiler, garbage collection, and the response times of Minimal APIs—which is immediately noticeable on an image-heavy site.
3. **A cleaner codebase:** Regularly removing older workarounds keeps the project lightweight and easy to maintain.

## Preparing with .NET 11 RC1 made the difference

The secret to deploying to production on the same evening as the GA release is to take any potential bumps during the Release Candidate phase. By keeping the dependency tree small (custom semantic HTML/CSS/JS on the frontend and carefully selected, standards-oriented NuGet packages on the backend), there were almost no third-party packages to slow things down.

### 1. Target framework in `.csproj` (or `Directory.Build.props`)

The step from .NET 10 to .NET 11 in the project files basically meant changing `TargetFramework`. Since RC1 was already using `net11.0`, no changes were needed here on the GA evening itself—the work had already been done and verified:

```xml
<!-- Before (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
	<TargetFramework>net10.0</TargetFramework>
	<Nullable>enable</Nullable>
	<ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>

```

```xml
<!-- Efter (.NET 11 RC1 & GA) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
	<TargetFramework>net11.0</TargetFramework>
	<Nullable>enable</Nullable>
	<ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>

```

### 2. Central Package Management (`Directory.Packages.props`)

Thanks to Central Package Management, it was enough to update package versions in one place in the solution instead of tracking down every `.csproj` file. On release night, all that was needed was to remove the `-rc.1` suffix:

```xml
<!-- Before (.NET 11 RC1) -->
<Project>
  <PropertyGroup>
	<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
	<PackageVersion Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.0-rc.1.26451.2" />
	<PackageVersion Include="Microsoft.EntityFrameworkCore.Tools" Version="11.0.0-rc.1.26451.2" />
	<PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="11.0.0-rc.1.26451.2" />
  </ItemGroup>
</Project>

```

```xml
<!-- Efter (.NET 11 GA) -->
<Project>
  <PropertyGroup>
	<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
	<PackageVersion Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.0" />
	<PackageVersion Include="Microsoft.EntityFrameworkCore.Tools" Version="11.0.0" />
	<PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="11.0.0" />
  </ItemGroup>
</Project>

```

### 3. SDK pinning and `Dockerfile`

To ensure deterministic builds both locally and in CI/CD, I pin the SDK version in `global.json` and specify exact tags in the `Dockerfile`. Here too, the transition from RC1 to GA was a simple formality involving a few lines:

```dockerfile
# Before (.NET 11 RC1)
FROM mcr.microsoft.com/dotnet/sdk:11.0-rc.1 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "ArvidsonFoto.Web/ArvidsonFoto.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0-rc.1 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ArvidsonFoto.Web.dll"]

```

```dockerfile
# Efter (.NET 11 GA)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "ArvidsonFoto.Web/ArvidsonFoto.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ArvidsonFoto.Web.dll"]

```

## Release night itself: From RC1 to GA in under an hour

Once .NET 11 GA arrived and the final diffs above were committed, the rest was fully automated:

1. **Build and test in CI/CD:** The pipeline pulled the stable `11.0` images, ran all automated tests successfully, and built the new container image.
2. **Deployment:** The container was rolled out to production with minimal downtime.
3. **Verification:** A quick check of logs, image delivery, and API responses—no unexpected runtime errors, broken dependencies, or late-night troubleshooting.

## Lessons to take away

Migrating between major .NET versions today is light-years away from what it could look like ten years ago. Three principles have proven invaluable in my own projects:

* **Keep the dependency tree small:** The fewer heavy frameworks and third-party libraries you bring in, the faster you can move to the next .NET version.
* **Use `Directory.Packages.props`:** It saves a huge amount of time and reduces the risk of version conflicts with every upgrade.
* **Test RC releases early:** Spend an hour on RC1 or RC2 and GA night becomes a safe, uneventful routine task.

Dad's bird and nature photos are now running on .NET 11—ready for another year of photography expeditions!
