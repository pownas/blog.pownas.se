---
title: '.slnx in .NET: The Future XML-Based Solution Format Explained'
date: '2026-10-16T08:38:00+02:00'
translationId: 2026-10-16-slnx-i-dotnet-framtidens-solution-format
tags: ["programmering", "csharp", "dotnet"]
---

If you've ever been hit by incomprehensible Git merge conflicts because of a `.sln` file, or sworn at the GUID chaos in Visual Studio, you have something very nice to look forward to.

As part of the development of modern .NET versions and Visual Studio, Microsoft has introduced **`.slnx` (XML Solution Format)**—a long-awaited modernization of the classic solution file.

In this guide, we'll cover everything you need to know about `.slnx`: from basic anatomy and conversion to advanced build configurations with **.NET Aspire**, **Azure DevOps pipelines**, and **Docker**.

<!--more-->
---

## 1. What is `.slnx`, and why do we need it?

The old `.sln` file was created over 20 years ago. It used a proprietary text format with its own key-value pairs and unique GUIDs (Globally Unique Identifiers) for both project types and individual projects. The result was a hard-to-read file where the smallest change in Visual Studio led to huge, incomprehensible Git diffs.

`.slnx` replaces this old format with **clean, declarative XML** that follows the same design philosophy as `.csproj` and MSBuild.

### The three biggest benefits of `.slnx`:

1. **No more GUID chaos:** Projects are identified by their relative file paths. No arbitrary GUIDs are created anymore.
2. **Conflict-free Git merges:** Because the structure is clean and stripped down, merge conflicts are rare when multiple team members add files or projects at the same time.
3. **Human-friendly:** You can finally open the solution file in a text editor, understand what it says, and edit it by hand without risking broken internal references that damage the project.

```mermaid
graph TD
	A[Gammal .sln-fil] -->|Proprietärt textformat| B(GUID-beroenden)
	A -->|Git Merge Conflicts| C(Svårläst historik)

	D[Ny .slnx-fil] -->|Ren XML-struktur| E(Människovänlig)
	D -->|Sökvägsbaserad| F(Git-vänlig & Deklarativ)

```

---

## 2. How to convert to `.slnx`

Moving to the new format doesn't require a major migration. You can do it directly in Visual Studio or through the terminal.

### Option A: In Visual Studio

1. Open your existing `.sln` solution in Visual Studio.
2. Go to **File** $\rightarrow$ **Save Solution As...** (or *Save solution as...*).
3. Choose the **XML Solution File (`*.slnx`)** file type from the dropdown and save.

### Option B: Using the .NET CLI

In newer .NET SDKs, you can convert directly from the command line with a single command:

```bash
dotnet sln migrate

```

---

## 3. Basic anatomy of a `.slnx` file

Let's look at what a complete `.slnx` file looks like. Here we can see how simple it is to declare projects, organize folders, link solution items, and set configurations.

```xml
<Solution>
  <!-- 1. Deklarera lösningens konfigurationer och plattformar -->
  <Configurations>
	<Platform Name="Any CPU" />
	<Configuration Name="Debug" />
	<Configuration Name="Release" />
  </Configurations>

  <!-- 2. Solution Items och Solution Folders -->
  <Folder Name="/Documentation/">
	<File Path="README.md" />
	<File Path="docs/architecture.drawio" />
  </Folder>

  <Folder Name="/Configuration/">
	<File Path="Directory.Build.props" />
	<File Path="Directory.Packages.props" />
	<File Path="global.json" />
  </Folder>

  <!-- 3. Ordinarie projektreferenser -->
  <Project Path="src/MyApi/MyApi.csproj" />
  <Project Path="src/CoreServices/CoreServices.csproj" />

  <!-- 4. Projekt placerade i nästlade Solution Folders -->
  <Folder Name="/Tests/">
	<Project Path="tests/MyApi.Tests/MyApi.Tests.csproj" />
  </Folder>

  <!-- 5. Globala egenskaper och inställningar -->
  <Properties Name="VisualStudio">
	<Property Name="OpenWith" Value="17" />
  </Properties>
</Solution>

```

### What do the different parts mean?

* **`<Project Path="..."/>`**: Declares a project. The path is relative to the `.slnx` file. No Type GUIDs are needed—the SDK automatically understands whether it's C#, F#, C++, VB.NET, or Docker Compose (`.dcproj`).
* **`<Folder Name="..."/>`**: Creates virtual folders in Solution Explorer. Folders can be nested through XML hierarchies or path syntax (for example, `Name="/Parent/Child/"`).
* **`<File Path="..."/>`**: Solution Items! Ideal for central files that don't belong to a single project, such as `README.md`, `Directory.Packages.props` (Central Package Management), or CI/CD pipelines.
* **`<Properties>`**: Sets global MSBuild and Visual Studio properties at the solution level.

---

## 4. Advanced: Conditional builds (e.g. include/exclude Aspire)

A great feature of `.slnx` is the ability to control the **build matrix** at the project level.

A common scenario in modern .NET development is using **.NET Aspire** for local orchestration. In `Debug` mode, the developer wants the Aspire AppHost running so they can easily start their entire microservice environment. But when the code is built in CI/CD in `Release` mode, we **don't** want the Aspire orchestrator to be built or included.

In `.slnx`, this is handled with the `<Build ... Build="false"/>` element:

```xml
<Solution>
  <Configurations>
	<Platform Name="Any CPU" />
	<Configuration Name="Debug" />
	<Configuration Name="Release" />
  </Configurations>

  <!-- Vanliga tjänster som byggs i ALLA konfigurationer -->
  <Project Path="src/MyApi/MyApi.csproj" />
  <Project Path="src/CoreServices/CoreServices.csproj" />

  <!-- .NET Aspire AppHost: Inkluderas BARA i Debug -->
  <Project Path="src/MyAspireApp.AppHost/MyAspireApp.AppHost.csproj">
	<!-- Instruerar MSBuild/VS att helt ignorera projektet i Release -->
	<Build Solution="Release|Any CPU" Build="false" />
  </Project>
</Solution>

```

### How it works in practice:

* **When you run `dotnet build -c Debug`:** All projects, including `.AppHost`, are built.
* **When you run `dotnet build -c Release`:** MSBuild reads the rule and **skips** `MyAspireApp.AppHost.csproj`.
* **In Visual Studio:** If you switch the dropdown to *Release*, the build checkbox is automatically cleared in Visual Studio's *Configuration Manager*.

---

## 5. Integrate `.slnx` into an Azure DevOps Pipeline

How do we handle this in an automated CI/CD pipeline? There are two great approaches.

```mermaid
flowchart LR
	A[Azure DevOps Pipeline Start] --> B{Välj strategi}

	B -->|Alternativ 1: Befintlig .slnx| C[dotnet build -c Release]
	C --> D[MSBuild läser Build=false]
	D --> E[Aspire exkluderas automatiskt]

	B -->|Alternativ 2: Dynamisk .slnx| F[PowerShell-skript sök csproj]
	F --> G[Skapa temporär ProductionBuild.slnx utan AppHost]
	G --> H[dotnet build ProductionBuild.slnx]

```

### Option 1: Use the existing `.slnx` file (simplest)

Since your `.slnx` file already contains the `<Build Build="false" Solution="Release|Any CPU"/>` rule, you don't need to do anything complicated in the pipeline. Just run a standard build step with `-c Release`:

```yaml
trigger:
  - main

pool:
  vmImage: 'ubuntu-latest'

steps:
- task: UseDotNet@2
  inputs:
	packageType: 'sdk'
	version: '9.x'

- task: DotNetCoreCLI@2
  displayName: 'Bygg Solution i Release (Hoppar automatiskt över Aspire)'
  inputs:
	command: 'build'
	projects: 'MySolution.slnx'
	arguments: '-c Release'

```

### Option 2: Generate a completely new, clean `.slnx` dynamically in the pipeline

If you prefer the pipeline to generate a completely clean solution file containing only the projects that should go to production (and completely ignore your local `.slnx`), you can use the .NET CLI together with PowerShell:

```yaml
trigger:
  - main

pool:
  vmImage: 'ubuntu-latest'

steps:
- task: UseDotNet@2
  inputs:
	packageType: 'sdk'
	version: '9.x'

- task: PowerShell@2
  displayName: 'Generera dynamisk .slnx utan Aspire'
  inputs:
	targetType: 'inline'
	script: |
	  # 1. Skapa en ny tom solution med det nya .slnx-formatet
	  dotnet new sln -n ProductionBuild --format slnx

	  # 2. Sök upp alla .csproj-filer men filtrera bort Aspire AppHost
	  $projects = Get-ChildItem -Recurse -Filter *.csproj | 
				  Where-Object { $_.FullName -notlike "*AppHost*" } | 
				  Select-Object -ExpandProperty FullName

	  # 3. Lägg till de godkända projekten i den nya .slnx-filen
	  foreach ($proj in $projects) {
		  dotnet sln ProductionBuild.slnx add $proj
	  }

	  Write-Host "Genererad .slnx-fil innehåller följande projekt:"
	  Get-Content ProductionBuild.slnx

- task: DotNetCoreCLI@2
  displayName: 'Bygg den dynamiskt genererade solution-filen'
  inputs:
	command: 'build'
	projects: 'ProductionBuild.slnx'
	arguments: '-c Release'

```

---

## 6. Handle `.slnx` in a multi-stage Dockerfile

When building Docker images for your services, you want to keep your Docker build context as clean and fast as possible.

When using `.slnx` in Docker, you have two good patterns:

### Pattern A: Build through `.slnx` with `-c Release`

In this pattern, you copy in your `.slnx` file and your project files. When you run `dotnet publish -c Release`, Aspire is automatically excluded by MSBuild thanks to the configuration in `.slnx`. You don't even need to copy the Aspire source into the Docker container!

```dockerfile
# STAGE 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# 1. Kopiera solution-filen och projektfilerna för effektiv restore-caching
COPY ["MySolution.slnx", "./"]
COPY ["src/MyApi/MyApi.csproj", "src/MyApi/"]
COPY ["src/CoreServices/CoreServices.csproj", "src/CoreServices/"]

# 2. Återställ beroenden
RUN dotnet restore "MySolution.slnx"

# 3. Kopiera resten av källkoden (exklusive AppHost om du vill)
COPY . .

# 4. Publicera specifik tjänst eller hela solutionen i Release mode.
# Eftersom .slnx har Build="false" för Release hoppas Aspire över helt.
RUN dotnet publish "src/MyApi/MyApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# STAGE 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyApi.dll"]

```

### Pattern B: Build directly from `.csproj` (independent of the solution file)

In a pure microservice architecture, it is often even better to make the Dockerfile completely independent of the solution file and just build the specific API directly:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Kopiera endast den relevanta tjänsten och dess interna bibliotek
COPY ["src/MyApi/MyApi.csproj", "src/MyApi/"]
COPY ["src/CoreServices/CoreServices.csproj", "src/CoreServices/"]

RUN dotnet restore "src/MyApi/MyApi.csproj"

COPY src/MyApi/ src/MyApi/
COPY src/CoreServices/ src/CoreServices/

WORKDIR "/src/src/MyApi"
RUN dotnet publish "MyApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyApi.dll"]

```

---

## Summary: `.slnx` checklist

* **Create/Migrate:** Use `dotnet sln migrate` or *Save As* in Visual Studio to move on from the old `.sln`.
* **Organize:** Use `<Folder>` and `<File>` to keep architecture diagrams, `.props` files, and pipeline scripts organized directly in Solution Explorer.
* **Build control:** Use `<Build Build="false" Solution="Release|Any CPU"/>` to exclude development tools such as .NET Aspire in production.
* **CI/CD:** Either use the existing `.slnx` file in `Release` mode, or use `dotnet new sln --format slnx` in your pipelines for dynamic builds.

The new `.slnx` format completes the cleanup of the .NET ecosystem. It's time to wave goodbye to 20-year-old GUID files and welcome a cleaner developer experience!

Here's a consolidated reference list of relevant sources and documentation links for further exploration of the `.slnx`, MSBuild, and .NET Aspire concepts covered in this guide.

---

### References & sources

#### Official Microsoft documentation (`learn.microsoft.com`)

1. **Microsoft Learn – Solution files in Visual Studio and .NET CLI**
* *Description:* Official documentation on how solution files are handled in the .NET ecosystem and the introduction of the new XML-based `.slnx` format.
* *Link:* [learn.microsoft.com/visualstudio/ide/solutions-and-projects-in-visual-studio](https://learn.microsoft.com/visualstudio/ide/solutions-and-projects-in-visual-studio)


2. **Microsoft Learn – .NET CLI `dotnet sln` Command**
* *Description:* Reference guide for `.NET CLI` commands, including handling solution files, migration with `dotnet sln migrate`, and creating new solution files with format flags.
* *Link:* [learn.microsoft.com/dotnet/core/tools/dotnet-sln](https://learn.microsoft.com/dotnet/core/tools/dotnet-sln)


3. **Microsoft Learn – Configure Build Configurations in Visual Studio**
* *Description:* Explanation of how configurations (`Debug` / `Release`) and platform mappings work at the solution and project levels in Visual Studio and MSBuild.
* *Link:* [learn.microsoft.com/visualstudio/ide/understanding-build-configurations](https://learn.microsoft.com/visualstudio/ide/understanding-build-configurations)


4. **Microsoft Learn – .NET Aspire Overview & Tooling**
* *Description:* An overview of .NET Aspire, how the `AppHost` project works, and recommended patterns for excluding orchestration from production builds and Docker environments.
* *Link:* [learn.microsoft.com/dotnet/aspire/get-started/aspire-overview](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview)


5. **Microsoft Learn – Containerize a .NET app with `dotnet publish**`
* *Description:* Official guide to building and publishing .NET applications in Docker and containerized environments.
* *Link:* [learn.microsoft.com/dotnet/core/docker/build-container](https://learn.microsoft.com/dotnet/core/docker/build-container)



---

#### GitHub & community sources

6. **MSBuild Repository (GitHub) – XML Solution Format Specification (`.slnx`)**
* *Description:* MSBuild's official GitHub repository, documenting the specification, XML schema, and discussions behind the new `.slnx` format.
* *Link:* [github.com/dotnet/msbuild](https://github.com/dotnet/msbuild)


7. **Developer Community (Microsoft) – Proposal for Human-Readable Solution Files**
* *Description:* The background and developer discussion in the Microsoft Developer Community that led to replacing the classic `.sln` format with `.slnx`.
* *Link:* [developercommunity.visualstudio.com](https://developercommunity.visualstudio.com)


8. **Azure DevOps Pipelines Schema Reference (`azure-pipelines.yml`)**
* *Description:* Documentation and syntax reference for build steps such as `PowerShell@2`, `UseDotNet@2`, and `DotNetCoreCLI@2` in Azure Pipelines.
* *Link:* [learn.microsoft.com/azure/devops/pipelines/yaml-schema](https://learn.microsoft.com/azure/devops/pipelines/yaml-schema)

```