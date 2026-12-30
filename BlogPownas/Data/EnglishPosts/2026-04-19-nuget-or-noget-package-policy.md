---
title: 'NuGet or NoGet: A policy for managing package dependencies in .NET projects'
date: '2026-04-19T10:37:14+02:00'
translationId: 2026-04-19-nuget-eller-noget-jamforelse
tags: ["csharp", "dotnet", "programmering"]
---

In modern .NET development, a solution is often just one `dotnet add package` away. That's great for productivity, but every new dependency is also a long-term commitment.

So the question isn't "NuGet or NoGet" as a black-and-white choice, but how we make informed decisions.
<!--more-->

Inspired by:

1. [NuGet or NoGet, that is the question](https://blogg.thomasbjork.net/nuget-eller-noget-det-ar-fragan/)
2. [Replace NuGet with NoGet: The price we pay for Install-Package](https://blogg.thomasbjork.net/ersatt-nuget-med-noget/)

Here's a practical policy/checklist to use with your team before adding a new package.

## 1. Maintenance and the Lindy effect

- **Last update:** Has the package been updated in the past year?
- **Community activity:** Do maintainers respond to issues and PRs?
- **Downloads:** A large user base is no guarantee, but it is a sign that the package has been tested broadly.

A package that has been inactive for several years in an active technology stack is a clear warning sign.

## 2. Map transitive dependencies

A small package rarely comes alone. In practice, you often bring in several layers of transitive dependencies.

- **Rule:** If a simple helper library pulls in a large dependency tree, look for alternatives.
- **Command:**  
  ```bash
  dotnet list package --include-transitive
  ```

Dependency hell often starts here: version conflicts, hard-to-debug runtime problems, and a larger attack surface.

## 3. License review (non-negotiable)

- **Green light:** MIT, Apache 2.0, BSD.
- **Red light (review extra carefully):** GPL/LGPL in commercial contexts.

Licensing isn't technical romanticism. It's law.

## 4. Compatibility and lock-in

- Does the package support your target frameworks (e.g. modern .NET versions)?
- Does it work on Linux and Windows if you use both?
- Does it have hidden dependencies on platform-specific APIs?

A single lagging package can block an entire platform upgrade.

## 5. Make vs. Buy: The 60-minute rule

Always ask:

> "Can we implement this ourselves in under an hour?"

If the answer is yes for a niche feature, NoGet is often the better choice in the long run.

## 6. Bus factor and security

- Does the project depend on a single maintainer?
- Are there known vulnerabilities (CVEs)?
- Do you have tools in your pipeline to detect risks early?

Every external package means trusting an unfamiliar supply chain.

## Practical tools for everyday use

- **NuGetTrends.com** – see whether a package is growing or fading away.
- **Fuget.org** – inspect the API and implementation before installing.
- **dotnet-outdated** – find packages that have fallen behind.
- **Dependabot/GitHub Security** – catch known vulnerabilities.

## A simple team policy (suggested)

No new packages are added unless the PR describes:

1. Why the package is needed.
2. Alternatives considered (including NoGet).
3. The license.
4. Transitive dependencies.
5. An exit strategy if the package is abandoned.

## Summary

NuGet is a powerful tool, but NoGet is a useful counterbalance. The goal isn't to avoid all dependencies, but to choose the right dependencies for the right reasons.

Treat dependencies as an architectural decision, not a reflex.
