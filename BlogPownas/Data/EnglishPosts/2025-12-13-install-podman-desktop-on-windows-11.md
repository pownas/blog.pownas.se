---
title: Install Podman Desktop on Windows 11
date: '2025-12-13T14:07:10+02:00'
translationId: 2025-12-13-installera-podman
tags: ["programmering", "GitHub"]
---

Podman Desktop is a container solution where you can run different containers (a bit like Docker, as I understand it...). 
It's used to set up, for example, a local development environment when you can't have all your servers, databases, and similar services published and accessible from your local machine. 
<!--more-->

To install "Podman Desktop", I did the following: 

## 1 - Download "Podman Desktop"
Go to https://podman.io/ and select "Download" and "Podman Desktop for Windows - Windows Installer v-1.24.2". See image: 
![Download Podman Desktop](/img/blogposts/2025-12-21-PodmanDesktop-bild.png)

## 2 - Install "Podman Desktop"
I ran the installer I downloaded and chose whether to install it for one or all users on the computer. 

## 3 - Start the application and check the requirements
When we start the application for the first time, it says that a requirement, "Virtual Machine Platform", needs to be enabled to run Podman. 
![Podman Desktop - First launch of the application](/img/blogposts/2025-12-21-PodmanDesktop-bild-1.png)

Clicking the "Enable Virtual Machine Platform" link takes us to:  
https://learn.microsoft.com/en-us/windows/wsl/install-manual#step-3---enable-virtual-machine-feature
![Enable Virtual Machine Platform](/img/blogposts/2025-12-21-PodmanDesktop-bild-2.png)

## 4 - Enable VirtualMachinePlatform (if it isn't already enabled) 
Open PowerShell as an administrator and run the command shown at the Microsoft link: 
```ps
dism.exe /online /enable-feature /featurename:VirtualMachinePlatform /all /norestart
```

## 5 - Install the Linux kernel
Then continue with the guide at the link above:  
https://learn.microsoft.com/en-us/windows/wsl/install-manual#step-4---download-the-linux-kernel-update-package

Step 4 there: "Download the Linux kernel update package"
Then run this in PowerShell as an administrator: 
```ps
wsl.exe --install
```
![Install WSL in PowerShell](/img/blogposts/2025-12-21-PodmanDesktop-bild-3.png)

## 6 - Restart the computer after installing the Linux kernel
The computer needs to be restarted for the changes to take effect. 

## 7 - Set WSL 2 as your default version
https://learn.microsoft.com/en-us/windows/wsl/install-manual#step-5---set-wsl-2-as-your-default-version 

```ps
wsl --set-default-version 2
```
![Set WSL2 as default](/img/blogposts/2025-12-21-PodmanDesktop-bild-4.png)

## 8 - (Not sure if this is needed...) Install a Linux distribution
https://learn.microsoft.com/en-us/windows/wsl/install-manual#step-6---install-your-linux-distribution-of-choice

## 8 - Start "Podman Desktop" - finish the installation
When we start "Podman Desktop" again, it asks us to continue the installation: 
![Podman Desktop - Continue installation after startup](/img/blogposts/2025-12-21-PodmanDesktop-bild-5.png)

## 9 - Continue with Next
![Podman Desktop - Continue with Next](/img/blogposts/2025-12-21-PodmanDesktop-bild-6.png)

## 10 - Podman isn't installed; install it
Podman Desktop says Podman itself isn't installed on the machine, so install v5.7.1 or later: 
![Podman Desktop - Podman isn't installed](/img/blogposts/2025-12-21-PodmanDesktop-bild-7.png)

## 11 - Install through WSL2
![Install Podman with WSL2](/img/blogposts/2025-12-21-PodmanDesktop-bild-8.png)

Done: 
![Installation complete](/img/blogposts/2025-12-21-PodmanDesktop-bild-9.png)

## 12 - Turn on autostart
![Turn on autostart](/img/blogposts/2025-12-21-PodmanDesktop-bild-10.png)

## 13 - Create a Podman machine: 
![Create a Podman machine](/img/blogposts/2025-12-21-PodmanDesktop-bild-11.png)

Follow the guide at: 
file:///C:/Program%20Files/RedHat/Podman/podman-for-windows.html

Default settings at startup: 
![Default settings for a Podman machine](/img/blogposts/2025-12-21-PodmanDesktop-bild-12.png)

After creation, you'll see a "How do I use this?" guide:
![How can I use this?](/img/blogposts/2025-12-21-PodmanDesktop-bild-13.png)

Networking info: 
https://docs.podman.io/en/latest/markdown/podman-machine-init.1.html#user-mode-networking


-------------------

I hope this guide may be useful to someone and helps you get started with your VM/Docker environment so you can manage containers from a development environment.
