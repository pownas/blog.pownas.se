---
title: 🚀 Future-proof your codebase
date: '2026-04-26T07:37:14+02:00'
translationId: 2026-04-26-dotnet-livscykel-hantering
tags: ["csharp", "dotnet", "programmering"]
---

From several messy .NET 5–8 C# projects to a modern .NET 10 architecture.
<!--more-->

If you have worked with .NET for a while, you know exactly what a version upgrade tends to look like. When it is time for Lifecycle Management (LCM) and the application needs to be upgraded from .NET 6 to the next version, the big hunt begins. You have to open every .csproj file to update TargetFramework. Then you have to find all the NuGet packages and try to sync versions across your thirty different projects to avoid conflicts. Add to that a classic .sln file full of endless GUIDs that create merge conflicts in Git as soon as two developers add a file at the same time.
But it no longer has to be this way.
As **.NET 10** is released, the ecosystem has matured enormously. By combining four powerful tools, we can create an architecture where future upgrades (to .NET 11, 12, and beyond) can literally be done by changing a couple of lines of code in just one place.
Here is your guide to a modern, friction-free .NET solution.
## The four pillars of a modern .NET solution
To avoid redundancy and build an architecture ready for smooth LCM, we move configuration out of individual projects and centralize it. We use the following four components:
### 1. global.json – Pin the SDK version for the entire team
Have you ever heard “it works on my machine”? Often, this is because developers and CI/CD pipelines use different versions of the .NET SDK. By adding a global.json to the root of your repo, you make all environments use exactly the same compiler and tools.
```json
{
  "sdk": {
	"version": "10.0.100",
	"rollForward": "latestFeature"
  }
}

```
### 2. Directory.Build.props – Centralize your build rules
Instead of every project (Web.csproj, Api.csproj, Tests.csproj) declaring that it uses .NET 10, C# 14, and Nullable reference types, we put this in a Directory.Build.props file at the root level. MSBuild automatically inherits these settings for *all* projects below it.
```xml
<Project>
  <PropertyGroup>
	<TargetFramework>net10.0</TargetFramework>
	<LangVersion>latest</LangVersion>
	<Nullable>enable</Nullable>
	<ImplicitUsings>enable</ImplicitUsings>
	<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>

```
**LCM benefit:** The next time you upgrade the framework, you change net10.0 to net11.0 in exactly *one* place.
### 3. Directory.Packages.props – Central Package Management (CPM)
This is the end of “Dependency Hell.” With CPM, you determine the versions of your NuGet packages centrally. Your individual .csproj files only specify *which* packages they need, not *which version*.
```xml
<Project>
  <PropertyGroup>
	<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
	<PackageVersion Include="Azure.Storage.Blobs" Version="12.19.1" />
	<PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
  </ItemGroup>
</Project>

```
Your project files become extremely clean: <PackageReference Include="Azure.Storage.Blobs" />.
**LCM benefit:** You can now easily hook up tools such as Dependabot or Renovate that automatically create Pull Requests updating a single line across the entire repo when a new version is released.
### 4. .slnx – The solution to merge conflicts
We can finally say goodbye to the old .sln format. The new .slnx format is clean, XML-based, and completely free of magic GUID codes and strange formatting.
```xml
<Solution>
  <Project Path="src\MyWebProject\MyWebProject.csproj" />
  <Project Path="tests\MyTests\MyTests.csproj" />
</Solution>

```
## Before and after: What it actually looks like

<div class="table-container" markdown="1" Whiteout-fix>

| Property | Traditional .NET 5–8 | Modern .NET 10 |
| --- | --- | --- |
| **Package version management** | Scattered across each .csproj | Collected in Directory.Packages.props |
| **.NET framework version** | Hard-coded in each .csproj | Centralized in Directory.Build.props |
| **Solution file** | Hard-to-read .sln with GUIDs | Readable XML in .slnx |
| **SDK version** | Undefined (uses the latest on the machine) | Pinned via global.json |
| **LCM upgrade** | Days of search-and-replace and testing | Minutes of centralized changes |

</div>

## Summary: Why you should do this today
Migrating an older codebase to this structure usually takes no more than a few hours, but the return on investment (ROI) is enormous. By separating *configuration* from *code*, you build a repo designed to last.
When Lifecycle Management stops being an anxiety-inducing detective job across dozens of files and instead boils down to updating a few central parameters, you free up time for what actually matters: building value-creating features.
Take the step, create your `Directory.*` files, clean up your project files, and enjoy a modern, future-proof developer experience!


## Sources
Here are the official documentation links from Microsoft Learn that support the various concepts we covered. They are grouped by area so you or your team can easily read further about the details!
### 1. Central Package Management (Directory.Packages.props)
This describes how to enable ManagePackageVersionsCentrally and decouple package versions from individual .csproj files to avoid dependency conflicts (“Dependency Hell”).
 * **Documentation:** Central Package Management (CPM)
### 2. Centralizing build rules (Directory.Build.props)
This guide explains how MSBuild automatically looks for a Directory.Build.props higher up the folder structure to apply default settings (such as TargetFramework or the C# version) to all projects in the solution.
 * **Documentation:** Customize your build (Directory.Build.props)
### 3. Pinning SDK versions (global.json)
The official documentation on how the .NET CLI reads global.json to determine exactly which .NET SDK version (and associated roll-forward policy, rollForward) to use to build the repo.
 * **Documentation:** global.json overview
### 4. The new solution format (.slnx)
This is a newer addition to the .NET ecosystem. Although it started as a Preview in Visual Studio 2022, it is now being integrated more deeply into the .NET CLI and MSBuild.
 * **Documentation via CLI:** dotnet sln command *(Shows how the .NET CLI supports migrating to and managing .slnx instead of .sln)*
 * **Visual Studio Blog/Video:** Introducing support for the modern .slnx solution file format *(An overview by Mads Kristensen of how and why the format was introduced)*

Good luck with your future migrations.

```