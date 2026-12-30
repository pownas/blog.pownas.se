---
title: Install IIS Manager on Windows 11
date: '2025-12-13T14:07:10+02:00'
translationId: 2025-12-13-installera-iis-hanteraren-i-windows11
tags: ["csharp", "dotnet", "programmering"]
---

Here's a short guide to enabling and installing the IIS Remote Manager in Windows 11.
<!--more-->

What you need to do is go to: Start -> Search: Control Panel -> Programs -> "Turn Windows features on or off" -> First check "Internet Information Services" (IIS).

![Control Panel/Programs](/img/blogposts/2025-12-13-IIS-hanteraren-Win11-bild-0.png)  
![IIS](/img/blogposts/2025-12-13-IIS-hanteraren-Win11-bild-1.png)

This will only enable IIS, not remote management of other servers (e.g. a web host).

As a result, we won't see other servers to connect to under "File":  
![alt text](/img/blogposts/2025-12-13-IIS-hanteraren-Win11-bild-3.png)

To enable remote management, we also need to turn on an extra setting to access IIS remotely on another server, i.e.:  
Under "Internet Information Services" select: "Web Management Tools/IIS Management Service", which is the extra feature we need to enable to access an IIS service on another server (e.g. through a web host).

![IIS Management Service](/img/blogposts/2025-12-13-IIS-hanteraren-Win11-bild-2.png)
![IIS Management Service + script](/img/blogposts/2025-12-13-IIS-hanteraren-Win11-bild-5.png)

It also seems to be necessary to install "IIS Manager for Remote Administration 1.2", which can be downloaded here:  
https://www.microsoft.com/en-us/download/details.aspx?id=41177

After that installation (IIS 7+), we should be able to access IIS -> File -> Connect to a Server...

![IIS Connect to a Server](/img/blogposts/2025-12-13-IIS-hanteraren-Win11-bild-4.png)


I hope this solves your problem connecting to your remotely managed IIS server.
