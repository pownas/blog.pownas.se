# Skapa inlägg i bloggen

Bloggen använder Bevel för att läsa Markdown från `BlogPownas/Data/Posts/`. Du behöver .NET 10 SDK för att köra och
bygga projektet.

## Skapa ett inlägg

1. Skapa `BlogPownas/Data/Posts/YYYY-MM-DD-<slug>.md`, exempelvis `2026-12-19-din-slug.md`.
2. Lägg till Bevel-front matter överst:

   ```yaml
   ---
   title: "Din rubrik"
   date: 2026-12-19
   tags: ["dotnet", "programmering", "csharp"]
   summary: "En kort beskrivning av inlägget."
   ---
   ```

3. Skriv innehållet efter den avslutande `---` i Markdown.

`tags` är en array med strängar och ersätter den tidigare `category`-egenskapen. Taggarnas visningsnamn och beskrivningar
redigeras i `BlogPownas/Data/Tags/tags.json`; fältet `name` ska matcha en tagg i posternas `tags`-array.
Fildatumet och URL:ens år-, månads- och dagdelar hämtas från `date` i front matter. Ange därför inte separata `year`,
`month` eller `day`-fält. URL:ens slug hämtas från filnamnet efter `YYYY-MM-DD-`, så ange inte `slug` eller `authorId`
i front matter.
Alla inlägg får automatiskt författaren Pownas. Inläggets URL behåller formatet `/år/månad/dag/slug/`.
Taggsidor finns på `/tag/slug/`; äldre `/kategori/slug/`-länkar fungerar också. Datum kan anges som `YYYY-MM-DD` eller
som ett ISO 8601-datum med tid och tidszon.

## Bilder

Lägg bilder under `BlogPownas/wwwroot/img/` och länka till dem med en rotbaserad sökväg:

```markdown
![Beskrivning av bilden](/img/blogposts/min-bild.jpg)
```

## Köra och publicera

Starta bloggen lokalt med `dotnet watch --project BlogPownas/BlogPownas.csproj --no-hot-reload`. Publicering sker
automatiskt via `.github/workflows/pages.yml`, som exporterar statiska filer med Bevel vid push till `master`.
