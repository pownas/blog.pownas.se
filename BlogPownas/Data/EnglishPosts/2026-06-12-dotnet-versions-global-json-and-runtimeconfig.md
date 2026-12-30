---
title: '.NET version confusion? How `global.json` and `*.runtimeconfig.json` control things'
date: '2026-06-12T23:15:00+02:00'
translationId: 2026-06-12-global-json-och-runtimeconfig
tags: ["csharp", "dotnet", "programmering"]
---

Have you ever scratched your head when your pipeline fails because a .NET SDK is missing, or wondered whether your app will actually start on the production server after the latest security patch?

You're not alone. The .NET world is full of version numbers: `10.0.106`, `10.0.301`, `10.0.108`. But the truth is that .NET has a very smart (and sometimes misunderstood) system for keeping **build time** and **run time** separate.

It all comes down to two files: `global.json` and `*.runtimeconfig.json`. Let's figure out what each one does!

<!--more-->

---

## 🛠️ Build time: global.json is the boss at the factory

Think of your development computer or CI/CD pipeline as a factory. To build your application, the factory needs tools—in this case, the **.NET SDK** (the compiler, MSBuild, and everything that turns your C# code into executable binaries).

This is where `global.json` comes in.

* **Where does it live?** Usually in the root folder of your Git repo.
* **What does it do?** It tells the .NET CLI exactly *which toolset (SDK)* to use to build the code.
* **Why is it needed?** To ensure that everyone on the team and the build server uses exactly the same compiler. If your `global.json` says `10.0.100` but you have `10.0.301` installed on your computer, .NET will make the computer use the older compiler for this project.

> **Important to remember:** `global.json` only cares about the build itself. Once the app has been compiled, that file has done its job. It should **never** be copied or deployed to the production server.

---

## 🚀 Run time: YourApp.runtimeconfig.json controls the server

Once the factory has finished building your app and you run `dotnet publish`, your `.dll` files are created. But next to them, a little hidden file appears: `YourApp.runtimeconfig.json`.

This is the app's "passport" in production, and it controls the **.NET Runtime** (the engine that actually runs the app on the server).

If you open that file, you'll see something like this:

```json
"framework": {
  "name": "Microsoft.NETCore.App",
  "version": "10.0.0"
}

```

* **Where does it live?** It is created automatically in your `publish` folder and goes with the app to the server.
* **What does it do?** It tells the server: *"Hello, I'm a .NET 10 app. To start, you must have at least version 10.0.0 of the runtime installed."*

---

## 🤝 The magic interaction: Roll-Forward

Now for the most common question: **What happens if I build the app with a super-new SDK (e.g. 10.0.301), but the server only has a slightly older runtime patch installed (e.g. 10.0.108)?**

The answer is simple: **It works perfectly well!**

Because `runtimeconfig.json` only asks for the minimum version `10.0.0`, the server will look at its installed versions, find `10.0.108`, and say: *"Perfect, that's newer than 10.0.0, so let's run it!"* This mechanism is called **Roll-Forward**. By default, .NET assumes that patch updates (the last number in the version) contain only safe bug fixes, and therefore lets the app roll forward to the latest available patch on the server.

### The three golden rules to remember:

1. **global.json** = For developers and build servers. Controls the *compiler*. Stays in the repo.
2. **runtimeconfig.json** = For the production server. Controls the *engine*. Goes along with the deployment.
3. **You don't need an exact match** = You can safely use a newer SDK on your development computer than what's installed on the server—.NET handles compatibility in the background.

---

## Official sources and further reading

Would you like to learn more about how .NET handles build time, run time, and version matching? Here are the official Microsoft documentation sources on which this post is based:

* **[global.json overview](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json):** The complete guide to using `global.json` to define and pin which .NET SDK version controls the toolchain during compilation.
* **[Runtime configuration options](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/):** Microsoft's technical documentation on how `runtimeconfig.json` is structured and how it instructs the host environment on the server about the required frameworks.
* **[Control how .NET rolls forward](https://learn.microsoft.com/en-us/dotnet/core/versions/selection):** Explains in detail how framework selection happens at run time and how the *Roll-Forward* mechanism evaluates patch versions on the server.
* **[.NET application publishing overview](https://learn.microsoft.com/en-us/dotnet/core/deploying/):** Describes what actually happens when you run `dotnet publish` and how your binaries and configuration files are packaged for deployment.
