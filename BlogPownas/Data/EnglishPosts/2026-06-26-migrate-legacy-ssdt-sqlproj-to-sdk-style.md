---
title: Migrate your old SSDT database projects to SDK-style SQL projects
date: '2026-06-26T22:15:00+02:00'
translationId: 2026-06-26-migrera-gamla-ssdt-sqlproj-till-sdk-style-sqlproj
tags: ["csharp", "sql", "programmering"]
---

For those of us building modern .NET solutions—perhaps with a Vertical Slice architecture and our sights set on .NET 10—smooth CI/CD workflows are absolutely essential. Database projects have historically been a pain point in our Azure DevOps pipelines. Classic SQL Server Data Tools (SSDT) `.sqlproj` files are notorious for causing enormous merge conflicts because each individual file must be registered in a gigantic XML structure [1].

The solution is **SDK-style SQL projects**. By using Microsoft's `Microsoft.Build.Sql` SDK, we get minimal project files, wildcard inclusion of scripts, and fully cross-platform command-line builds.

Here's a complete guide to migrating your old database projects to the modern format, what the file structure should look like, and an important warning about support in Visual Studio 2026.

<!--more-->
---

## 1. The new project file (.sqlproj)

In a classic SSDT project, the XML file explicitly lists every table, view, and stored procedure with `<Build Include="..." />`. The new SDK format eliminates this entirely. The build engine automatically finds all `.sql` files in the folder, just as modern C# projects handle their `.cs` files [2].

Here's what a complete, modern `.sqlproj` file looks like when using the stable version **2.2.0**:

```xml
<Project Sdk="Microsoft.Build.Sql/2.2.0">
  <PropertyGroup>
	<Name>ApplikationsNamn.Database</Name>

	<DSP>Microsoft.Data.Tools.Schema.Sql.Sql160DatabaseSchemaProvider</DSP>

	<TargetFramework>netstandard2.0</TargetFramework>

	<ModelCollation>1035, CI</ModelCollation>
  </PropertyGroup>

  <ItemGroup>
	<PreDeploy Include="Scripts\Script.PreDeployment.sql" />
	<PostDeploy Include="Scripts\Script.PostDeployment.sql" />
  </ItemGroup>
</Project>

```

### What happened to TargetFramework v4.8?

Previously, projects often specified `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`. In the SDK style, we use `netstandard2.0` (or newer `net8.0`/`net10.0`) for the *build process* that produces the `.dacpac` file. If you have SQL CLR objects written in C# that *must* run in .NET Framework 4.8 inside SQL Server, it's recommended that you move these into a separate `.csproj` class library, which your `.sqlproj` can then reference [3].

---

## 2. The project's file structure on disk

Since you no longer have to maintain file references in the project file, you can focus on keeping a clean, logical structure on disk. When you add a new file to the file system, it is included in the build immediately.

```text
ApplikationsNamn.Database/
│
├── ApplikationsNamn.Database.sqlproj   <-- The streamlined SDK-style project file
│
├── Security/                             <-- Schemas and roles
│   └── AppSchema.sql
│
├── Tables/                               <-- All table DDL scripts
│   ├── Kunder.sql
│   └── Ordrar.sql
│
├── Views/                                <-- Views
│   └── V_AktivaOrdrar.sql
│
├── Programmability/                      <-- Stored procedures and functions
│   └── Sp_SkapaOrder.sql
│
└── Scripts/                              <-- Manually defined pre/post-deployment scripts
	├── Script.PreDeployment.sql
	└── Script.PostDeployment.sql

```

---

## 3. Important warning: Challenges in Visual Studio 2026

Although Microsoft has pushed hard for SDK-style projects in recent years, there is an important architectural aspect to be aware of: **DacFx (Data-Tier Application Framework), on which this is based, is currently optimized primarily for the Command Line Interface (CLI) and lightweight editors** [4].

Unfortunately, working with these projects in the full **Visual Studio 2026 IDE** can still be problematic.

### Why is this a problem in VS 2026?

1. **Loading and UI integration:** Visual Studio's built-in SQL Server Object Explorer (SSOX) and schema comparison tool (Schema Compare) are historically hard-coded for the older project format. This can cause files not to appear correctly in Solution Explorer if they weren't added through the IDE's own dialog boxes, even though wildcard inclusion builds them correctly.
2. **Performance:** The IDE can sometimes hang while updating references because it tries to build an internal model of the database in real time, a process that doesn't always sync perfectly with the `Microsoft.Build.Sql` engine in the background.

### Best practice for the future

To get the best possible developer experience in our future systems, the following workflow is recommended:

* **CI/CD and builds:** Use only the .NET CLI (`dotnet build`) to compile the project. It's lightning-fast, cross-platform, and works flawlessly in Azure DevOps or GitHub Actions [5].
* **Development environment:** Consider writing and editing SQL scripts in **VS Code** (with the *SQL Database Projects* extension) or **Azure Data Studio**. Both environments were built from the ground up to work directly with the DacFx engine and handle SDK-style projects much more natively than the traditional Visual Studio environment [6].
* **If you must use VS 2026:** Accept that some visual SQL management tools may behave unpredictably, and rely on the command line (`dotnet build` / `dotnet publish`) to ensure that your `.dacpac` builds correctly.

---

### References

1. [Microsoft Learn: MSBuild and SDK-style projects in SQL Server Data Tools](https://learn.microsoft.com/en-us/sql/ssdt/sdk-style-projects) - *Explains the basic concept and benefits of fewer merge conflicts.*
2. [NuGet Gallery: Microsoft.Build.Sql](https://www.nuget.org/packages/Microsoft.Build.Sql/2.2.0) - *Documentation and release history for version 2.2.0.*
3. [DacFx GitHub Repository - SDK Migration Guide](https://github.com/microsoft/DacFx) - *Detailed guides from the product team on how TFMs and references are handled in modern projects.*
4. [Microsoft Learn: SqlPackage in CI/CD pipelines](https://learn.microsoft.com/en-us/sql/tools/sqlpackage/sqlpackage-pipelines) - *Documents how DacFx is optimized for the CLI and automated builds.*
5. [Microsoft Learn: Build and Publish a database with dotnet build](https://learn.microsoft.com/en-us/sql/tools/sql-database-projects/concepts/build-publish-deploy) - *Confirms the command line's advantages for cross-platform builds.*
6. [SQL Database Projects extension for VS Code / Azure Data Studio](https://learn.microsoft.com/en-us/sql/tools/sql-database-projects/concepts/workspace) - *Microsoft's own recommendations for modern, lightweight SQL development environments with full support for the SDK style.*
