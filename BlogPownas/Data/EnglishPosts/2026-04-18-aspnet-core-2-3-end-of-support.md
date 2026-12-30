---
title: ASP.NET Core 2.3 is being deprecated – plan your migration before 2027-04-13
date: '2026-04-18T09:00:00+02:00'
translationId: 2026-04-18-aspnet-core-2-3-depriceras
tags: ["csharp", "dotnet", "programmering"]
---

ASP.NET Core was developed as the modern, open, cross-platform successor to classic ASP.NET. Now it's time for teams still using ASP.NET Core 2.3 to take action.
<!--more-->

## 1. ASP.NET Core 2.3 is being deprecated

Microsoft has announced that ASP.NET Core 2.3 reaches **end of support on 2027-04-13**. After that date, you should expect the version to no longer receive support or security updates.

## 2. Important dates and what they mean

- **2026-04-07:** Announcement of the upcoming end of support for ASP.NET Core 2.3.
- **2027-04-13:** End of support.

In practice, this means a higher risk of vulnerabilities, more difficult regulatory compliance, and increased operational and maintenance costs if you stay on 2.3.

## 3. Recommendation: Migrate to .NET 10

Microsoft recommends migrating to a supported modern .NET version, such as **.NET 10 (LTS)**, rather than making a temporary stopover.

Why .NET 10 is a better target:

- Long-term support and a clear lifecycle.
- Better performance and a modern runtime.
- Stronger support for containers, cloud-native development, and modern CI/CD.
- Active development across the ecosystem, tools, and libraries.

## 4. Avoid moving to .NET Framework 4.8

Moving to .NET Framework 4.8 may feel safe in the short term, but it often becomes more expensive in the long term.

- ASP.NET Core 2.3 had only time-limited support on .NET Framework. That support also ends on 2027-04-13.
- After 2027-04-13, ASP.NET Core 2.3 will receive no new security patches, bug fixes, or technical support on .NET Framework 4.8.
- For supported **ASP.NET Core on .NET 10**, you need modern .NET, not .NET Framework 4.8.
- .NET Framework 4.8 is effectively a dead end, not a platform for the future.
- The platform is tied to Windows, which reduces flexibility in the operating environment.
- You risk a double migration: first to 4.8, then to modern .NET anyway.
- Newer investments in the .NET ecosystem are primarily made in modern .NET versions.

If the goal is stability, security, and future-proofing, it's wiser to move directly to modern .NET.

## 5. Further information / sources

- ASP.NET Core on Wikipedia: https://en.wikipedia.org/wiki/ASP.NET_Core
- ASP.NET Core 2.3 End of Support (Microsoft DevBlogs): https://devblogs.microsoft.com/dotnet/aspnet-core-2-3-end-of-support/
- Official ASP.NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/aspnet
