---
title: 'Create a shared vision: How to map your system landscape together with the C4 model'
date: '2026-07-14T21:31:00+02:00'
translationId: 2026-07-14-kartlagg-systemlandskap-med-c4-modellen
tags: ["agilt", "ledarskap", "programmering"]
---

Keeping track of a growing application portfolio is one of the biggest challenges in modern development organizations. When systems number 20+, or even approach 100+ different application components, it quickly becomes impossible to maintain a shared view if nobody has a clear overall picture.

Documenting everything in heavy text documents exhausts anyone and leads to passivity. To break down the silos between your development teams, you need a visual, interactive, and living method where the architecture is mapped out together.

<!--more-->

## The secret to successful mapping: Make it a workshop

Don't let a single architect sit alone in a room and draw a perfect but sterile map. Instead, bring together people from your different development teams in cross-functional groups.

* **Gather around a digital canvas:** Use flexible visual tools such as Miro, FigJam, or Mural where everyone can contribute at the same time.
* **Map dependencies together:** When developers discuss together how the systems actually integrate with one another, those invaluable "Aha!" moments emerge and build a truly shared vision.


## The C4 model: Architecture's answer to Google Maps

To keep a portfolio of dozens of applications from exploding into an unreadable "spaghetti map," we need a structure for zooming in and out. This is where the **C4 model** excels. It works just like a digital world map: you start with a global overview (the whole country) and zoom in step by step all the way to a neighborhood and individual houses.

Here's a practical guide for how to approach your system landscape step by step:

### Level 0: System Landscape Diagram (the whole country)

Before you dive into the official C4 levels, you need to start with an overall system map. If you have a large landscape with up to 25+ applications, this is by far the most important place to start.

* **What it shows:** All your applications are visualized as high-level boxes, together with your primary user groups and critical external systems (such as BankID, external APIs, or payment providers).
* **Rule:** Keep it strictly at the macro level! Don't go into databases, microservices, or programming languages here. A box represents a logical application (e.g. "Customer Portal" or "Invoicing Engine").
* **How to do it:** Write the applications on digital sticky notes, roughly group them by domain or business area (e.g. Finance, Logistics, Customer Journey), and draw only the most important integration lines. Focus on the critical flows.

![Level 0: System Landscape Diagram](/img/blogposts/2026-07-14-c4-modellen--level-0-1.png)
Level 0: System Landscape Diagram - Government perspective

![Level 0: System Landscape Diagram](/img/blogposts/2026-07-14-c4-modellen--level-0-2.png)
Level 0: System Landscape Diagram - Online shop perspective

```mermaid
graph TD
    %% Styling - WCAG AA-säkrade klasser (Tydlig kontrast och färgstyrning för alla teman)
    classDef blueTeam fill:#1e3a8a,stroke:#172554,stroke-width:2px,color:#ffffff;
    classDef greenTeam fill:#14532d,stroke:#0f172a,stroke-width:2px,color:#ffffff;
    classDef yellowTeam fill:#7c2d12,stroke:#451a03,stroke-width:2px,color:#ffffff;
    classDef redTeam fill:#7f1d1d,stroke:#4c0519,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#3f3f46,stroke:#18181b,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Aktörer (Överst)
    Medborgare["👥 Medborgare & Företag"]:::actor
    Handlaggare["🧑‍💼 Handläggare & Interna"]:::actor

    %% DOMÄN: Medborgartjänster (Team Alfa)
    subgraph AlfaDomain ["🟦 DOMÄN: MEDBORGARTJÄNSTER (Team Alfa)"]
        App1["App 1: E-tjänsteportal"]:::blueTeam
        App2["App 2: Mina Sidor"]:::blueTeam
        AppMiscAlfa["+ ca 15 externa e-tjänster"]:::blueTeam
    end

    %% DOMÄN: Ärendehantering (Team Beta)
    subgraph BetaDomain ["🟩 DOMÄN: ÄRENDEHANTERING (Team Beta)"]
        App21["App 21: Handläggning"]:::greenTeam
        App22["App 22: Diarieföring"]:::greenTeam
        AppMiscBeta["+ ca 20 handläggningsstöd"]:::greenTeam
    end

    %% DOMÄN: Registersystem (Team Gamma)
    subgraph GammaDomain ["🟨 DOMÄN: REGISTERSYSTEM (Team Gamma)"]
        App41["App 41: Master Register"]:::yellowTeam
        App42["App 42: Historiskt Arkiv"]:::yellowTeam
        AppMiscGamma["+ ca 15 register & databaser"]:::yellowTeam
    end

    %% DOMÄN: Gemensam Infrastruktur & Integration (Team Delta)
    subgraph DeltaDomain ["🟥 DOMÄN: INTEGRATION & INFRASTRUKTUR (Team Delta)"]
        App61["App 61: Säker API Gateway"]:::redTeam
        App62["App 62: Identitet & Behörighet (IAM)"]:::redTeam
        AppMiscDelta["+ ca 15 integrations- & säk-tjänster"]:::redTeam
    end

    %% Nationella / Externa System (Nederst)
    subgraph NationalSystems ["⬛ NATIONELLA / EXTERNA SYSTEM"]
        eIDAS["eIDAS / BankID<br/>(Legitimering)"]:::externalSystem
        SSC["Statens Servicecenter<br/>(SSC)"]:::externalSystem
        Navet["Navet<br/>(Skatteverket)"]:::externalSystem
        SDK["SDK<br/>(Säker Digital Kommunikation)"]:::externalSystem
    end

    %% Flöden och Relationer

    %% Aktörernas ingångar
    Medborgare -->|"Använder e-tjänster"| App1
    Medborgare -->|"Loggar in på"| App2
    Handlaggare -->|"Arbetar i"| App21
    Handlaggare -->|"Registrerar i"| App22

    %% Flöden mellan domäner (via integrationer)
    App1 & App2 -->|"Skickar data"| App61
    App21 & App22 -->|"Anropar API:er via"| App61

    App61 -->|"Hämtar grunddata från"| App41
    App61 -->|"Validerar behörighet via"| App62

    %% Integrationer ut mot nationella system
    App62 -->|"Verifierar e-legitimation"| eIDAS
    AppMiscDelta -->|"Synkar anställningsinfo"| SSC
    App41 -->|"Hämtar folkbokföring"| Navet
    App22 -->|"Skickar säkra myndighetsmeddelanden"| SDK
```

<details>
<summary>Mermaid code for Level 0: System Landscape Diagram</summary>

<pre><code>
graph TD
    %% Styling - WCAG AA-säkrade klasser (Tydlig kontrast och färgstyrning för alla teman)
    classDef blueTeam fill:#1e3a8a,stroke:#172554,stroke-width:2px,color:#ffffff;
    classDef greenTeam fill:#14532d,stroke:#0f172a,stroke-width:2px,color:#ffffff;
    classDef yellowTeam fill:#7c2d12,stroke:#451a03,stroke-width:2px,color:#ffffff;
    classDef redTeam fill:#7f1d1d,stroke:#4c0519,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#3f3f46,stroke:#18181b,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Aktörer (Överst)
    Medborgare["👥 Medborgare & Företag"]:::actor
    Handlaggare["🧑‍💼 Handläggare & Interna"]:::actor

    %% DOMÄN: Medborgartjänster (Team Alfa)
    subgraph AlfaDomain ["🟦 DOMÄN: MEDBORGARTJÄNSTER (Team Alfa)"]
        App1["App 1: E-tjänsteportal"]:::blueTeam
        App2["App 2: Mina Sidor"]:::blueTeam
        AppMiscAlfa["+ ca 15 externa e-tjänster"]:::blueTeam
    end

    %% DOMÄN: Ärendehantering (Team Beta)
    subgraph BetaDomain ["🟩 DOMÄN: ÄRENDEHANTERING (Team Beta)"]
        App21["App 21: Handläggning"]:::greenTeam
        App22["App 22: Diarieföring"]:::greenTeam
        AppMiscBeta["+ ca 20 handläggningsstöd"]:::greenTeam
    end

    %% DOMÄN: Registersystem (Team Gamma)
    subgraph GammaDomain ["🟨 DOMÄN: REGISTERSYSTEM (Team Gamma)"]
        App41["App 41: Master Register"]:::yellowTeam
        App42["App 42: Historiskt Arkiv"]:::yellowTeam
        AppMiscGamma["+ ca 15 register & databaser"]:::yellowTeam
    end

    %% DOMÄN: Gemensam Infrastruktur & Integration (Team Delta)
    subgraph DeltaDomain ["🟥 DOMÄN: INTEGRATION & INFRASTRUKTUR (Team Delta)"]
        App61["App 61: Säker API Gateway"]:::redTeam
        App62["App 62: Identitet & Behörighet (IAM)"]:::redTeam
        AppMiscDelta["+ ca 15 integrations- & säk-tjänster"]:::redTeam
    end

    %% Nationella / Externa System (Nederst)
    subgraph NationalSystems ["⬛ NATIONELLA / EXTERNA SYSTEM"]
        eIDAS["eIDAS / BankID<br/>(Legitimering)"]:::externalSystem
        SSC["Statens Servicecenter<br/>(SSC)"]:::externalSystem
        Navet["Navet<br/>(Skatteverket)"]:::externalSystem
        SDK["SDK<br/>(Säker Digital Kommunikation)"]:::externalSystem
    end

    %% Flöden och Relationer

    %% Aktörernas ingångar
    Medborgare -->|"Använder e-tjänster"| App1
    Medborgare -->|"Loggar in på"| App2
    Handlaggare -->|"Arbetar i"| App21
    Handlaggare -->|"Registrerar i"| App22

    %% Flöden mellan domäner (via integrationer)
    App1 & App2 -->|"Skickar data"| App61
    App21 & App22 -->|"Anropar API:er via"| App61

    App61 -->|"Hämtar grunddata från"| App41
    App61 -->|"Validerar behörighet via"| App62

    %% Integrationer ut mot nationella system
    App62 -->|"Verifierar e-legitimation"| eIDAS
    AppMiscDelta -->|"Synkar anställningsinfo"| SSC
    App41 -->|"Hämtar folkbokföring"| Navet
    App22 -->|"Skickar säkra myndighetsmeddelanden"| SDK

</code></pre>

</details>
<br />

### Level 1: System Context Diagram (the city)

Once the overall map is in place, zoom in on one system at a time. The System Context diagram puts a specific application right at the center.

* **What it shows:** The application in the middle, the specific users who interact with it, and the other internal or external systems it talks to directly.
* **Audience:** This diagram is a fantastic tool for product owners, new developers, and external stakeholders because it quickly explains *why* the system exists and *who* it helps.


![Level 1: System Context Diagram](/img/blogposts/2026-07-14-c4-modellen--level-1.png)
Level 1: System Context Diagram

```mermaid
graph TD
    %% Styling - WCAG AA-säkrade klasser (Tydlig kontrast i både Light & Dark Mode)
    classDef mainSystem fill:#15803d,stroke:#14532d,stroke-width:3px,color:#ffffff;
    classDef blueSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef redSystem fill:#b91c1c,stroke:#7f1d1d,stroke-width:2px,color:#ffffff;
    classDef yellowSystem fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#4b5563,stroke:#1f2937,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Användare (Aktörer)
    Handlaggare["🧑‍💼 Handläggare<br/><i>(Användare)</i>"]:::actor
    Registrator["🧑‍💻 Registrator<br/><i>(Användare)</i>"]:::actor

    %% Systemet i fokus (Mitten)
    App22["🟩 App 22: Diarieföring<br/><b>[SYSTEM I CENTRUM]</b><br/>Hanterar ärenden och beslut"]:::mainSystem

    %% Integrerade system (Grannar)
    App1["🟦 App 1: E-tjänsteportal<br/><i>(Medborgartjänster)</i>"]:::blueSystem
    App62["🟥 App 62: IAM<br/><i>(Identitet & Behörighet)</i>"]:::redSystem
    App41["🟨 App 41: Master Personregister<br/><i>(Grunddata)</i>"]:::yellowSystem
    SDK["⬛ SDK (Säker Digital Kommunikation)<br/><i>(Externt System)</i>"]:::externalSystem

    %% Flöden och relationer

    %% Användarinteraktioner (Går uppifrån och ner till systemet)
    Handlaggare -->|"Skapar och söker ärenden"| App22
    Registrator -->|"Kvalitetssäkrar och stänger ärenden"| App22

    %% Systemintegrationer (Går in och ut ur systemet i centrum)
    App1 -->|"Skickar automatiskt in nyskapade ansökningar"| App22
    App22 <-->|"Hämtar handläggares behörighet vid inloggning"| App62
    App22 -->|"Slår upp personnummer för att koppla person till ärende"| App41
    App22 -->|"Skickar säkra meddelanden till andra myndigheter"| SDK
```

<details>
<summary>Mermaid code for Level 1: System Context Diagram</summary>

<pre><code>
graph TD
    %% Styling - WCAG AA-säkrade klasser (Tydlig kontrast i både Light & Dark Mode)
    classDef mainSystem fill:#15803d,stroke:#14532d,stroke-width:3px,color:#ffffff;
    classDef blueSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef redSystem fill:#b91c1c,stroke:#7f1d1d,stroke-width:2px,color:#ffffff;
    classDef yellowSystem fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#4b5563,stroke:#1f2937,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Användare (Aktörer)
    Handlaggare["🧑‍💼 Handläggare<br/><i>(Användare)</i>"]:::actor
    Registrator["🧑‍💻 Registrator<br/><i>(Användare)</i>"]:::actor

    %% Systemet i fokus (Mitten)
    App22["🟩 App 22: Diarieföring<br/><b>[SYSTEM I CENTRUM]</b><br/>Hanterar ärenden och beslut"]:::mainSystem

    %% Integrerade system (Grannar)
    App1["🟦 App 1: E-tjänsteportal<br/><i>(Medborgartjänster)</i>"]:::blueSystem
    App62["🟥 App 62: IAM<br/><i>(Identitet & Behörighet)</i>"]:::redSystem
    App41["🟨 App 41: Master Personregister<br/><i>(Grunddata)</i>"]:::yellowSystem
    SDK["⬛ SDK (Säker Digital Kommunikation)<br/><i>(Externt System)</i>"]:::externalSystem

    %% Flöden och relationer

    %% Användarinteraktioner (Går uppifrån och ner till systemet)
    Handlaggare -->|"Skapar och söker ärenden"| App22
    Registrator -->|"Kvalitetssäkrar och stänger ärenden"| App22

    %% Systemintegrationer (Går in och ut ur systemet i centrum)
    App1 -->|"Skickar automatiskt in nyskapade ansökningar"| App22
    App22 <-->|"Hämtar handläggares behörighet vid inloggning"| App62
    App22 -->|"Slår upp personnummer för att koppla person till ärende"| App41
    App22 -->|"Skickar säkra meddelanden till andra myndigheter"| SDK

</code></pre>

</details>


### Level 2: Container Diagram (the neighborhood)

This is the level where things get really interesting for the developers on your teams. Now you open up the box from Level 1 to look inside.

* **What is a "Container"?** Forget Docker for a second. In the C4 model, a container is a standalone executable unit or data store. It could be a React SPA, a .NET API, a SQL database, or a message queue.
* **What it shows:** How the application is divided technically, which technologies are used (e.g. C# / .NET 10, PostgreSQL), and how these communicate with one another (e.g. via HTTPS/JSON or gRPC).
* **Why it solves the team problem:** It removes all the mystery around how a system works. If Team A needs to make a change in Team B's system, at Level 2 they can see exactly which parts are affected and how data flows.


![Level 2: Container Diagram](/img/blogposts/2026-07-14-c4-modellen--level-2.png)
Level 2: Container Diagram

```mermaid
graph TD
    %% Styling - WCAG AA-säkrade klasser (kontrast och färg hårdkodade för att klara både Light & Dark)
    classDef externalSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef boundary fill:none,stroke:#10b981,stroke-width:2px,stroke-dasharray: 5 5;

    %% Externa aktörer och system (Från Level 1)
    subgraph Externa ["Aktörer & Externa System"]
        Handlaggare["🧑‍💼 Handläggare<br/>(Användare)"]:::actor
        App1["App 1: E-tjänsteportal<br/><i>(Medborgartjänster)</i>"]:::externalSystem
        App62["App 62: IAM<br/><i>(Identitet & Behörighet)</i>"]:::externalSystem
        SDK["SDK (Säker Digital Kommunikation)<br/><i>(Externt System)</i>"]:::externalSystem
    end

    %% Systemgräns för App 22: Diarieföring (Level 2-fokus)
    subgraph App22 ["App 22: Diarieföring (Systemgräns)"]
        WebUI["🖥️ Webb-gränssnitt<br/><i>(React SPA)</i><br/>Körs i webbläsaren"]:::container
        API["⚙️ Backend API-tjänst<br/><i>(C# / .NET Core Web API)</i><br/>Hanterar affärslogik & validering"]:::container
        Worker["📮 Bakgrundstjänst<br/><i>(.NET Worker SDK / Queue Listener)</i><br/>Asynkron PDF/A-konvertering"]:::container
        Db[("💾 Ärendedatabas<br/><i>(PostgreSQL / SQL Server)</i><br/>Metadata & loggar")]:::database
        DocStorage["📂 Dokumentlagring<br/><i>(S3 / Krypterat filsystem)</i><br/>Fysiska PDF-filer & bilagor"]:::database
    end

    %% Applicera boundary-stylingen på subgrafen
    class App22 boundary;

    %% Integrationer och flöden

    %% Användarinteraktion
    Handlaggare -->|"1. Öppnar appen i browser / HTTPS"| WebUI
    Handlaggare -->|"2. Arbetar i gränssnittet / HTTPS"| API

    %% Interna anrop inom App 22
    WebUI -->|"Gör API-anrop<br/>HTTPS / JSON"| API

    %% Externa integrationer in/ut från API
    App1 -->|"Skickar blankett<br/>REST / HTTPS"| API
    API -->|"Hämtar behörighet<br/>HTTPS / gRPC"| App62
    API -->|"Skickar säkra meddelanden<br/>gRPC / HTTPS"| SDK

    %% Data- och lagringsanrop
    API -->|"Läser/Skriver metadata<br/>SQL / TCP (Port 5432)"| Db
    API -->|"Sparar bilagor<br/>SMB / HTTPS"| DocStorage

    %% Bakgrundsjobb
    API -.->|"Lägger i kö"| Worker
    Worker -->|"Långtidsarkiverar & uppdaterar fil<br/>SMB / HTTPS"| DocStorage
```

<details>
<summary>Mermaid code for Level 2: Container Diagram</summary>

<pre><code>

graph TD
    %% Styling - WCAG AA-säkrade klasser (kontrast och färg hårdkodade för att klara både Light & Dark)
    classDef externalSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef boundary fill:none,stroke:#10b981,stroke-width:2px,stroke-dasharray: 5 5;

    %% Externa aktörer och system (Från Level 1)
    subgraph Externa ["Aktörer & Externa System"]
        Handlaggare["🧑‍💼 Handläggare<br/>(Användare)"]:::actor
        App1["App 1: E-tjänsteportal<br/><i>(Medborgartjänster)</i>"]:::externalSystem
        App62["App 62: IAM<br/><i>(Identitet & Behörighet)</i>"]:::externalSystem
        SDK["SDK (Säker Digital Kommunikation)<br/><i>(Externt System)</i>"]:::externalSystem
    end

    %% Systemgräns för App 22: Diarieföring (Level 2-fokus)
    subgraph App22 ["App 22: Diarieföring (Systemgräns)"]
        WebUI["🖥️ Webb-gränssnitt<br/><i>(React SPA)</i><br/>Körs i webbläsaren"]:::container
        API["⚙️ Backend API-tjänst<br/><i>(C# / .NET Core Web API)</i><br/>Hanterar affärslogik & validering"]:::container
        Worker["📮 Bakgrundstjänst<br/><i>(.NET Worker SDK / Queue Listener)</i><br/>Asynkron PDF/A-konvertering"]:::container
        Db[("💾 Ärendedatabas<br/><i>(PostgreSQL / SQL Server)</i><br/>Metadata & loggar")]:::database
        DocStorage["📂 Dokumentlagring<br/><i>(S3 / Krypterat filsystem)</i><br/>Fysiska PDF-filer & bilagor"]:::database
    end

    %% Applicera boundary-stylingen på subgrafen
    class App22 boundary;

    %% Integrationer och flöden

    %% Användarinteraktion
    Handlaggare -->|"1. Öppnar appen i browser / HTTPS"| WebUI
    Handlaggare -->|"2. Arbetar i gränssnittet / HTTPS"| API

    %% Interna anrop inom App 22
    WebUI -->|"Gör API-anrop<br/>HTTPS / JSON"| API

    %% Externa integrationer in/ut från API
    App1 -->|"Skickar blankett<br/>REST / HTTPS"| API
    API -->|"Hämtar behörighet<br/>HTTPS / gRPC"| App62
    API -->|"Skickar säkra meddelanden<br/>gRPC / HTTPS"| SDK

    %% Data- och lagringsanrop
    API -->|"Läser/Skriver metadata<br/>SQL / TCP (Port 5432)"| Db
    API -->|"Sparar bilagor<br/>SMB / HTTPS"| DocStorage

    %% Bakgrundsjobb
    API -.->|"Lägger i kö"| Worker
    Worker -->|"Långtidsarkiverar & uppdaterar fil<br/>SMB / HTTPS"| DocStorage

</code></pre>

</details>


### Level 3: Component Diagram (the house) – *Use sparingly! Mostly for the development team*

Here you zoom in one more level, right into a specific container (such as the backend API).

* **What it shows:** How the code is structured internally in the form of controllers, services, and repositories, as well as how they depend on each other.
* **Warning:** Drawing and manually maintaining Level 3 for 80 applications is a Sisyphean task. Do this only for your 3–5 most complex, critical, or misunderstood applications. Let the rest stay at Level 2.


![Level 3: Component Diagram](/img/blogposts/2026-07-14-c4-modellen--level-3.png)
Level 3: Component Diagram (AI-generated image)

```mermaid
graph TD
    %% Styling (class definitioner)
    classDef external fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef component fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;

    %% Externa enheter (från Level 2)
    subgraph Ext [Externa källor / Gränssnitt]
        App1["App 1: E-Tjänsteportal<br/>(Externt System)"]:::external
        ReactSPA["Webb-gränssnitt<br/>(SPA - React)"]:::external
    end

    %% Containerns gräns (Level 3)
    subgraph BackendAPI ["⚙️ Backend API-tjänst (C# / .NET)"]
        DiaryController["Diary Controller<br/><i>(Component)</i><br/>Tar emot HTTP & mappar data"]:::component
        ValidationService["Validation Service<br/><i>(Component)</i><br/>Validerar personnr & lagkrav"]:::component
        DocManager["Document Manager<br/><i>(Component)</i><br/>Skapar diarienummer & PDF/A"]:::component
        DbRepo["Database Repository<br/><i>(Component - EF Core)</i><br/>Abstraherar databasfrågor"]:::component
        FileAdapter["File Storage Adapter<br/><i>(Component)</i><br/>Kapslar in filkryptering"]:::component

        %% Interna anrop i koden
        DiaryController -->|Skickar DTO| ValidationService
        ValidationService -->|Godkänd data| DocManager
        DocManager -->|Spara metadata| DbRepo
        DocManager -->|Spara fysisk fil| FileAdapter
    end

    %% Externa datalager (från Level 2)
    subgraph Storage [Datalagring]
        Db[("💾 Ärendedatabas<br/>(PostgreSQL)")]:::database
        FileSys["📂 Dokumentlagring<br/>(Krypterat filsystem)"]:::database
    end

    %% Kopplingar in och ut ur containern
    App1 -->|REST / HTTPS| DiaryController
    ReactSPA -->|JSON / HTTPS| DiaryController
    DbRepo -->|SQL / TCP Port 5432| Db
    FileAdapter -->|HTTPS / SMB| FileSys
```

<details>
<summary>Mermaid code for Level 3: Component Diagram</summary>

<pre><code>

graph TD
    %% Styling (class definitioner)
    classDef external fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef component fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;

    %% Externa enheter (från Level 2)
    subgraph Ext [Externa källor / Gränssnitt]
        App1["App 1: E-Tjänsteportal<br/>(Externt System)"]:::external
        ReactSPA["Webb-gränssnitt<br/>(SPA - React)"]:::external
    end

    %% Containerns gräns (Level 3)
    subgraph BackendAPI ["⚙️ Backend API-tjänst (C# / .NET)"]
        DiaryController["Diary Controller<br/><i>(Component)</i><br/>Tar emot HTTP & mappar data"]:::component
        ValidationService["Validation Service<br/><i>(Component)</i><br/>Validerar personnr & lagkrav"]:::component
        DocManager["Document Manager<br/><i>(Component)</i><br/>Skapar diarienummer & PDF/A"]:::component
        DbRepo["Database Repository<br/><i>(Component - EF Core)</i><br/>Abstraherar databasfrågor"]:::component
        FileAdapter["File Storage Adapter<br/><i>(Component)</i><br/>Kapslar in filkryptering"]:::component

        %% Interna anrop i koden
        DiaryController -->|Skickar DTO| ValidationService
        ValidationService -->|Godkänd data| DocManager
        DocManager -->|Spara metadata| DbRepo
        DocManager -->|Spara fysisk fil| FileAdapter
    end

    %% Externa datalager (från Level 2)
    subgraph Storage [Datalagring]
        Db[("💾 Ärendedatabas<br/>(PostgreSQL)")]:::database
        FileSys["📂 Dokumentlagring<br/>(Krypterat filsystem)"]:::database
    end

    %% Kopplingar in och ut ur containern
    App1 -->|REST / HTTPS| DiaryController
    ReactSPA -->|JSON / HTTPS| DiaryController
    DbRepo -->|SQL / TCP Port 5432| Db
    FileAdapter -->|HTTPS / SMB| FileSys

</code></pre>

</details>


### Level 4: Code Diagram (the room) – *Skip this! Very technical*

This level shows class diagrams and low-level code details. The C4 model recommends skipping this level entirely because it becomes outdated the moment a developer pushes new code. Let the development environment (IDE) take care of this instead.


## Tool tips for long-term success

For your teams to actually use, trust, and keep these visualizations alive, choose tools based on how you work:

> ### Option 1: For collaboration and workshops (Miro / FigJam)
> 
> 
> * **Advantage:** Extremely low barrier to entry. Drawing together during a workshop is incredibly easy and fun.
> * **Disadvantage:** It requires manual maintenance and quickly becomes outdated if nobody takes ownership afterward.
> 
> 

> ### Option 2: Architecture as Code (Structurizr / Mermaid.js)
> 
> 
> * **Advantage:** You describe the architecture in plain code (e.g. using a DSL or YAML) and save it directly in Git. The tool generates the diagrams automatically. Developers can then update the architecture through regular Pull Requests.
> * **Tip:** `Mermaid.js` is supported directly in Markdown documentation on platforms such as GitHub and Azure DevOps, making it easy to keep C4 diagrams in the code repository right next to the application.
> 
> 


## A perfect starter activity: The half-day workshop

Want to kick off collaboration and clear up the system jungle right away?

Book a half-day where representatives from all your teams come together. Ask them to map out the **System Landscape (Level 0)** for your applications together on a digital whiteboard. The discussions and clarifications that arise as you try to agree on which systems talk to which others will give collaboration, team spirit, and technical understanding a huge boost going forward.


## Sources and further reading for this blog post

To make the blog post more credible and give readers a chance to learn more, you can add the following references at the end of the post:

### The C4 Model (official website)
* *Source:* [c4model.com](https://c4model.com/)
* *Description:* Creator Simon Brown's official guide to the four levels (Context, Containers, Components, and Code) and how to draw effective system maps.


### Mermaid.js – Architecture as Code
* *Source:* [mermaid.js.org](https://mermaid.js.org/)
* *Description:* Documentation on rendering architecture diagrams directly in Markdown files on GitHub and Azure DevOps using plain text code.


### The C4 Model: Visualizing Software Architecture (book)
* *Author:* Simon Brown
* *YouTube:* [Visualizing Software Architecture](https://www.youtube.com/watch?v=sfqHggWY5Ds)
* *Amazon:* [amazon.com/Visualizing-Software-Architecture](https://www.amazon.com/C4-Model-Visualizing-Software-Architecture/dp/B0GC5YKYFD)
* *Description:* A handbook on communicating software architecture in an agile, visual way without getting stuck in old, heavyweight UML structures.


### InnerSource Commons
* *Source:* [innersourcecommons.org](https://innersourcecommons.org/)
* *Description:* Resources on applying open-source principles internally across teams to reduce bottlenecks and increase code sharing across large application portfolios.
