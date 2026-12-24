# blog.pownas.se

En personlig blogg byggd med ASP.NET Core och [Bevel](https://github.com/khalidabuhakmeh/bevel). Inlägg och taggar
skrivs i Markdown, sidorna renderas med Razor och GitHub Actions exporterar en statisk webbplats till GitHub Pages.

- **GitHub Pages:** [https://pownas.github.io/blog.pownas.se/](https://pownas.github.io/blog.pownas.se/)
- **Anpassad domän:** [https://blog.pownas.se/](https://blog.pownas.se/)

## Kom igång

Installera [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) och kör från repots rot:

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
│   ├── Posts/         # Blogginlägg i Markdown
│   ├── Tags/          # Taggnamn, visningstitlar och beskrivningar
│   └── Site/          # Webbplatsinställningar i JSON
├── Pages/             # Startsida, inlägg, taggar och arkiv
├── Components/        # Razor-layout och återanvändbara komponenter
└── wwwroot/           # CSS, JavaScript, bilder och exporterad webbplats
```

### Skapa ett inlägg

Skapa `BlogPownas/Data/Posts/YYYY-MM-DD-<slug>.md` med Bevel-front matter:

```markdown
---
title: "En ny bloggpost"
date: 2026-12-19T10:00:00+01:00
tags: ["dotnet", "csharp", "programmering"]
summary: "En kort beskrivning av inlägget."
---
Skriv innehållet här i Markdown.
```

Datum kan anges som `YYYY-MM-DD` eller ett ISO 8601-datum med tid och tidszon. År, månad och dag i URL:en härleds från
`date`; ange inte separata `year`, `month` eller `day`-fält. Slug härleds från filnamnet efter `YYYY-MM-DD-`, så ange
inte `slug` i front matter. Alla inlägg får automatiskt författaren Pownas; ange inte `authorId`.

`tags` är en array med strängar och ersätter den tidigare `category`-egenskapen. Taggsidor finns på `/tag/slug/`;
äldre `/kategori/slug/`-länkar fungerar också. Taggarnas visningsnamn och beskrivningar hanteras i
`BlogPownas/Data/Tags/tags.json`; varje `name` där ska matcha en tagg i inläggens `tags`-array, utan hänsyn till
versaler och gemener.

Lägg bilder under `BlogPownas/wwwroot/img/` och länka till dem med en rotbaserad sökväg:

```markdown
![Beskrivning av bilden](/img/blogposts/min-bild.jpg)
```

Övriga statiska filer ligger också i `BlogPownas/wwwroot/`.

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

Cloudflare Web Analytics läggs till i den statiska exporten endast när Pages-workflowet körs i
produktionsmiljö med en konfigurerad token. Lägg till `blog.pownas.se` i Cloudflare Web Analytics och
kopiera webbplatsens beacon-token till en repository secret med namnet `CLOUDFLARE_TOKEN` under
**Settings → Secrets and variables → Actions**. Tokenen är publik och blir synlig i den genererade
HTML-koden. Lokala körningar och exporter använder Development-profilen och saknar normalt token, så
analysskriptet inkluderas inte.
