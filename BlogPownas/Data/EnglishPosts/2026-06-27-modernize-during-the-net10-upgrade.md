---
title: Modernize your build structure when upgrading to .NET 10
date: '2026-06-27T23:15:00+02:00'
translationId: 2026-06-27-modernisera-vid-net10-uppgraderingen
tags: ["csharp", "sql", "programmering"]
---

Moving directly from a .NET 8 application—especially one carrying legacy baggage—to .NET 10 is a fantastic opportunity not only to upgrade the framework, but also to clear away technical debt. To make the codebase easier to manage, consistent, and future-proof, the focus should be on centralizing settings, making more use of the compiler, and implementing modern architectural patterns.

In this article, we'll go through how to set up a modern, streamlined project structure from scratch using the new `.slnx` format, `global.json`, `Directory.Build.props`, and Central Package Management (CPM with `Directory.Packages.props`).

<!--more-->
---

## The optimal file structure on disk
To take advantage of modern MSBuild features, it's important for files to be in the right place. By placing configuration files in the root of your repository, you avoid duplicating settings in every individual `.csproj` project, and the new `.slnx` format makes the root itself much cleaner.
This is what the root of your modern .NET 10 project should look like:

```text
📁 MittProjekt/
 ├── 📄 MittProjekt.slnx                # The modern, clean solution file
 ├── 📄 .SolutionItems.csproj           # Collects documentation, pipeline YAML, and configuration files
 ├── 📄 global.json                     # Pins the SDK version
 ├── 📄 Directory.Build.props           # Global compiler settings
 ├── 📄 Directory.Packages.props        # Central Package Management (CPM)
 ├── 📄 .editorconfig                   # Code standards for the entire project
 ├── 📁 artifacts/                      # (Generated automatically) All build output goes here
 ├── 📁 docs/                           # Project documentation (Markdown, etc.)
 ├── 📁 src/                            # Source code
 │    ├── 📁 MittProjekt.Api/
 │    │    └── 📄 MittProjekt.Api.csproj
 │    └── 📁 MittProjekt.Core/
 │         └── 📄 MittProjekt.Core.csproj
 └── 📁 tests/                          # Unit tests
	  └── 📁 MittProjekt.Tests/
		   └── 📄 MittProjekt.Tests.csproj
```

## 1. Global.json – Pin the SDK version
The first step toward a predictable build workflow is to ensure that all developers and build servers use the same version of the .NET SDK. The best way to handle this is with a global.json in the repo root.

**global.json**
```json
{
  "sdk": {
	"version": "10.0.100",
	"rollForward": "latestFeature"
  }
}
```

*Tip: rollForward lets the system use newer patch versions of the SDK if exactly 10.0.100 isn't installed, reducing friction for developers.*

## 2. The new modern .slnx format
One of the most welcome additions in Visual Studio 2026 is full support for .slnx. The old .sln format was notorious for consisting of hundreds of incomprehensible GUIDs that constantly caused painful merge conflicts in Git. The new format is clean, readable XML.

**Here's how to upgrade:** Select your existing solution in Visual Studio 2026, choose "Save as..." and save it as a .slnx file. Suddenly, your solution shrinks to just a few lines.

### Smart handling of root files with a NoBuild project
A classic .NET problem is keeping track of files such as .editorconfig, pipeline YAML, or Markdown files in a /docs/ or /wiki/ directory directly inside Visual Studio. Instead of struggling with old "Solution Folders," create an invisible project, for example .SolutionItems.csproj.

**.SolutionItems.csproj**
By setting the project to NoBuild, it will never be part of the compilation, but will serve only as a convenient collection point in the IDE.
```xml
<Project Sdk="Microsoft.Build.NoTargets/3.7.0">
  <PropertyGroup>
	<TargetFramework>net10.0</TargetFramework>
	<IsPackable>false</IsPackable>
	<GenerateDependencyFile>false</GenerateDependencyFile>
  </PropertyGroup>

  <ItemGroup>
	<None Include="*\**" Exclude="**\bin\**;**\obj\**;**\.git\**;**\.vs\**" />
	<None Include="docs\**\*.md" />
	<None Include="wiki\**\*.md" />
	<None Include="..\.editorconfig" />
	<None Include="..\Directory.Build.props" />
	<None Include="..\Directory.Packages.props" />
  </ItemGroup>
</Project>
```

**Integrate it into .slnx:**
In your new .slnx file, add a reference to this project and set `Project="false"`, explicitly indicating that it should not be built by setting `Build="false"` (and optionally `Deploy="false"`).

**MittProjekt.slnx**
```xml
<Solution>
  <Project Path=".SolutionItems.csproj" Project="false" Build="false" Deploy="false" />

  <Project Path="src\MittProjekt.Api\MittProjekt.Api.csproj" />
  <Project Path="src\MittProjekt.Core\MittProjekt.Core.csproj" />
  <Project Path="tests\MittProjekt.Tests\MittProjekt.Tests.csproj" />
</Solution>
```

## 3. Centralized project configuration (Directory.Build.props)
With `Directory.Build.props`, you gather all MSBuild settings that should apply to the entire solution.

**Directory.Build.props**
```xml
<Project>
  <PropertyGroup>
	<TargetFramework>net10.0</TargetFramework>
	<ImplicitUsings>enable</ImplicitUsings>
	<Nullable>enable</Nullable>

	<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
	<TreatWarningsAsErrors>true</TreatWarningsAsErrors>

	<UseArtifactsOutput>true</UseArtifactsOutput>
  </PropertyGroup>
</Project>
```

### Explanation of the flags in Directory.Build.props:
 * **`<Nullable>enable</Nullable>`:** If legacy code doesn't already use this, now is the time. It essentially eliminates NullReferenceException from your codebase.
 * **`<ImplicitUsings>enable</ImplicitUsings>`:** Lets the compiler inject common namespaces automatically, cleaning up the top of all your files.
 * **`<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>`:** Enforces the code style from your .editorconfig during compilation.
 * **`<UseArtifactsOutput>true</UseArtifactsOutput>`:** A fantastic feature that stops cluttering every project folder with bin and obj. Instead, a shared artifacts folder is generated in the root directory. This speeds up build times, avoids file locks, and makes it incredibly easy to clean the solution.

## 4. Central Package Management (CPM)
Having different NuGet versions in different projects within the same solution is a classic source of bugs. With CPM, you define a package's `<PackageVersion>` in *one* place.

**Directory.Packages.props**
```xml
<Project>
  <PropertyGroup>
	<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
	<CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled> <!-- Also pins transitive dependencies to the version specified here -->
  </PropertyGroup>

  <ItemGroup>
	<PackageVersion Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
	<PackageVersion Include="Swashbuckle.AspNetCore" Version="6.5.0" />
  </ItemGroup>
</Project>
```

In your individual `.csproj` files, you now specify only the package's `<PackageReference>` *without* a version:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
</ItemGroup>
```

### Explanation of the CPM flags:
 * **`<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>`:** This enables CPM and makes all package versions managed from Directory.Packages.props.
 * **`<CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>`:** This flag is critical for modern security management. It ensures that if a package you use pulls in an underlying package (a transitive dependency) with a known vulnerability, you can "pin" that underlying package to a secure version directly in your central file, without having to install it explicitly in all your projects.

## 5. Take advantage of modern C# features (C# 13 & 14)
When you move to .NET 10, you get features that drastically reduce boilerplate code:
 * **Primary Constructors:** Make Dependency Injection much cleaner: public class MyService(ILogger<MyService> logger) { ... }.
 * **Collection Expressions:** Greatly simplify initializing lists. Instead of new List<int> { 1, 2, 3 }, you can simply write [1, 2, 3].
 * **The field keyword (field in C# 14):** If you have properties with custom logic, you no longer need to declare hidden private variables (backing fields). The field keyword does this automatically.

## 6. Architecture and dependencies
 * **From N-tier to feature-focused:** Moving away from traditional, deeply nested layer architectures toward a more feature-oriented structure, such as **Vertical Slice Architecture**, is often a relief for legacy codebases. By encapsulating everything related to a specific feature (API endpoint, domain logic, database call) in an isolated "slice," you reduce the risk of accidentally breaking functionality.

## 7. DevOps and build workflows
Modernizing the code is only half the job; how it is built and deployed matters just as much.
 * **Built-in container support:** With `dotnet publish -t:PublishContainer`, your application is packaged in an OCI-compliant image directly from the SDK. You can often throw away complex Dockerfiles and let .NET handle image optimization and securing it to run as *non-root*.
 * **CI/CD optimization:** By leveraging UseArtifactsOutput and introducing lock files (`packages.lock.json`) together with CPM, you optimize NuGet package caching and can often halve build times in your pipelines.

## Summary: Take control of your codebase

Ultimately, upgrading from .NET 8 to .NET 10 is about much more than just changing a number in a configuration file. It's the perfect window of opportunity to pay off technical debt and bring the entire developer experience (DX, Developer Experience) up to modern standards. By implementing the steps in this article, you move from a fragmented, cumbersome legacy structure to an environment that is predictable, lightning-fast, and a pleasure to work in.

**A quick recap of your new modern setup:**

* **.slnx and NoBuild projects:** Say goodbye forever to unwieldy merge conflicts in your solution file. The clean XML structure combined with an invisible `.SolutionItems` project gives you full control over documentation and global configuration files directly in Visual Studio.
* **Centralized structure:** With `Directory.Build.props` and Central Package Management (CPM) via `Directory.Packages.props`, you define MSBuild rules and NuGet versions from *one* place for the entire solution.
* **Enforced code quality:** Let the compiler do the heavy lifting. By combining `.editorconfig`, `<Nullable>enable</Nullable>`, and `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>`, the build server refuses to accept sloppy code.
* **A tidy build workflow:** `<UseArtifactsOutput>true</UseArtifactsOutput>` frees your project directories from the clutter of `bin` and `obj` by moving them to a central `/artifacts/` location, and built-in container support makes separate Dockerfiles redundant.

### Closing words

It takes an initial investment of time to set up this architecture. Most likely, you'll need to spend an afternoon wrestling with compiler warnings, version conflicts, and broken namespaces when you first roll this out for a legacy application.

But the return on that investment is massive. You get a codebase that's trivial to maintain, CI/CD pipelines that shave minutes off every build, and an architecture where you can focus on building new features instead of constantly patching the old ones.

So take a step back, open the root directory, convert your solution by saving it as `.slnx`, and start cleaning up. Both your future self and your team members will thank you.

Good luck with the upgrade!

### References and further reading
 * **Example of NoBuild Solution Items:** [See an implementation of .SolutionItems.csproj in ArvidsonFoto-MVC-NET-web](https://github.com/pownas/ArvidsonFoto-MVC-NET-web/blob/dev/.SolutionItems.csproj)
 * **Example of modern .slnx:** [See how .slnx is introduced in Visual Studio](https://devblogs.microsoft.com/dotnet/introducing-slnx-support-dotnet-cli/)
 * **Directory.Build.props and structure:** [Microsoft Learn: Customize your build](https://learn.microsoft.com/en-us/visualstudio/msbuild/customize-your-build?view=visualstudio)
 * **Artifacts Output (UseArtifactsOutput):** [Microsoft Learn: Artifacts output layout](https://learn.microsoft.com/en-us/dotnet/core/sdk/artifacts-output)
 * **Central Package Management (CPM):** [Microsoft Learn: Central Package Management](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management)
 * **Built-in container support:** [Microsoft Learn: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/containers/sdk-publish) and [Microsoft Learn - Tutorial: Containerize a .NET app](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)
