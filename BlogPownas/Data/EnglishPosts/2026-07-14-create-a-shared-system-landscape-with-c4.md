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

```mermaid
graph TD
    %% Styling - WCAG AA-compliant classes (clear contrast and color control for all themes)
    classDef blueTeam fill:#1e3a8a,stroke:#172554,stroke-width:2px,color:#ffffff;
    classDef greenTeam fill:#14532d,stroke:#0f172a,stroke-width:2px,color:#ffffff;
    classDef yellowTeam fill:#7c2d12,stroke:#451a03,stroke-width:2px,color:#ffffff;
    classDef redTeam fill:#7f1d1d,stroke:#4c0519,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#3f3f46,stroke:#18181b,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Actors (top)
    Medborgare["👥 Citizens & Businesses"]:::actor
    Handlaggare["🧑‍💼 Caseworkers & internal users"]:::actor

    %% DOMAIN: Citizen services (Team Alfa)
    subgraph AlfaDomain ["🟦 DOMAIN: CITIZEN SERVICES (Team Alfa)"]
        App1["App 1: E-service portal"]:::blueTeam
        App2["App 2: My Pages"]:::blueTeam
        AppMiscAlfa["+ approx. 15 external e-services"]:::blueTeam
    end

    %% DOMAIN: Case management (Team Beta)
    subgraph BetaDomain ["🟩 DOMAIN: CASE MANAGEMENT (Team Beta)"]
        App21["App 21: Case handling"]:::greenTeam
        App22["App 22: Records management"]:::greenTeam
        AppMiscBeta["+ approx. 20 case management tools"]:::greenTeam
    end

    %% DOMAIN: Registry systems (Team Gamma)
    subgraph GammaDomain ["🟨 DOMAIN: REGISTRY SYSTEMS (Team Gamma)"]
        App41["App 41: Master Register"]:::yellowTeam
        App42["App 42: Historical archive"]:::yellowTeam
        AppMiscGamma["+ approx. 15 registries & databases"]:::yellowTeam
    end

    %% DOMAIN: Shared infrastructure & integration (Team Delta)
    subgraph DeltaDomain ["🟥 DOMAIN: INTEGRATION & INFRASTRUCTURE (Team Delta)"]
        App61["App 61: Secure API gateway"]:::redTeam
        App62["App 62: Identity & authorization (IAM)"]:::redTeam
        AppMiscDelta["+ approx. 15 integration & security services"]:::redTeam
    end

    %% National / external systems (bottom)
    subgraph NationalSystems ["⬛ NATIONAL / EXTERNAL SYSTEMS"]
        eIDAS["eIDAS / BankID<br/>(Authentication)"]:::externalSystem
        SSC["Statens Servicecenter<br/>(SSC)"]:::externalSystem
        Navet["Navet<br/>(Skatteverket)"]:::externalSystem
        SDK["SDK<br/>(Secure Digital Communication)"]:::externalSystem
    end

    %% Flows and relationships

    %% Actor entry points
    Medborgare -->|"Uses e-services"| App1
    Medborgare -->|"Signs in to"| App2
    Handlaggare -->|"Works in"| App21
    Handlaggare -->|"Registers in"| App22

    %% Cross-domain flows (through integrations)
    App1 & App2 -->|"Sends data"| App61
    App21 & App22 -->|"Calls APIs through"| App61

    App61 -->|"Retrieves master data from"| App41
    App61 -->|"Validates authorization through"| App62

    %% Integrations with national systems
    App62 -->|"Verifies e-identification"| eIDAS
    AppMiscDelta -->|"Syncs employment information"| SSC
    App41 -->|"Retrieves population registration data"| Navet
    App22 -->|"Sends secure messages to government agencies"| SDK
```

<details>
<summary>Mermaid code for Level 0: System Landscape Diagram</summary>

<pre><code>
graph TD
    %% Styling - WCAG AA-compliant classes (clear contrast and color control for all themes)
    classDef blueTeam fill:#1e3a8a,stroke:#172554,stroke-width:2px,color:#ffffff;
    classDef greenTeam fill:#14532d,stroke:#0f172a,stroke-width:2px,color:#ffffff;
    classDef yellowTeam fill:#7c2d12,stroke:#451a03,stroke-width:2px,color:#ffffff;
    classDef redTeam fill:#7f1d1d,stroke:#4c0519,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#3f3f46,stroke:#18181b,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Actors (top)
    Medborgare["👥 Citizens & Businesses"]:::actor
    Handlaggare["🧑‍💼 Caseworkers & internal users"]:::actor

    %% DOMAIN: Citizen services (Team Alfa)
    subgraph AlfaDomain ["🟦 DOMAIN: CITIZEN SERVICES (Team Alfa)"]
        App1["App 1: E-service portal"]:::blueTeam
        App2["App 2: My Pages"]:::blueTeam
        AppMiscAlfa["+ approx. 15 external e-services"]:::blueTeam
    end

    %% DOMAIN: Case management (Team Beta)
    subgraph BetaDomain ["🟩 DOMAIN: CASE MANAGEMENT (Team Beta)"]
        App21["App 21: Case handling"]:::greenTeam
        App22["App 22: Records management"]:::greenTeam
        AppMiscBeta["+ approx. 20 case management tools"]:::greenTeam
    end

    %% DOMAIN: Registry systems (Team Gamma)
    subgraph GammaDomain ["🟨 DOMAIN: REGISTRY SYSTEMS (Team Gamma)"]
        App41["App 41: Master Register"]:::yellowTeam
        App42["App 42: Historical archive"]:::yellowTeam
        AppMiscGamma["+ approx. 15 registries & databases"]:::yellowTeam
    end

    %% DOMAIN: Shared infrastructure & integration (Team Delta)
    subgraph DeltaDomain ["🟥 DOMAIN: INTEGRATION & INFRASTRUCTURE (Team Delta)"]
        App61["App 61: Secure API gateway"]:::redTeam
        App62["App 62: Identity & authorization (IAM)"]:::redTeam
        AppMiscDelta["+ approx. 15 integration & security services"]:::redTeam
    end

    %% National / external systems (bottom)
    subgraph NationalSystems ["⬛ NATIONAL / EXTERNAL SYSTEMS"]
        eIDAS["eIDAS / BankID<br/>(Authentication)"]:::externalSystem
        SSC["Statens Servicecenter<br/>(SSC)"]:::externalSystem
        Navet["Navet<br/>(Skatteverket)"]:::externalSystem
        SDK["SDK<br/>(Secure Digital Communication)"]:::externalSystem
    end

    %% Flows and relationships

    %% Actor entry points
    Medborgare -->|"Uses e-services"| App1
    Medborgare -->|"Signs in to"| App2
    Handlaggare -->|"Works in"| App21
    Handlaggare -->|"Registers in"| App22

    %% Cross-domain flows (through integrations)
    App1 & App2 -->|"Sends data"| App61
    App21 & App22 -->|"Calls APIs through"| App61

    App61 -->|"Retrieves master data from"| App41
    App61 -->|"Validates authorization through"| App62

    %% Integrations with national systems
    App62 -->|"Verifies e-identification"| eIDAS
    AppMiscDelta -->|"Syncs employment information"| SSC
    App41 -->|"Retrieves population registration data"| Navet
    App22 -->|"Sends secure messages to government agencies"| SDK

</code></pre>

</details>
<br />

### Level 1: System Context Diagram (the city)

Once the overall map is in place, zoom in on one system at a time. The System Context diagram puts a specific application right at the center.

* **What it shows:** The application in the middle, the specific users who interact with it, and the other internal or external systems it talks to directly.
* **Audience:** This diagram is a fantastic tool for product owners, new developers, and external stakeholders because it quickly explains *why* the system exists and *who* it helps.


```mermaid
graph TD
    %% Styling - WCAG AA-compliant classes (clear contrast in both light and dark modes)
    classDef mainSystem fill:#15803d,stroke:#14532d,stroke-width:3px,color:#ffffff;
    classDef blueSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef redSystem fill:#b91c1c,stroke:#7f1d1d,stroke-width:2px,color:#ffffff;
    classDef yellowSystem fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#4b5563,stroke:#1f2937,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Users (actors)
    Handlaggare["🧑‍💼 Caseworker<br/><i>(User)</i>"]:::actor
    Registrator["🧑‍💻 Registrar<br/><i>(User)</i>"]:::actor

    %% System in focus (center)
    App22["🟩 App 22: Records management<br/><b>[CENTRAL SYSTEM]</b><br/>Manages cases and decisions"]:::mainSystem

    %% Integrated systems (neighbors)
    App1["🟦 App 1: E-service portal<br/><i>(Citizen services)</i>"]:::blueSystem
    App62["🟥 App 62: IAM<br/><i>(Identity & authorization)</i>"]:::redSystem
    App41["🟨 App 41: Master person registry<br/><i>(Master data)</i>"]:::yellowSystem
    SDK["⬛ SDK (Secure Digital Communication)<br/><i>(External system)</i>"]:::externalSystem

    %% Flows and relationships

    %% User interactions (from top down to the system)
    Handlaggare -->|"Creates and searches for cases"| App22
    Registrator -->|"Quality-checks and closes cases"| App22

    %% System integrations (to and from the central system)
    App1 -->|"Automatically submits new applications"| App22
    App22 <-->|"Retrieves caseworker authorization at sign-in"| App62
    App22 -->|"Looks up personal identity numbers to link people to cases"| App41
    App22 -->|"Sends secure messages to other government agencies"| SDK
```

<details>
<summary>Mermaid code for Level 1: System Context Diagram</summary>

<pre><code>
graph TD
    %% Styling - WCAG AA-compliant classes (clear contrast in both light and dark modes)
    classDef mainSystem fill:#15803d,stroke:#14532d,stroke-width:3px,color:#ffffff;
    classDef blueSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef redSystem fill:#b91c1c,stroke:#7f1d1d,stroke-width:2px,color:#ffffff;
    classDef yellowSystem fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef externalSystem fill:#4b5563,stroke:#1f2937,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;

    %% Users (actors)
    Handlaggare["🧑‍💼 Caseworker<br/><i>(User)</i>"]:::actor
    Registrator["🧑‍💻 Registrar<br/><i>(User)</i>"]:::actor

    %% System in focus (center)
    App22["🟩 App 22: Records management<br/><b>[CENTRAL SYSTEM]</b><br/>Manages cases and decisions"]:::mainSystem

    %% Integrated systems (neighbors)
    App1["🟦 App 1: E-service portal<br/><i>(Citizen services)</i>"]:::blueSystem
    App62["🟥 App 62: IAM<br/><i>(Identity & authorization)</i>"]:::redSystem
    App41["🟨 App 41: Master person registry<br/><i>(Master data)</i>"]:::yellowSystem
    SDK["⬛ SDK (Secure Digital Communication)<br/><i>(External system)</i>"]:::externalSystem

    %% Flows and relationships

    %% User interactions (from top down to the system)
    Handlaggare -->|"Creates and searches for cases"| App22
    Registrator -->|"Quality-checks and closes cases"| App22

    %% System integrations (to and from the central system)
    App1 -->|"Automatically submits new applications"| App22
    App22 <-->|"Retrieves caseworker authorization at sign-in"| App62
    App22 -->|"Looks up personal identity numbers to link people to cases"| App41
    App22 -->|"Sends secure messages to other government agencies"| SDK

</code></pre>

</details>


### Level 2: Container Diagram (the neighborhood)

This is the level where things get really interesting for the developers on your teams. Now you open up the box from Level 1 to look inside.

* **What is a "Container"?** Forget Docker for a second. In the C4 model, a container is a standalone executable unit or data store. It could be a React SPA, a .NET API, a SQL database, or a message queue.
* **What it shows:** How the application is divided technically, which technologies are used (e.g. C# / .NET 10, PostgreSQL), and how these communicate with one another (e.g. via HTTPS/JSON or gRPC).
* **Why it solves the team problem:** It removes all the mystery around how a system works. If Team A needs to make a change in Team B's system, at Level 2 they can see exactly which parts are affected and how data flows.


```mermaid
graph TD
    %% Styling - WCAG AA-compliant classes (hard-coded contrast and colors for light and dark modes)
    classDef externalSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef boundary fill:none,stroke:#10b981,stroke-width:2px,stroke-dasharray: 5 5;

    %% External actors and systems (from Level 1)
    subgraph Externa ["Actors & External Systems"]
        Handlaggare["🧑‍💼 Caseworker<br/>(User)"]:::actor
        App1["App 1: E-service portal<br/><i>(Citizen services)</i>"]:::externalSystem
        App62["App 62: IAM<br/><i>(Identity & authorization)</i>"]:::externalSystem
        SDK["SDK (Secure Digital Communication)<br/><i>(External system)</i>"]:::externalSystem
    end

    %% System boundary for App 22: Records management (Level 2 focus)
    subgraph App22 ["App 22: Records management (system boundary)"]
        WebUI["🖥️ Web interface<br/><i>(React SPA)</i><br/>Runs in the browser"]:::container
        API["⚙️ Backend API service<br/><i>(C# / .NET Core Web API)</i><br/>Handles business logic & validation"]:::container
        Worker["📮 Background service<br/><i>(.NET Worker SDK / Queue Listener)</i><br/>Asynchronous PDF/A conversion"]:::container
        Db[("💾 Case database<br/><i>(PostgreSQL / SQL Server)</i><br/>Metadata & logs")]:::database
        DocStorage["📂 Document storage<br/><i>(S3 / encrypted file system)</i><br/>Physical PDF files & attachments"]:::database
    end

    %% Apply the boundary styling to the subgraph
    class App22 boundary;

    %% Integrations and flows

    %% User interaction
    Handlaggare -->|"1. Opens the app in a browser / HTTPS"| WebUI
    Handlaggare -->|"2. Works in the interface / HTTPS"| API

    %% Internal calls within App 22
    WebUI -->|"Makes an API request<br/>HTTPS / JSON"| API

    %% External integrations to/from the API
    App1 -->|"Submits a form<br/>REST / HTTPS"| API
    API -->|"Retrieves authorization<br/>HTTPS / gRPC"| App62
    API -->|"Sends secure messages<br/>gRPC / HTTPS"| SDK

    %% Data and storage requests
    API -->|"Reads/writes metadata<br/>SQL / TCP (Port 5432)"| Db
    API -->|"Saves attachments<br/>SMB / HTTPS"| DocStorage

    %% Background jobs
    API -.->|"Queues"| Worker
    Worker -->|"Archives long-term & updates file<br/>SMB / HTTPS"| DocStorage
```

<details>
<summary>Mermaid code for Level 2: Container Diagram</summary>

<pre><code>

graph TD
    %% Styling - WCAG AA-compliant classes (hard-coded contrast and colors for light and dark modes)
    classDef externalSystem fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef actor fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;
    classDef boundary fill:none,stroke:#10b981,stroke-width:2px,stroke-dasharray: 5 5;

    %% External actors and systems (from Level 1)
    subgraph Externa ["Actors & External Systems"]
        Handlaggare["🧑‍💼 Caseworker<br/>(User)"]:::actor
        App1["App 1: E-service portal<br/><i>(Citizen services)</i>"]:::externalSystem
        App62["App 62: IAM<br/><i>(Identity & authorization)</i>"]:::externalSystem
        SDK["SDK (Secure Digital Communication)<br/><i>(External system)</i>"]:::externalSystem
    end

    %% System boundary for App 22: Records management (Level 2 focus)
    subgraph App22 ["App 22: Records management (system boundary)"]
        WebUI["🖥️ Web interface<br/><i>(React SPA)</i><br/>Runs in the browser"]:::container
        API["⚙️ Backend API service<br/><i>(C# / .NET Core Web API)</i><br/>Handles business logic & validation"]:::container
        Worker["📮 Background service<br/><i>(.NET Worker SDK / Queue Listener)</i><br/>Asynchronous PDF/A conversion"]:::container
        Db[("💾 Case database<br/><i>(PostgreSQL / SQL Server)</i><br/>Metadata & logs")]:::database
        DocStorage["📂 Document storage<br/><i>(S3 / encrypted file system)</i><br/>Physical PDF files & attachments"]:::database
    end

    %% Apply the boundary styling to the subgraph
    class App22 boundary;

    %% Integrations and flows

    %% User interaction
    Handlaggare -->|"1. Opens the app in a browser / HTTPS"| WebUI
    Handlaggare -->|"2. Works in the interface / HTTPS"| API

    %% Internal calls within App 22
    WebUI -->|"Makes an API request<br/>HTTPS / JSON"| API

    %% External integrations to/from the API
    App1 -->|"Submits a form<br/>REST / HTTPS"| API
    API -->|"Retrieves authorization<br/>HTTPS / gRPC"| App62
    API -->|"Sends secure messages<br/>gRPC / HTTPS"| SDK

    %% Data and storage requests
    API -->|"Reads/writes metadata<br/>SQL / TCP (Port 5432)"| Db
    API -->|"Saves attachments<br/>SMB / HTTPS"| DocStorage

    %% Background jobs
    API -.->|"Queues"| Worker
    Worker -->|"Archives long-term & updates file<br/>SMB / HTTPS"| DocStorage

</code></pre>

</details>


### Level 3: Component Diagram (the house) – *Use sparingly! Mostly for the development team*

Here you zoom in one more level, right into a specific container (such as the backend API).

* **What it shows:** How the code is structured internally in the form of controllers, services, and repositories, as well as how they depend on each other.
* **Warning:** Drawing and manually maintaining Level 3 for 80 applications is a Sisyphean task. Do this only for your 3–5 most complex, critical, or misunderstood applications. Let the rest stay at Level 2.


```mermaid
graph TD
    %% Styling (class definitions)
    classDef external fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef component fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;

    %% External systems (from Level 2)
    subgraph Ext [External sources / interfaces]
        App1["App 1: E-service portal<br/>(External system)"]:::external
        ReactSPA["Web interface<br/>(SPA - React)"]:::external
    end

    %% Container boundary (Level 3)
    subgraph BackendAPI ["⚙️ Backend API service (C# / .NET)"]
        DiaryController["Diary Controller<br/><i>(Component)</i><br/>Receives HTTP & maps data"]:::component
        ValidationService["Validation Service<br/><i>(Component)</i><br/>Validates personal ID numbers & legal requirements"]:::component
        DocManager["Document Manager<br/><i>(Component)</i><br/>Creates case numbers & PDF/A"]:::component
        DbRepo["Database Repository<br/><i>(Component - EF Core)</i><br/>Abstracts database queries"]:::component
        FileAdapter["File Storage Adapter<br/><i>(Component)</i><br/>Encapsulates file encryption"]:::component

        %% Internal calls in the code
        DiaryController -->|Sends DTO| ValidationService
        ValidationService -->|Validated data| DocManager
        DocManager -->|Save metadata| DbRepo
        DocManager -->|Save physical file| FileAdapter
    end

    %% External data stores (from Level 2)
    subgraph Storage [Data storage]
        Db[("💾 Case database<br/>(PostgreSQL)")]:::database
        FileSys["📂 Document storage<br/>(Encrypted file system)"]:::database
    end

    %% Connections into and out of the container
    App1 -->|REST / HTTPS| DiaryController
    ReactSPA -->|JSON / HTTPS| DiaryController
    DbRepo -->|SQL / TCP Port 5432| Db
    FileAdapter -->|HTTPS / SMB| FileSys
```

<details>
<summary>Mermaid code for Level 3: Component Diagram</summary>

<pre><code>

graph TD
    %% Styling (class definitions)
    classDef external fill:#1f4068,stroke:#162447,stroke-width:2px,color:#ffffff;
    classDef component fill:#e4e4e7,stroke:#27272a,stroke-width:2px,color:#18181b;
    classDef container fill:#005a9c,stroke:#003c66,stroke-width:2px,color:#ffffff;
    classDef database fill:#d97706,stroke:#78350f,stroke-width:2px,color:#ffffff;

    %% External systems (from Level 2)
    subgraph Ext [External sources / interfaces]
        App1["App 1: E-service portal<br/>(External system)"]:::external
        ReactSPA["Web interface<br/>(SPA - React)"]:::external
    end

    %% Container boundary (Level 3)
    subgraph BackendAPI ["⚙️ Backend API service (C# / .NET)"]
        DiaryController["Diary Controller<br/><i>(Component)</i><br/>Receives HTTP & maps data"]:::component
        ValidationService["Validation Service<br/><i>(Component)</i><br/>Validates personal ID numbers & legal requirements"]:::component
        DocManager["Document Manager<br/><i>(Component)</i><br/>Creates case numbers & PDF/A"]:::component
        DbRepo["Database Repository<br/><i>(Component - EF Core)</i><br/>Abstracts database queries"]:::component
        FileAdapter["File Storage Adapter<br/><i>(Component)</i><br/>Encapsulates file encryption"]:::component

        %% Internal calls in the code
        DiaryController -->|Sends DTO| ValidationService
        ValidationService -->|Validated data| DocManager
        DocManager -->|Save metadata| DbRepo
        DocManager -->|Save physical file| FileAdapter
    end

    %% External data stores (from Level 2)
    subgraph Storage [Data storage]
        Db[("💾 Case database<br/>(PostgreSQL)")]:::database
        FileSys["📂 Document storage<br/>(Encrypted file system)"]:::database
    end

    %% Connections into and out of the container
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
