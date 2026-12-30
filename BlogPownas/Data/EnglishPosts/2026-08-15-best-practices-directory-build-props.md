---
title: 'Scale Your .NET Architecture: Best Practices for Directory.Build.props in Enterprise Environments'
date: '2026-08-15T20:20:00+02:00'
translationId: 2026-08-15-bra-i-directory-build-props-filen
tags: ["programmering", "csharp", "dotnet", "säkerhet"]
---

When a .NET solution grows from a handful of microservices to dozens or hundreds of projects, managing `.csproj` files quickly becomes an administrative nightmare. Manually synchronizing C# versions, code analysis rules, security policies, and build settings across the entire codebase inevitably leads to "configuration drift"—where different parts of the system are built using different rules.
The solution is Directory.Build.props. By placing this file in the root of your repository, MSBuild automatically imports its contents into all projects below it.
Here are the most important settings you should add to Directory.Build.props to ensure code quality, security, and deterministic builds in an enterprise environment.

<!--more-->

## 1. Code quality without compromise
In large teams, written guidelines for code quality aren't enough; the rules must be enforced by the compiler. Centralizing code analysis in MSBuild ensures that all developers and build servers work to exactly the same standard.

```xml
<PropertyGroup>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
  <AnalysisLevel>latest-recommended</AnalysisLevel>
</PropertyGroup>
```

 * TreatWarningsAsErrors: Turns compiler warnings into hard errors. This prevents the team from suffering "warning fatigue," where warnings are ignored until they pile up.
 * EnforceCodeStyleInBuild: Ensures that rules defined in your `.editorconfig` are validated during compilation, rather than appearing only as visual hints in the IDE.
 * AnalysisLevel: Automatically enables the latest recommended Roslyn analyzers for your installed SDK version.
🔗 Learn more: Microsoft Learn: MSBuild Code Analysis Properties

## 2. Automatic security audit of NuGet dependencies
Vulnerabilities in third-party libraries (Supply Chain Attacks) are one of the biggest threats to modern software. Starting with .NET 8/9, the .NET SDK has built-in support for auditing NuGet packages against known CVE databases during the build itself.

```xml
<PropertyGroup>
  <NuGetAudit>true</NuGetAudit>
  <NuGetAuditMode>all</NuGetAuditMode>
  <NuGetAuditLevel>low</NuGetAuditLevel>
</PropertyGroup>
``` 

 * NuGetAuditMode = all: The default setting checks only directly imported packages. Setting it to all forces MSBuild to also audit all transitive dependencies (packages brought in by your directly imported packages).
 * NuGetAuditLevel = low: Stops the build (if TreatWarningsAsErrors is enabled) as soon as a known vulnerability of low severity or higher is detected.
🔗 Learn more: Microsoft Learn: Auditing package dependencies

## 3. Deterministic builds and masking source code paths
In a CI/CD pipeline, you want to achieve two things:
 * Identical binaries: The same source code should produce exactly the same byte-for-byte output regardless of which agent builds it.
 * Security & cleanliness: Absolute paths from the build agent (for example, `D:\a\1\s\src\...`) should not leak into published binaries, PDB files, or stack traces.

```xml
<PropertyGroup>
  <Deterministic>true</Deterministic>
  <ContinuousIntegrationBuild Condition="'$(TF_BUILD)' == 'true' OR '$(GITHUB_ACTIONS)' == 'true'">true</ContinuousIntegrationBuild>
</PropertyGroup>
```

 * Deterministic: Removes machine-specific data such as timestamps and random GUIDs from compilation.
 * ContinuousIntegrationBuild: Maps all absolute file paths on the build agent to structured relative paths (for example, `/_/src/Program.cs`). By conditioning this on environment variables such as TF_BUILD (Azure DevOps) or GITHUB_ACTIONS, ordinary local paths on developers' computers are preserved so local debugging works smoothly.
🔗 Learn more: Microsoft Learn: C# Compiler Options for Deterministic Builds

## 4. A cleaner project structure with .NET Artifacts Output
Traditional .NET solutions clutter the codebase by creating `bin/` and `obj/` in every individual subproject. For large solutions, this makes cleanup, Git management, and CI scripts more difficult.

```xml
<PropertyGroup>
  <UseArtifactsOutput>true</UseArtifactsOutput>
</PropertyGroup>
```

With UseArtifactsOutput enabled, all build output is collected in a shared structure at the solution root:
`./artifacts/bin/`, `./artifacts/obj/`, and `./artifacts/package/`. This makes it extremely easy, for example in Azure Pipelines, to specify where artifacts and test results are located without having to search the entire tree.
🔗 Learn more: Microsoft Learn: Artifacts output layout

## 5. SourceLink: Seamless debugging of internal NuGet packages
If your company shares source code internally through its own NuGet packages, developers often run into the nightmare of being unable to step into code in an internal library. SourceLink solves this by embedding links to your Git repository directly in the symbol files (`.snupkg`).

```xml
<PropertyGroup>
  <PublishRepositoryUrl>true</PublishRepositoryUrl>
  <EmbedUntrackedSources>true</EmbedUntrackedSources>
  <IncludeSymbols>true</IncludeSymbols>
  <SymbolPackageFormat>snupkg</SymbolPackageFormat>
</PropertyGroup>
``` 

This lets Visual Studio and Rider automatically retrieve the exact version of the source file from Azure Repos or GitHub when a developer steps into (F11) a method from your internal NuGet package.
🔗 Learn more: Microsoft Learn: SourceLink Overview
The complete enterprise template
Create the file Directory.Build.props in the source root folder (next to your `.sln` file) and paste in the following baseline pattern:

```xml
<Project>
  <PropertyGroup>
	<!-- Språk & Grundinställningar -->
	<Nullable>enable</Nullable>
	<ImplicitUsings>enable</ImplicitUsings>

	<!-- Kodkvalitet & Analys -->
	<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
	<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
	<AnalysisLevel>latest-recommended</AnalysisLevel>

	<!-- Säkerhetsgranskning av NuGet-beroenden -->
	<NuGetAudit>true</NuGetAudit>
	<NuGetAuditMode>all</NuGetAuditMode>
	<NuGetAuditLevel>low</NuGetAuditLevel>

	<!-- Centraliserad bygg-output -->
	<UseArtifactsOutput>true</UseArtifactsOutput>

	<!-- Deterministiska byggen & Maskering av agent-sökvägar -->
	<Deterministic>true</Deterministic>
	<ContinuousIntegrationBuild Condition="'$(TF_BUILD)' == 'true' OR '$(GITHUB_ACTIONS)' == 'true'">true</ContinuousIntegrationBuild>

	<!-- SourceLink & Symboler -->
	<PublishRepositoryUrl>true</PublishRepositoryUrl>
	<EmbedUntrackedSources>true</EmbedUntrackedSources>
	<IncludeSymbols>true</IncludeSymbols>
	<SymbolPackageFormat>snupkg</SymbolPackageFormat>

	<!-- Företagsmetadata -->
	<Company>Ditt Företag AB</Company>
	<Copyright>Copyright © Ditt Företag AB $([System.DateTime]::Now.Year)</Copyright>
  </PropertyGroup>
</Project>
```

Introducing `Directory.Build.props` this way shifts the focus from reactive cleanup of technical debt to automatic, proactive quality assurance. It provides a safer flow from the local development machine all the way to production container images and serverless functions.

```