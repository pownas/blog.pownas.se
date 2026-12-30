---
title: .NET 10 – is now live!
date: '2025-11-11T22:10:10+02:00'
translationId: 2025-11-11-dotnet-10
tags: ["csharp", "dotnet", "programmering"]
---

.NET 10 is finally here – released and live! 🎉 
On November 11, 2025, Microsoft released the latest LTS version: .NET 10. This is a major milestone for the platform – a stable, long-term supported foundation for companies and projects that want to stay at the forefront of performance, security, and a productive developer experience.

<!--more-->

## Where you can read more
Official announcement: https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/

## Why .NET 10 matters
* LTS (Long-Term Support): As an LTS release, it gives you longer support and security updates, making .NET 10 a natural choice for production systems that want to minimize frequent upgrades.
* A stable platform for cloud, web, desktop, and mobile: .NET continues to be a unified platform for everything from cloud services and containerized applications to desktop and mobile apps.
* A better developer experience: More tools, faster feedback during development, and fewer obstacles in the daily development cycle make it easier to build and deploy.

## What to consider before upgrading
* Read the release notes and breaking changes: Check the official documentation for known changes that may affect your projects.
* Test in staging first: Run your unit, integration, and load tests against .NET 10 before releasing to production.
* Update CI/CD pipelines: Change the SDK version in your builds, update Docker base images, and verify that builds work on the new runtime.
* global.json: Use global.json to control which SDK version is used in your repos, making the transition predictable for the team.
* Check third-party packages: Make sure important NuGet packages, tools, and dependency libraries are compatible with .NET 10.

## Quick upgrade checklist
1. Create a separate branch for the migration.
1. Update project files (TargetFramework) to net10.0 where appropriate.
1. Run the full test suite locally and in CI.
1. Verify behavior in staging/an environment that mirrors production.
1. Deploy and monitor carefully, and have the option to roll back if problems arise.

## Tips for getting started quickly
* Install the latest SDK from Microsoft's download page or through your package manager.
* Use dotnet --info to verify the installation.
* Create a new test project: dotnet new webapi -f net10.0 and compare behavior.
* Update Docker base images in your Dockerfile to official .NET 10 images when you're ready.

## Conclusion 
.NET 10 LTS is a safe and strategic choice for organizations that want to combine modern functionality with long-term stability. Take the opportunity to try .NET 10 in a controlled project, evaluate the improvements, and plan a gradual upgrade for your production systems.

Read more and follow the details in the official blog post:  
https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/

Celebrate the release — and good luck with the migration! 🥳
