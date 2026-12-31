---
title: How I Built the Personal Finance App
date: '2025-10-28T07:55:32+02:00'
translationId: 2025-10-28-sa-byggde-jag-appen-privatekonomi
tags: ["ai", "csharp", "dotnet", "programmering"]
---

– from idea to a complete personal finance app in .NET

I've long wanted a tool that gives me real control over my personal finances – something fast and private, that runs locally or in my own cloud, and is also fun to use. That was the starting point for Privatekonomi: a Blazor Server application with .NET 9, MudBlazor, and .NET Aspire orchestrating all the services. In this blog post, I'll explain how I built the system in a week and a half with GitHub Copilot, what design choices I made, and show a lot of screenshots.
<!--more-->

Repo: https://github.com/pownas/Privatekonomi

---

## Why I built Privatekonomi

- I wanted 100% control over my data (local-first, easy to back up/export).
- Swedish banks, tax systems, and everyday workflows require a Swedish context and functionality.
- Most apps are either too simple, too locked down, or too difficult to customize.

The goal became a complete budgeting and finance platform where I can:
- Import transactions (CSV or automatically via PSD2 API)
- Categorize intelligently (rules, split categorization, suggestions)
- Manage investments, loans, balance sheets, and net worth
- Collaborate within the household (shared budgets, children's accounts, allowance)
- Run it wherever I want (locally, NAS, Raspberry Pi, server) with flexible storage

---

## The tech stack at a glance

- Frontend: Blazor Server + MudBlazor
- Backend: ASP.NET Core Web API
- Orchestration: .NET Aspire (telemetry, service discovery, dashboard)
- Data: EF Core with support for InMemory, SQLite, SQL Server, and JsonFile (backup/portability)
- Tests: Playwright for end-to-end
- Language: C# (.NET 9)

---

## Architecture with .NET Aspire

I chose .NET Aspire to:
- Start the entire solution with a single `dotnet run`
- Get telemetry (logs, traces, metrics) without extra friction
- Make service discovery between the Web app and API easier
- Improve the day-to-day developer experience

AppHost starts the web app and API, connects them, and displays everything in the Aspire Dashboard.
It provides a fast feedback loop during development and troubleshooting.

---

## Data and storage strategy

Initially, I used EF Core InMemory to quickly iterate on the UX and workflows. 
As the data model stabilized, I added:
- SQLite (default for production, simple and portable)
- SQL Server (for larger installations)
- JsonFile (backup/export and portability)

Everything is controlled through `appsettings.json`, so I can switch storage engines without touching the code.

---

## Key features I built

- User authentication and data isolation per user
- Dashboard with an overview, category charts, and time series
- Transactions with split categorization, rules, and suggestions
- Budgets: planned vs. actual
- Investments: Avanza import, automatic price updates
- Loans and repayment overview
- Savings goals and shared savings goals with invitations and roles
- Salary growth over an entire career
- Export by year (JSON/CSV), full backup/export
- Automatic bank import via PSD2 API (Swedbank, Avanza, ICA Banken)
- Dark mode and accessibility (WCAG 2.1 AA)

---

## Screenshots from the app

Below is a selection of screenshots from the app (light/dark where appropriate):

- Dashboard (light mode)  
  ![Dashboard (light mode)](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/dashboard-light.png)

- Dashboard (dark mode)  
  ![Dashboard (dark mode)](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/dashboard-dark.png)

- Transactions with search/filter and category chips  
  ![Transactions](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/transactions-light.png)

- Budgets: plan vs. actual  
  ![Budgets](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/budgets-light.png)

- Categories with color coding and hierarchy  
  ![Categories](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/categories-light.png)

- Import workflow (CSV)  
  ![CSV import workflow](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/import-light.png)

- Investments (overview and returns)  
  ![Investments](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/investments-light.png)

- Net worth over time  
  ![Net worth (chart)](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/networth-chart-light.png)

- Balance sheet  
  ![Balance sheet](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/balance-sheet-light.png)

- Loans and repayments  
  ![Loans and repayments](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/loans-light.png)

- Savings goals  
  ![Savings goals](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/goals-light.png)

- Salary growth  
  ![Salary growth](https://github.com/pownas/Privatekonomi/blob/8cbf92a5f832b83a54682477a16e8d05f90aeaab/docs/screenshots/salary-history-light.png)

---

## Automation and import workflows

I started with CSV imports (ICA Banken and Swedbank) to validate the data model and UI. Then I built automatic bank import via PSD2 API with OAuth2 and BankID workflows. For investments, there is an Avanza import with duplicate handling via ISIN.

- CSV import helps with historical data or when a bank API is unavailable.
- PSD2 provides real-time data and minimizes manual work.
- Yearly export (JSON/CSV) lets me archive and analyze externally.

---

## UI/UX and accessibility

MudBlazor gave me a fast, consistent, and attractive UI with:
- Dark mode with system preference
- Accessibility according to WCAG 2.1 AA
- Clear focus indicators and keyboard navigation
- Color contrasts tested for both light and dark modes

---

## Testing

I use Playwright for E2E tests. The application is automatically seeded with about 50 realistic transactions (Swedish examples) during development. The tests verify that lists, formatting, filters, and interactions work in the UI.

Example workflow:
```bash
cd tests/playwright
npm install
npx playwright install chromium
npm test
```

---

## Running the app and developer experience

For a quick start in Codespaces or locally, I use startup scripts that:
- Install the Aspire workload if needed
- Start all services and open Aspire Dashboard
- Set up a dev environment with test data

Manually:
```bash
# Orchestrate everything with Aspire
cd src/Privatekonomi.AppHost
dotnet run

# Endast webben
cd src/Privatekonomi.Web
dotnet run
```

---

## Lessons learned

- Start with InMemory for fast UX/flow iteration; add persistence once the model has stabilized.
- .NET Aspire is a game changer for the developer experience in multi-service projects.
- Build the category and rules engine early – it affects almost everything in a finance app.
- Invest in export/backup from day one for security and portability.
- Set up realistic, local test data – it improves UI decisions and tests.

---

## Next steps

- CI/CD with GitHub Actions
- Move default persistence to SQL Server/SQLite in more environments
- Unit tests and more coverage
- ML improvements to automatic categorization
- GUI for bank connections and more visualizations
- Mobile adaptation and possibly a companion app

---

## Links

- Repo: https://github.com/pownas/Privatekonomi
- Documentation and guides (storage, PSD2, import/export, Aspire, etc.) are in the repo under `docs/` and `wiki/`.

Thanks for reading! I hope Privatekonomi can inspire or help more people get a better handle on their finances – on their own terms.
