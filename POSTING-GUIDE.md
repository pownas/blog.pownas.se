# Skapa inlägg i bloggen

Bloggen använder Bevel för att läsa Markdown från `BlogPownas/Data/Posts/`. Du behöver .NET 10 SDK för att köra och
bygga projektet.

## Skapa ett inlägg

1. Skapa `BlogPownas/Data/Posts/YYYY-MM-DD-<slug>.md`, exempelvis `2026-12-19-din-slug.md`.
2. Lägg till Bevel-front matter överst:

   ```yaml
   ---
   title: "Din rubrik"
   slug: din-slug
   date: 2026-12-19
   authorId: pownas
   category: "dotnet,programmering"
   tags: [dotnet, csharp]
   summary: "En kort beskrivning av inlägget."
   ---
   ```

3. Skriv innehållet efter den avslutande `---` i Markdown.

Fildatumet hämtas från `date` i front matter. `slug` styr den sista delen av inläggets URL, som behåller formatet
`/år/månad/dag/slug/`. Datum kan anges som `YYYY-MM-DD` eller som ett ISO 8601-datum med tid och tidszon.

## Bilder

Lägg bilder under `BlogPownas/wwwroot/img/` och länka till dem med en rotbaserad sökväg:

```markdown
![Beskrivning av bilden](/img/blogposts/min-bild.jpg)
```

## Kategorier

En eller flera kategorier kan anges kommaseparerade i `category`. Varje kategori ska finnas i
`BlogPownas/Data/Categories/`. Kategorifilen innehåller:

```yaml
---
title: .NET
categoryName: dotnet
description: Inlägg om .NET-plattformen och dess verktyg.
---
```

Filnamnet, exempelvis `dotnet.md`, bestämmer kategorins URL (`/kategori/dotnet/`).

## Köra och publicera

Starta bloggen lokalt med `dotnet watch --project BlogPownas/BlogPownas.csproj --no-hot-reload`. Publicering sker
automatiskt via `.github/workflows/pages.yml`, som exporterar statiska filer med Bevel vid push till `master`.
