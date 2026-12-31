---
title: '🔐 Secure your Software Supply Chain: How to automate SBOMs with Microsoft Sbom Tool and CycloneDX'
date: '2026-05-24T14:00:00+02:00'
translationId: 2026-05-24-software-supply-chain-sbom
tags: ["csharp", "dotnet", "programmering", "verktyg", "säkerhet"]
---

At a time when cyberattacks are increasingly targeting the software supply chain, the concept of **SBOM (Software Bill of Materials)** has gone from being “nice to have” to an absolute requirement. Knowing exactly which components, open-source packages, and dependencies make up your application is the foundation of modern application security.

<!--more-->

If you work in the .NET ecosystem, there are primarily two powerful paths for generating SBOMs: Microsoft’s official **`Microsoft.Sbom.Tool`** (which focuses on the SPDX format) and **CycloneDX-dotnet** (which provides the industry-standard CycloneDX format).

Here we look at how the tools work, how to run them locally, how to automate them in your CI/CD pipeline, and how to choose the right path for your organization.

---

## Part 1: Microsoft.Sbom.Tool – The official path

Microsoft’s official SBOM tool is a cross-platform CLI written in .NET and designed to be extremely scalable. It is the same tool Microsoft uses internally to sign and validate its products. The tool currently produces files in **SPDX (Software Package Data Exchange)** format.

### Running locally

You can easily install the tool globally via the dotnet CLI or download the binary directly from GitHub.

```bash
# Install as a global dotnet tool
dotnet tool install --global Microsoft.Sbom.Tool

```

To generate an SBOM for your project, run the `sbom-tool generate` command. Here is a typical example:

```bash
sbom-tool generate \
  -BuildDropPath "./bin/Release/net10.0/publish" \
  -BuildComponentPath "./" \
  -PackageName "MinApplikation" \
  -PackageVersion "1.0.0" \
  -Owner "MyCompany" \
  -NamespaceUri "https://mittforetag.se/sbom/minapplikation/1.0.0" \
  -ManifestDirPath "./sbom-output"

```

* **`-BuildDropPath`**: The folder containing your finished binaries (what will be distributed). The tool hashes these files.
* **`-BuildComponentPath`**: The folder containing the source code and project files (`.csproj`, `packages.config`). The tool scans these for dependencies.
* **`-ManifestDirPath`**: The directory where the finished `manifest.json` (the SPDX file) is placed.

### Automate in CI/CD (GitHub Actions)

Running this manually obviously is not sustainable in the long run. Here is how to integrate `Microsoft.Sbom.Tool` into a GitHub Actions workflow after building or publishing your application:

```yaml
- name: Publish Application
  run: dotnet publish -c Release -o ./publish

- name: Install SBOM Tool
  run: dotnet tool install --global Microsoft.Sbom.Tool

- name: Generate SBOM
  run: |
	sbom-tool generate \
	  -BuildDropPath "./publish" \
	  -BuildComponentPath "./" \
	  -PackageName "${{ github.event.repository.name }}" \
	  -PackageVersion "1.0.${{ github.run_number }}" \
	  -Owner "SoftArch Corp" \
	  -NamespaceUri "https://github.com/${{ github.repository }}/sbom/${{ github.run_number }}" \
	  -ManifestDirPath "./publish/_manifest"

- name: Upload Build Artifacts
  uses: actions/upload-artifact@v4
  with:
	name: published-app-with-sbom
	path: ./publish

```

---

## Part 2: OWASP CycloneDX – Industry-standard flexibility

While Microsoft’s tool focuses on SPDX, many security teams prefer the **CycloneDX** format, OWASP’s flagship format specifically for Supply Chain security. It is often easier to handle in JSON format and has a huge ecosystem of tools around it (such as Dependency-Track).

In the .NET world, we handle this in two ways: through the CLI tool for automation, or programmatically via NuGet packages.

### Option A: Global CLI tool (`cyclonedx-dotnet`)

This is the fastest way to generate a CycloneDX file for an entire solution or a specific project.

```bash
# Install the tool
dotnet tool install --global CycloneDX

# Generate a JSON file based on your solution
dotnet cyclonedx MinLosning.sln -o ./sbom-output -f json

```

This creates a `bom.json` in the output folder containing all your transitive and direct NuGet dependencies, complete with PURL (Package URL) and license information.

### Option B: Programmatically with `CycloneDX.Models`

If you are building your own internal tools or platforms, or want total control over how your SBOM is generated (perhaps you want to merge data from several sources or add your own metadata), you can use the NuGet packages `CycloneDX.Core` and `CycloneDX.Models`.

Here is an example of creating a CycloneDX SBOM directly in C# code:

```csharp
using System;
using System.IO;
using System.Collections.Generic;
using CycloneDX.Models;
using CycloneDX.Json;

// 1. Create the base model for your BOM
var bom = new Bom
{
	SpecVersion = SpecificationVersion.v1_5,
	SerialNumber = $"urn:uuid:{Guid.NewGuid()}",
	Version = 1,
	Metadata = new Metadata
	{
		Timestamp = DateTime.UtcNow,
		Component = new Component
		{
			Type = Component.ComponentType.Application,
			Name = "MinArkitektur.CoreAPI",
			Version = "2.1.0",
			Description = "Main API for business logic"
		}
	},
	Components = new List<Component>()
};

// 2. Add components/dependencies (hard-coded here, but you can loop through them from a file scan, for example)
bom.Components.Add(new Component
{
	Type = Component.ComponentType.Library,
	Name = "Newtonsoft.Json",
	Version = "13.0.3",
	Purl = "pkg:nuget/Newtonsoft.Json@13.0.3",
	Licenses = new List<LicenseChoice>
	{
		new LicenseChoice { License = new License { Id = "MIT" } }
	}
});

// 3. Serialize to JSON format according to the standard
string jsonOutput = BomSerializer.Serialize(bom);

// 4. Save the file
File.WriteAllText("BomCustom.json", jsonOutput);
Console.WriteLine("CycloneDX SBOM has been generated programmatically!");

```

---

## Best practices: How to produce SBOMs effectively

Simply dumping a JSON file into a folder does not make anything more secure. For Supply Chain Security to work in practice, you should apply the following strategies:

### 1. Automate early and consistently

Always generate your SBOM in your **Release pipeline**. It should be created as your artifact is built, so you can be certain that what ends up in production matches your SBOM exactly.

### 2. Sign your SBOM

An SBOM can be tampered with. By signing your SBOM (for example with tools such as *Cosign* or using internal certificates in your pipeline), the consumer (or your production cluster) can verify that the file has not changed since it was created in the secure CI environment.

### 3. Integrate with continuous vulnerability scanning

Looking at a raw JSON file is impractical. Load your generated SBOM files into a central tool such as **OWASP Dependency-Track** or **Trivy**. These tools continuously match your SBOM against known vulnerability databases (CVEs). This means that if a new vulnerability is discovered in a package you used six months ago, you get an alert immediately – without having to rebuild the application.

### 4. Choose the format strategically

* Choose **SPDX (`Microsoft.Sbom.Tool`)** if you deliver software to government agencies or enterprise customers with strict Microsoft-compatibility requirements or specific procurement requirements that mandate SPDX.
* Choose **CycloneDX (`cyclonedx-dotnet`)** if you want maximum flexibility, more modern JSON support, and smooth integration with modern open-source security tools.

---

## Summary

Introducing SBOMs is not difficult in the .NET ecosystem thanks to the tools available to us today. By adding a few lines to your GitHub Actions or Azure DevOps pipelines, you can automatically generate complete software inventories. This not only protects your customers, but also gives your own team full visibility into your technical debt and license management.

Start by installing `CycloneDX` or `Microsoft.Sbom.Tool` locally today and see what your applications *really* contain!
