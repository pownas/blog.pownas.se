---
slug: dotnet-11-migrering-av-arvidsonfoto
title: Från .NET 10 till .NET 11 på en kväll – så smidigt var det att uppgradera ArvidsonFoto.se
date: '2026-11-13T18:45:00+02:00'
authorId: pownas
category: programmering,csharp,dotnet
year: 2026
month: 11
day: 13
tags: []
---

När Microsoft släppte **.NET 11 GA** (General Availability) var jag redo. Eftersom jag redan hade kört förhandsversionen **RC1** i testmiljö och förberett kodbasen, tog själva migreringen från RC1 till skarp .NET 11-release bara en enda kväll – och hela sidan var uppe och snurrade i produktion innan läggdags.


<!--more-->
---

Här är en genomgång av hur resan från .NET 10 (via .NET 11 RC1) till skarpa .NET 11 såg ut för min pappas natur hemsida, [ArvidsonFoto.se](https://arvidsonfoto.se), inklusive de konkreta konfigurationsändringarna som krävdes, samt varför uppgraderingen till det moderna .NET-ekosystemet har gjort det till en ren fröjd att uppgradera till nya versioner.

## Varför uppgradera direkt vid release?

För ett hobby- och fotoprojekt med tusentals artbilder och taxonomiska listor handlar en uppgradering sällan om att jaga den allra senaste språkfinessen. I stället handlar det om tre saker:

1. **Livscykelhantering (LCM):** Genom att ligga i fas med aktuella releaser slipper man teknisk skuld och stora, smärtsamma "big bang"-migreringar vart annat eller vart tredje år.
2. **Prestanda och minneshantering:** Varje .NET-version filar ytterligare på JIT-kompilatorn (Just in time), garbage collection och minimala API:ernas svarstider – vilket märks direkt på en bildtung sajt.
3. **Renare kodbas:** Att löpande städa bort äldre workarounds håller projektet lättviktigt och enkelt att underhålla.

## Förarbetet med .NET 11 RC1 gjorde skillnaden

Hemligheten bakom att kunna produktionssätta samma kväll som GA-släppet ligger i att ta de eventuella smällarna redan under Release Candidate-fasen. Genom att hålla beroendeträdet litet (egen semantisk HTML/CSS/JS på frontenden och väl valda, standardnära NuGet-paket i backenden) fanns det nästan inga tredjepartspaket som bromsade.

### 1. Målramverk i `.csproj` (eller `Directory.Build.props`)

Steget från .NET 10 till .NET 11 i projektfilerna handlade i grunden om att byta `TargetFramework`. Eftersom RC1 redan använde `net11.0` krävdes ingen ändring här alls på själva GA-kvällen – det jobbet var redan gjort och verifierat:

```xml
<!-- Före (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>

```

```xml
<!-- Efter (.NET 11 RC1 & GA) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>

```

### 2. Central Package Management (`Directory.Packages.props`)

Tack vare Central Package Management räckte det att uppdatera paketversionerna på ett enda ställe i lösningen i stället för att jaga igenom varenda `.csproj`-fil. På releasekvällen handlade det bara om att ta bort `-rc.1`-suffixet:

```xml
<!-- Före (.NET 11 RC1) -->
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.0-rc.1.26451.2" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Tools" Version="11.0.0-rc.1.26451.2" />
    <PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="11.0.0-rc.1.26451.2" />
  </ItemGroup>
</Project>

```

```xml
<!-- Efter (.NET 11 GA) -->
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.0" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Tools" Version="11.0.0" />
    <PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="11.0.0" />
  </ItemGroup>
</Project>

```

### 3. SDK-styrning och `Dockerfile`

För att säkerställa deterministiska byggen både lokalt och i CI/CD låser jag SDK-versionen i `global.json` och pekar ut exakta taggar i `Dockerfile`. Även här var övergången från RC1 till GA en ren formalia på några rader:

```dockerfile
# Före (.NET 11 RC1)
FROM mcr.microsoft.com/dotnet/sdk:11.0-rc.1 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "ArvidsonFoto.Web/ArvidsonFoto.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0-rc.1 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ArvidsonFoto.Web.dll"]

```

```dockerfile
# Efter (.NET 11 GA)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "ArvidsonFoto.Web/ArvidsonFoto.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ArvidsonFoto.Web.dll"]

```

## Själva releasekvällen: Från RC1 till GA på under en timme

När .NET 11 GA väl landade och de sista diffarna ovan var committade var resten helautomatiskt:

1. **Bygg och test i CI/CD:** Pipelinen hämtade de skarpa `11.0`-avbilderna, körde samtliga automatiska tester med grönt resultat och byggde den nya container-imagen.
2. **Driftsättning:** Containern rullades ut i produktion med minimal nedtid.
3. **Verifiering:** Snabb kontroll av loggar, bildleverans och API-svar – inga oväntade runtime-fel, inga trasiga beroenden och ingen nattlig felsökning.

## Lärdomar att ta med sig

Att migrera mellan huvudversioner av .NET idag är ljusår ifrån hur det kunde se ut för tio år sedan. Tre principer har visat sig vara guld värda i mina egna projekt:

* **Håll beroendeträdet litet:** Ju färre tunga ramverk och tredjepartsbibliotek du drar in, desto snabbare kan du hoppa på nästa .NET-version.
* **Använd `Directory.Packages.props`:** Det sparar enormt mycket tid och minskar risken för versionskonflikter vid varje uppgradering.
* **Testa RC-releaserna tidigt:** Lägg en timme på RC1 eller RC2 så blir själva GA-kvällen bara en trygg och odramatisk rutinuppgift.

Nu rullar pappas fågel- och naturbilder vidare på .NET 11 – redo för ett nytt år av fotoexpeditioner!
