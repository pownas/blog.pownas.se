---
title: 'From Classic to Code: Build a modern multi-stage pipeline in Azure DevOps'
date: '2026-07-18T22:31:00+02:00'
translationId: 2026-07-18-modern-multi-stage-pipeline-i-azure-devops
tags: ["programmering", "csharp", "dotnet", "azure", "devops", "ci/cd", "release-pipelines"]
---

In the modern DevOps world, it's no longer enough to just have your application code under version control. Clicking through graphical interfaces to build build and deployment workflows—so-called *Classic Release Pipelines*—is an outdated way of working that creates maintenance debt, poor traceability, and configuration drift.

To build a truly sharp, robust, and automated release and deployment pipeline in Azure DevOps, you should completely abandon the old graphical interface and fully commit to **YAML Multi-stage Pipelines**.

With this approach, you apply the principles of **Pipeline as Code (PaC)**. Your entire CI/CD architecture is declared in a text file version-controlled in your Git repository, just like your regular C# or .NET code. This means code reviews (Pull Requests) for infrastructure changes, full history, and easy rollback.

<!--more-->

Here's the complete architectural blueprint and guide to setting up a smart, secure, enterprise-ready multi-stage pipeline.

---

## The architecture: Multi-stage YAML structure

A modern pipeline in Azure DevOps is built hierarchically to provide maximum structure and flexibility:

1. **Stages:** The high-level phases in your lifecycle (e.g. *Build*, *Deploy to Dev*, *Deploy to Production*). A stage is an isolated execution unit that often represents an environment or a logical phase.
2. **Jobs:** Each Stage contains one or more jobs. Jobs run on a specific agent (e.g. a Linux or Windows machine) and can run in parallel unless otherwise specified.
3. **Steps (Tasks):** The lowest level in the hierarchy. These are the actual commands or ready-made tasks that execute sequentially within a job—for example, restoring NuGet packages, compiling code, or running a script.

### Our automated lifecycle workflow

The smart workflow we're going to build is divided into three clear stages and controlled by automated conditions and manual approvals:

```mermaid
graph TD
	A[Kodförändring / PR] --> B(Stage 1: Build & Test CI)
	B --> C{Är branchen 'main'?}
	C -- Nej --> D[Klar - Ingen deploy sker]
	C -- Ja --> E(Stage 2: Deploy to Dev/Test CD)
	E --> F{Manuell granskning / Approvals}
	F -- Avvisad --> G[Release avbryts]
	F -- Godkänd --> H(Stage 3: Deploy to Production CD)
	H --> I[Automatiskt Smoke Test / Health Check]
	I --> J[🚀 Klart - Live i Produktion]

	style B fill:#1f77b4,stroke:#333,stroke-width:2px,color:#fff
	style E fill:#ff7f0e,stroke:#333,stroke-width:2px,color:#fff
	style H fill:#2ca02c,stroke:#333,stroke-width:2px,color:#fff
	style I fill:#d62728,stroke:#333,stroke-width:2px,color:#fff
```

*   **Stage 1: Build & Test (CI):** Compiles the code, runs unit tests (including architecture validation and any expired feature flags), and packages and saves the build artifact. This runs on *all* branches and Pull Requests to guarantee code quality.
*   **Stage 2: Deploy to Dev/Test (CD):** Automatically deploys the application to the development environment. This step is conditional and runs *only* when code has been merged into the main branch (`main`).
*   **Stage 3: Deploy to Production (CD):** Deploys the application to production. This stage has strict environment protections requiring manual approval (Approvals) from authorized people, and ends with an automated smoke test (*Smoke Test*) to verify the deployment.

---

## Complete YAML template: `azure-pipelines.yml`

Here's a production-ready, optimized example of how to structure a modern pipeline for a .NET application (e.g. ASP.NET Core) targeting Azure App Service.

```yaml
trigger:
  branches:
	include:
	  - main

pool:
  vmImage: 'ubuntu-latest'

stages:

# =========================================================================
# STAGE 1: BUILD AND TEST (Continuous Integration)
# =========================================================================
- stage: Build
  displayName: '🚀 Build and Test Application'
  jobs:
  - job: BuildJob
	displayName: 'Compile, Test & Package'
	steps:
	- task: DotNetCoreCLI@2
	  displayName: '📦 Restore NuGet Packages'
	  inputs:
		command: 'restore'
		feedsToUse: 'select'

	- task: DotNetCoreCLI@2
	  displayName: '🏗️ Build Solution (Release)'
	  inputs:
		command: 'build'
		arguments: '--configuration Release'

	# Kör alla enhetstester och samla in testresultat
	- task: DotNetCoreCLI@2
	  displayName: '🧪 Run Unit Tests'
	  inputs:
		command: 'test'
		arguments: '--configuration Release --no-build'

	- task: DotNetCoreCLI@2
	  displayName: '📂 Publish Web Application'
	  inputs:
		command: 'publish'
		publishWebProjects: true
		arguments: '--configuration Release --output $(Build.ArtifactStagingDirectory)'
		zipAfterPublish: true

	- publish: $(Build.ArtifactStagingDirectory)
	  artifact: drop
	  displayName: '📤 Upload Artifact to Pipeline Storage'

# =========================================================================
# STAGE 2: DEPLOY TO DEV/TEST (Continuous Deployment)
# =========================================================================
- stage: DeployDev
  displayName: '🛠️ Deploy to Dev Environment'
  dependsOn: Build
  # Säkerställ att vi bara deployar till Dev om bygget lyckades och vi befinner oss på main-branchen
  condition: and(succeeded(), eq(variables['Build.SourceBranch'], 'refs/heads/main'))
  jobs:
  - deployment: DeployDevJob
	displayName: 'Deploy to Azure Dev App Service'
	environment: 'Development' # Kopplar till Azure DevOps Environment med dess regler
	strategy:
	  runOnce:
		deploy:
		  steps:
		  - download: current
			artifact: drop
			displayName: '📥 Download Pipeline Artifacts'

		  - task: AzureRmWebAppDeployment@4
			displayName: '🌐 Deploy Web App to Dev Slot'
			inputs:
			  ConnectionType: 'AzureRM'
			  azureSubscription: 'Azure-Dev-ServiceConnection'
			  appType: 'webAppLinux'
			  WebAppName: 'my-app-dev-sweden'
			  packageForLinux: '$(Pipeline.Workspace)/drop/**/*.zip'

# =========================================================================
# STAGE 3: DEPLOY TO PRODUCTION (Continuous Deployment con Control)
# =========================================================================
- stage: DeployProd
  displayName: '💎 Deploy to Production'
  dependsOn: DeployDev
  condition: succeeded()
  jobs:
  - deployment: DeployProdJob
	displayName: 'Deploy to Azure Prod App Service'
	environment: 'Production' # Denna miljö har manuella "Approvals och Checks" aktiverade i UI
	strategy:
	  runOnce:
		deploy:
		  steps:
		  - download: current
			artifact: drop
			displayName: '📥 Download Pipeline Artifacts'

		  - task: AzureRmWebAppDeployment@4
			displayName: '🌐 Deploy Web App to Production'
			inputs:
			  ConnectionType: 'AzureRM'
			  azureSubscription: 'Azure-Prod-ServiceConnection'
			  appType: 'webAppLinux'
			  WebAppName: 'my-app-prod-sweden'
			  packageForLinux: '$(Pipeline.Workspace)/drop/**/*.zip'

		# Smart Lifecycle Hook: Verifiera applikationens status direkt efter driftsättning
		routeTraffic:
		  steps:
		  - script: |
			  echo "Inleder automatiserat röktest (Smoke Test) mot produktion..."
			  STATUS=$(curl -s -o /dev/null -w "%{http_code}" https://my-app-prod-sweden.azurewebsites.net/health)

			  if [ $STATUS -eq 200 ]; then
				echo "🚀 Produktion mår utmärkt! Health check svarade med HTTP 200."
			  else
				echo "❌ Kritisk brist upptäckt! Applikationen svarar inte med HTTP 200. Statuskod: $STATUS"
				exit 1
			  fi
			displayName: '🔍 Automated Smoke Test / Health Check'
```

---

## Three smart security features you MUST enable in the Azure DevOps UI

A YAML file does a lot, but for a complete, enterprise-secure CI/CD environment, you need to combine your code with the platform's built-in safeguards. Here are three settings you should configure directly in the Azure DevOps interface:

### 1. Set up "Environments" with Approvals
In the YAML code above, we refer to `environment: 'Production'`. Explicitly naming an environment creates a logical connection to Azure DevOps resource management, where we can apply gates.

*   **How to do it:**
	1. Navigate to **Pipelines** ➔ **Environments** in the Azure DevOps menu.
	2. Create a new environment and name it exactly `Production`.
	3. Open the environment, select the three dots in the upper-right corner, and click **Approvals and checks**.
	4. Add **Approvals** and specify the team members or architects authorized to approve releases.
*   **Result:** When your pipeline has finished running in the development environment and reaches the `DeployProd` block, execution pauses. The system sends notifications to the approvers and freezes the workflow while it waits for a manual decision. Nothing goes live by accident.

### 2. Use "Branch Policies" to protect your main branch
To prevent developers from accidentally committing code directly to `main` or pushing untested changes, the branch must be protected by policies.

*   **How to do it:**
	1. Go to **Repos** ➔ **Branches**.
	2. Click the three dots next to your `main` branch and select **Branch policies**.
	3. Enable **Require a minimum number of reviewers** (we recommend at least 1 or 2 for an approved Pull Request).
	4. Click **Build validation** and add a rule that points to your new YAML pipeline.
*   **Result:** When a developer creates a Pull Request to `main`, Azure DevOps automatically triggers your YAML pipeline. Thanks to our `condition` statements in the code, *only* `Stage 1: Build` (CI) will run to validate that the code compiles and the tests pass. The subsequent steps (`DeployDev` and `DeployProd`) remain completely locked and run only after the Pull Request has been approved, completed, and merged into `main`.

### 3. Proactive error handling with automated "Smoke Tests"
Note the final step in our production stage under the `routeTraffic` hook. This is an elegant and powerful lifecycle mechanism.

Many errors don't occur during the build itself, but during startup in the target environment—for example, due to incorrect environment variables, misconfigured Key Vault connections, or network issues with a database. By implementing a `/health` endpoint in your .NET application (preferably through the `Microsoft.Extensions.Diagnostics.HealthChecks` package), the app can verify its internal dependencies itself.

If the application starts but crashes internally, it won't return the status code `HTTP 200`. The pipeline catches this through our `curl` sequence, aborts the step with an error code (`exit 1`), and marks the job as failed. This gives the team immediate feedback before any end users are affected by an outage.

---

## Summary
Migrating from Classic Pipelines to YAML Multi-stage Pipelines gives you full control over your delivery chain. You get traceability, increased security through Branch Policies, and robust deployments with the help of Environments and built-in Smoke Tests.

By investing time in building your pipeline as code, you lay the foundation for a scalable and modern DevOps culture.

---

## References and further reading
To learn more about Azure DevOps Pipelines and YAML configurations, the following official resources are recommended:

*   [Official documentation for Azure Pipelines](https://learn.microsoft.com/azure/devops/pipelines/) – The central hub for everything related to build and release processes in Azure DevOps.
*   [Create your first Multi-stage Pipeline](https://learn.microsoft.com/azure/devops/pipelines/get-started/multi-stage-pipeline-tutorial) – A step-by-step guide to getting started with YAML-based multi-stage workflows.
*   [Manage Environments in Azure DevOps](https://learn.microsoft.com/azure/devops/pipelines/process/environments) – Detailed information on configuring environments, approvals, and checks.
*   [Expressions and Conditions in YAML](https://learn.microsoft.com/azure/devops/pipelines/process/expressions) – Learn how to build advanced logical conditions for when specific jobs and stages should run.
*   [Deployment Strategies (RunOnce, Canary, Rolling)](https://learn.microsoft.com/azure/devops/pipelines/process/deployment-jobs) – Learn more about using advanced deployment strategies and lifecycle hooks such as `routeTraffic` and `postRouteTraffic`.

