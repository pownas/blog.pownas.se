# blog.pownas.se

En personlig blogg byggd med ASP.NET Core och [Bevel](https://github.com/khalidabuhakmeh/bevel). Inlägg och kategorier
skrivs i Markdown, sidorna renderas med Razor och GitHub Actions exporterar en statisk webbplats till GitHub Pages.

- **GitHub Pages:** [https://pownas.github.io/blog.pownas.se/](https://pownas.github.io/blog.pownas.se/)
- **Anpassad domän:** [https://blog.pownas.se/](https://blog.pownas.se/)

## Kom igång

Installera [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) och kör från repots rot:

```bash
dotnet restore BlogPownas/BlogPownas.csproj
dotnet watch --project BlogPownas/BlogPownas.csproj --no-hot-reload
```

Öppna adressen som visas i terminalen. Bevel renderar innehållet på nytt när filer ändras.

Exportera en statisk version lokalt:

```bash
dotnet run --project BlogPownas/BlogPownas.csproj -c Release -- --bevel-build
```

Färdiga filer hamnar i `BlogPownas/wwwroot/`. För GitHub Pages projektadress kan exporten köras med
`BEVEL_PATH_BASE=/blog.pownas.se`; Pages-workflowet sätter automatiskt rätt sökväg.

## Innehåll och struktur

```text
BlogPownas/
├── Data/
│   ├── Authors/       # Författare och authorId-referenser
│   ├── Categories/    # Kategorier och beskrivningar
│   ├── Posts/         # Blogginlägg i Markdown
│   └── Site/          # Webbplatsens titel och beskrivning
├── Pages/             # Startsida, inlägg, kategorier och arkiv
├── Components/        # Razor-layout och återanvändbara komponenter
└── wwwroot/           # CSS, JavaScript, bilder och exporterad webbplats
```

### Skapa ett inlägg

Skapa `BlogPownas/Data/Posts/<slug>.md` med Bevel-front matter:

```markdown
---
title: "En ny bloggpost"
date: 2026-12-19T10:00:00+01:00
authorId: pownas
category: "dotnet,programmering"
tags: [dotnet, csharp]
summary: "En kort beskrivning av inlägget."
---
Skriv innehållet här i Markdown.
```

Inläggens permanenta URL-format är `/år/månad/dag/slug/`. Använd kategorier som redan finns i
`BlogPownas/Data/Categories/`, eller lägg till en Markdown-fil där med `title`, `categoryName` och `description`.
Bilder och andra statiska filer ligger i `BlogPownas/wwwroot/`.

## Tester

Playwright-testerna körs mot Bevels lokala webbserver:

```bash
npm install
npx playwright install
npm test
```

## Publicering

Workflowet `.github/workflows/pages.yml` exporterar webbplatsen med .NET/Bevel och publicerar
`BlogPownas/wwwroot/` till GitHub Pages vid push till `master`. Ingen Ruby- eller Jekyll-installation behövs.
