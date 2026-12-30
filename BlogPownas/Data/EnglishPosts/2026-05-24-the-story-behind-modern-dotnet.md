---
title: 'The story behind modern .NET: From legacy to revolution'
date: '2026-05-24T22:45:00+02:00'
translationId: 2026-05-24-historien-bakom-dotnet
tags: ["csharp", "dotnet", "programmering"]
---

I thought I’d start a little blog series about the history behind modern dotNET (.NET). What happened when we moved from the old “legacy” .NET Framework v1–v4, took a detour through .NET Core v1–v3, and then moved on to modern .NET 5, which has incremented its version number every November, up to today’s .NET 10? This is where we have landed today (since 2025-11).

<!--more-->

Welcome to a journey through time. If you write C# code today, in 2026, you are probably used to everything just working. You can run your code on a Windows PC, Mac, Android or iOS mobile device. Deploy the code to a Windows Server or Linux container in the cloud, and build high-performance Web APIs with a few lines of code.

But it has not always been this way. To understand why today’s .NET 10 is a technical open-source masterpiece, we have to rewind to a time when Microsoft’s ecosystem was locked into a completely different world.

---

## The era of a Windows monopoly: .NET Framework

During the 2000s and 2010s, **.NET Framework** was the platform of choice. It was powerful, stable, and drove thousands of businesses around the world. But it had two enormous limitations: it was proprietary (not open source) and **completely locked to Windows**.

A little fun fact worth mentioning is that **Microsoft actually skipped versions 4.1 through 4.4**. After the major .NET 4.0 update, they went directly to .NET 4.5 in 2012, after a couple of smaller patch updates (such as 4.0.3).

---

## The evolution: .NET Framework (2002–2019)

To understand how we got to today’s modern, cross-platform .NET v5–v10, we need to look at the milestones that shaped the framework during its first two decades.

### From its birth to the last Windows-locked version

<div class="table-container" markdown="1" Whiteout-fix>

| Version | Released (year) | The key new features |
| --- | --- | --- |
| **.NET Framework 1.0** | 2002 | The starting point for the entire platform, introducing the C# 1.0 language and the Common Language Runtime (CLR). |
| **.NET Framework 1.1** | 2003 | The first update, adding built-in support for early mobile phones and better database handling through ODBC. |
| **.NET Framework 2.0** | 2005 | A huge milestone that introduced Generics, revolutionizing how efficiently we can handle data collections. |
| **.NET Framework 3.0** | 2006 | Gave us the foundations for modern Windows apps by introducing major subsystems such as WPF for design and WCF for communication. |
| **.NET Framework 3.5** | 2007 | Introduced the revolutionary LINQ query feature and lambda expressions, changing how we filter and handle data in code. |
| **.NET Framework 3.5 SP1** | 2008 | Gave the world the very first version of Entity Framework, laying the foundation for how we still map databases to C# objects today. |
| **.NET Framework 4.0** | 2010 | Focused heavily on parallel programming and multithreading through the introduction of the Task Parallel Library (TPL). |
| **.NET Framework 4.5** | 2012 | Changed asynchronous programming forever by introducing the iconic `async` and `await` keywords. |
| **.NET Framework 4.6** | 2015 | Gave us the new, much faster 64-bit compiler (RyuJIT) and better support for modern cryptographic standards, as well as newer Windows features. |
| **.NET Framework 4.7** | 2017 | Focused heavily on touch support, cryptography, and better handling of high-resolution screens (High DPI) in old desktop apps, and updated security in web communications. |
| **.NET Framework 4.8** | 2019 | The final destination for the classic framework (.NET Framework). The focus was on maximum stability, bug fixes, and improved security, cementing it as the last major update to the old framework. |

</div>

---

## The revolution: The .NET Core era (2016–2019)

The parallel track and the chaos... This was the exciting but sometimes chaotic period when Microsoft rebuilt its engine from the ground up to make it open, modular, and completely independent of Windows.

Microsoft was working at a breakneck pace, however. The world was changing quickly. Developers wanted to run their apps in lightweight Linux environments in the cloud, and Mac was becoming increasingly popular among programmers. Microsoft realized it had to rethink everything from the ground up.

The answer was **.NET Core 1.0**, released in **June 2016**.

This was a completely new, modular, cross-platform version of .NET written entirely as open source. Suddenly C# code could run on Linux! But the early journey was painful. Many old libraries were missing, and the developer world split into two camps: those running the old, safe “.NET Framework” and those willing to try the new, fast “.NET Core.”

> **The architecture chaos:** During this period, things were confusing for developers. We had *.NET Framework* (for Windows), *.NET Core* (cross-platform), and *Mono/Xamarin* (for mobile apps). To try to hold everything together, *.NET Standard* was created – a kind of contract that specified which features had to be available across all the systems. It worked, but it was messy.

<div class="table-container" markdown="1" Whiteout-fix>

| Version | Released (year) | The key new features |
| --- | --- | --- |
| **.NET Core 1.0** | 2016 | The first fully open-source and cross-platform version, making it possible to run .NET on Linux and macOS. |
| [**.NET Core 2.0**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-core-2-0) | 2017 | Opened up thousands of missing APIs through [.NET Standard 2.0](https://learn.microsoft.com/en-us/dotnet/standard/whats-new/whats-new-in-dotnet-standard?tabs=csharp), making it possible to actually move existing business systems to the new platform and making it genuinely useful for everyday developers. |
| [**.NET Core 3.0**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-core-3-0) | 2019 | Took the historic step of bringing support for traditional Windows desktop apps (WPF and WinForms) to the Core platform and introduced gRPC for super-fast API communication. |
| [**.NET Core 3.1**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-core-3-1) | 2019 | A stable Long-Term Support (LTS) version that polished performance and cemented .NET Core as ready to fully retire the old .NET Framework. |

</div>

Suddenly there were very few reasons left to stay on the old legacy .NET Framework...

---

## Unification: The modern .NET era (2020–today)

Here Microsoft removed the names “Core” and “Framework” to create a single, unified platform for everything from cloud services and mobile apps to AI and game development.

<div class="table-container" markdown="1" Whiteout-fix>

| Version | Released (year) | The key new features |
| --- | --- | --- |
| [**.NET 5**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-5) | 2020 | The big name change, dropping “Core” to unify the platform, and the introduction of C# 9 with Records and Top-Level Statements. |
| [**.NET 6**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-6) | 2021 | A huge performance boost in an LTS release that revolutionized web development through the introduction of Minimal APIs and C# 10. |
| [**.NET 7**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-7) | 2022 | Focused on cloud-native applications and paved the way for C# 11 with fantastic tools such as Generic Math and Raw String Literals. |
| [**.NET 8**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8/overview) | 2023 | Took application speed to extreme levels with Dynamic PGO, introduced `TimeProvider` for unit testing, and made C# 12’s Primary Constructors standard. |
| [**.NET 9**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9/overview) | 2024 | Integrated deep optimizations for AI development and offered smart language additions in C# 13, such as the `.Index()` method in loops and the new, faster `Lock` object. |
| [**.NET 10**](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview) | 2025 | The latest LTS version, with built-in full-scale support for heavy tensor calculations (AI) and the long-awaited `field` keyword in C# 14 for an even cleaner code structure. |
| [**.NET 11** *PREVIEW*](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/overview) | 2026 | (the next STS release for November 2026) focuses on a deep modernization of the platform’s foundations by enabling *Runtime Async* by default, moving mobile (MAUI) and WebAssembly apps entirely to *CoreCLR* for a unified execution environment, and delivering powerful JIT and AI optimizations under the hood. |

</div>

---

## The big name change: Why did “Core” and “Framework” disappear?

At the end of 2019, Microsoft faced a crossroads. .NET Core 3.1 was a huge success, and .NET Framework 4.8 had reached the end of the road. It was time to combine the visions and create **one platform to rule them all**.

Three strategic decisions were made:

1. **Drop the name “Framework”:** It was associated with the old Windows-locked technology.
2. **Drop the name “Core”:** Since this would now be the single, primary platform, there was no longer any need to distinguish it. The new name became simply **.NET**.
3. **Skip version 4:** Since the old framework ended at version 4.8, they realized that if the new platform were called *.NET 4.0*, people would think it was an update to the old system. To avoid total confusion, they jumped straight to **number 5**.

The result... In 2020, we landed on [**.NET 5**, the new and modern platform](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-5), plain and simple.

The goal of this new era was crystal clear: *One platform, one runtime, one toolset – for web, cloud, desktop, mobile, and games.*

---

*In the next part of the blog series, we dive straight into November 2020. The starting point of the modern era, the day .NET 5 and C# 9 were released and changed how we write C# code forever...*

Sources:
* [Microsoft .NET Framework - https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-framework](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-framework)
* [Microsoft .NET and .NET Core - https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core)
* [.NET and .NET Core Support Policy - https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core#lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core#lifecycle)
* [.NET10 - https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)
* [Download .NET - https://dotnet.microsoft.com/en-us/download/dotnet](https://dotnet.microsoft.com/en-us/download/dotnet)
* And several web searches...

```