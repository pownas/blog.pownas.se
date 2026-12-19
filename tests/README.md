# Playwright-tester för blog.pownas.se

Tester körs mot Bevel-applikationen i `BlogPownas/`. Förutsättningar är .NET 10 SDK och Node.js.

## Installation

```bash
npm install
npx playwright install
```

## Köra testerna

```bash
npm test
```

Playwright startar automatiskt `BlogPownas/BlogPownas.csproj` på `http://localhost:4000`. Testerna kontrollerar bland
annat navigering, kategoritäckning, befintliga permalänkar, Markdown-funktioner och responsiv layout.

För en produktionskontroll mot den publicerade webbplatsen:

```bash
npm run test:prod
```

Visuella referensbilder uppdateras vid avsiktliga designändringar med `npx playwright test --update-snapshots`.
