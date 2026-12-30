---
title: Is it time to leave .NET Framework for .NET 10?
date: '2026-06-01T07:15:00+02:00'
translationId: 2026-06-01-net-framework-upgrade-till-dotnet-10
tags: ["csharp", "dotnet", "programmering"]
---

Is your organization still running systems built on the classic .NET Framework (e.g., version 4.8)? You are not alone. It has been an incredibly stable platform that has served businesses well for more than a decade. But the technology landscape has changed...

<!--more-->

Staying on the old .NET Framework is now an increasing business risk. The modern platform – where **.NET 10** is currently the gold standard – offers not only faster applications, but also lower operating costs and significantly more secure systems.

In this article, I want to go through why I believe you need to plan your upgrade, and how best to navigate Microsoft’s release strategy to minimize risk and maximize innovation in an enterprise company.

---

## 1. Why leave the dependable .NET Framework?

In my view, upgrading is not about chasing the latest technology trends – it is about clear business value and risk mitigation. Microsoft put .NET Framework into “maintenance mode” back in 2019. No new features are being built, and the platform completely lacks support for modern, cost-effective cloud architectures.

Here are the three strongest reasons I see for moving to .NET 10:

* **Drastically lower cloud costs (ROI):** Modern .NET has been rebuilt from the ground up for extreme performance. Applications use much less memory and processing power. For companies running systems in the cloud (such as Azure or AWS), this means they can scale down their servers and save a lot of money every month.
* **Cutting-edge security:** The threat landscape online changes every day. .NET 10 has built-in support for the latest security protocols and encryption, which the older framework simply no longer receives.
* **Talent acquisition and retention:** Developers want to work with modern tools. Being stuck in old “legacy code” makes it difficult to attract and retain top talent. With .NET 10, teams get access to AI tools and modern features that make them significantly more productive.

---

## 2. Understand Microsoft’s release cycle: LTS vs. STS

When moving to the modern .NET platform, it is critical to understand how Microsoft releases its updates. Every November, Microsoft launches a new major version, and these are divided into two categories: **LTS** and **STS**.

| Property | LTS (Long Term Support) | STS (Standard Term Support) |
| :--- | :--- | :--- |
| **Version numbers** | Even numbers (.NET 8, **10**, 12) | Odd numbers (.NET 9, 11) |
| **Support duration** | **3 years** (36 months) | **2 years** (24 months) <br /> *Applies starting with .NET 9* |
| **Main focus** | Maximum stability and confidence for production. | New features and early access to innovation. |
| **Microsoft’s view** | Both are equally high quality, but LTS provides peace of mind and predictability over time. | A bridge to the next version. Perfect for those who want to quickly benefit from the latest technology. |

```mermaid
gantt
	title .NET Release & Support Lifecycle (24-month STS, 36-month LTS)
	dateFormat  YYYY-MM
	axisFormat  %Y-%m

	.NET 8 (LTS - Nov 2023)           :active, net8, 2023-11, 2026-11
	.NET 9 (STS - Nov 2024)           :active, net9, 2024-11, 2026-11
	.NET 10 (LTS - Nov 2025) - Senaste :crit, net10, 2025-11, 2028-11
	.NET 11 (STS - Nov 2026)          :net11, 2026-11, 2028-11
	.NET 12 (LTS - Nov 2027)          :net12, 2027-11, 2030-11
	.NET 13 (STS - Nov 2028)          :net13, 2028-11, 2030-11
```

<!-- ![.NET support lifecycle](/img/blogposts/2026-06-01-dotnet-support-lifecycle.png) -->

---

## 3. Enterprise strategy: LTS in production, STS in testing

How should a larger enterprise handle this cycle? I advocate a hybrid strategy that effectively balances operational reliability with proactive planning.

### Always run LTS in production

In live environments – where the customers and the business are, and the money is flowing – my advice is to **always choose the LTS track (even-numbered versions, such as .NET 10 – later 12)**.

* **Why?** It gives you three years of guaranteed support and security updates. You avoid the stress of having to make major platform upgrades every year. It gives the IT department peace of mind, while the business gets systems that are rock solid.

### Actively use STS in development and test environments

Although I advise against running STS (odd-numbered versions, such as .NET 9 or future .NET 11) in production, completely ignoring them is a strategic mistake. **My strong recommendation is to let development teams install and evaluate STS versions locally and in isolated test environments.**

* **Why?** By testing your existing code against the next version early, the team can discover so-called *breaking changes* (framework changes that cause old code to stop working) long before they become critical. This lets you catch and fix potential bugs early in the process.
* **Business value:** When it is time for the company to do the big upgrade to the next LTS version (e.g., from .NET 10 to .NET 12), the project becomes a quick and completely uneventful non-event. That is because the team has continuously validated the code against the odd-numbered versions in the test environment. This means you avoid massive, time-consuming, risky “Big Bang” upgrades.

---

## Summary

Leaving the old .NET Framework is no longer a question of *if*, but *when*. By targeting **.NET 10 (LTS)**, you secure performance, lower your operating costs, and get a modern security architecture.

Then, by applying my strategy – where LTS runs reliably in production while developers are allowed to experiment and validate against STS versions locally – you create an IT organization that is extremely stable today and fully prepared for tomorrow.

---

### Sources and further reading

* [Microsoft .NET Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy)
* [Microsoft .NET Core & Modern .NET Release Cadence](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core#cadence)
* [Microsoft .NET Framework Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-framework)
* [The story behind .NET - pownas.se](https://blog.pownas.se/2026/05/24/historien-bakom-dotnet/)

```