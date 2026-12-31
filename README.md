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

### NuGet-beroenden

Paketversioner hanteras centralt i `Directory.Packages.props`. Projekten anger endast vilka paket de använder;
transitiva beroenden låses i respektive `packages.lock.json`. Restore körs i låst läge vid build, så ändringar
som inte återspeglas i lockfilerna stoppas även i CI.

Lägg till eller ta bort en `PackageReference` i projektfilen och motsvarande `PackageVersion` i
`Directory.Packages.props`. Vid tillägg, uppdatering eller borttagning av beroenden, regenerera lockfilerna från
repo-roten och verifiera sedan med build:

```bash
dotnet restore --force-evaluate -p:RestoreLockedMode=false
dotnet build blog.pownas.se.slnx
```

Granska och checka in både `Directory.Packages.props` och de uppdaterade `packages.lock.json`-filerna.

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
│   ├── EnglishPosts/  # Engelska översättningar av blogginlägg
│   ├── Tags/          # Taggnamn, visningstitlar och beskrivningar
│   └── Site/          # Webbplatsinställningar i JSON
├── Pages/             # Startsida, inlägg, taggar och arkiv
├── Components/        # Razor-layout och återanvändbara komponenter
└── wwwroot/           # CSS, JavaScript, bilder och exporterad webbplats
```

Webbplatsens gemensamma titel, beskrivning och copyrighttext finns i
`BlogPownas/Data/Site/site.json`. Fälten `title`, `description` och `copyrightText` används på svenska; motsvarande
engelska texter anges med `englishTitle`, `englishDescription` och `englishCopyrightText`.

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
versaler och gemener. `name` är den stabila nyckeln i inläggens front matter. `title` och `description` används på
svenska, medan `englishTitle`, `englishDescription` och `englishSlug` styr visning och URL under `/en/tag/`.

Lägg bilder under `BlogPownas/wwwroot/img/` och länka till dem med en rotbaserad sökväg:

```markdown
![Beskrivning av bilden](/img/blogposts/min-bild.jpg)
```

Övriga statiska filer ligger också i `BlogPownas/wwwroot/`.

### Engelska översättningar

Skapa en fil i `BlogPownas/Data/EnglishPosts/` med samma datum som det svenska originalet och en engelsk slug,
till exempel `2024-12-03-using-html-data-attributes.md`. Lägg till `translationId` i front matter med originalets
filnamn utan `.md`, till exempel `translationId: 2024-12-03-htmlelement-dataset`. Översätt titel, sammanfattning och
innehåll i front matter och Markdown. `translationId` kopplar språkversionerna till varandra, medan filnamnets slug
styr den engelska URL:en; lägg inte till en separat kopplingsfil. Det går bra att checka in en svensk post först
och lägga till dess engelska fil senare. Språkväxlaren länkar till den riktiga översättningen när den finns; annars
öppnas Googles automatiska översättning av den svenska sidan. Engelska taggsidor och arkivet `/en/all-posts/` listar
även inlägg som saknar egen översättning och länkar då till Google Translate. Reservöversättningen är extern och
tillfällig; den kan behöva granskas, särskilt för tekniska detaljer och kodexempel. När en riktig översättning läggs
till kopplar `translationId` ihop den med originalet, så att språkväxlaren och listorna använder den engelska URL:en.
Om ett inlägg innehåller omfattande tredjepartsmaterial ska den engelska filen i stället innehålla en kort,
egenformulerad sammanfattning; översätt inte det skyddade materialet.

## Kommentarer med Giscus

Bloggposter använder [Giscus](https://giscus.app/) med GitHub Discussions. För att kontrollera eller ändra
konfigurationen:

1. Kontrollera att **Discussions** är aktiverat för `pownas/blog.pownas.se` under **Settings → General → Features**.
2. Installera [Giscus GitHub-appen](https://github.com/apps/giscus) på kontot eller organisationen där repot finns.
   Klicka på **Install**, välj **Only select repositories** och välj `pownas/blog.pownas.se` innan du bekräftar
   installationen. Giscus behöver läs- och skrivåtkomst till **Discussions**; GitHub kan även visa obligatorisk
   läsåtkomst till metadata. Om GitHub kräver godkännande av en organisationsägare behöver den personen
   godkänna installationen. Om appen redan är installerad, kontrollera under GitHub **Settings → Applications →
   Installed GitHub Apps → Giscus → Configure** att repot finns bland de valda.
3. Öppna [giscus.app](https://giscus.app/), välj repot och kategorin **General**. Det är bloggens befintliga
   Discussions-kategori.
4. Välj **Discussion title contains specific term** som mapping. Kopiera **Repository ID** och **Category ID**
   från giscus.app till `Giscus:RepositoryId` respektive `Giscus:CategoryId` i
   `BlogPownas/appsettings.json`. Fälten `Repository` och `Category` måste motsvara valen på giscus.app.
5. Använd **English** som språk, **Top** som inmatningsposition, aktivera reaktioner, stäng av metadata och
   behåll temat `preferred_color_scheme` om giscus.app-inställningarna ska motsvara bloggens konfiguration.

Giscus bäddas bara in på inläggssidor när både repository-ID och kategori-ID är ifyllda. Den svenska originalpostens
fullständiga kanoniska URL används som identifierare för både den svenska posten och dess engelska översättning,
så att båda språkversionerna delar samma diskussion. Basadressen
`BlogBaseUrl` i `BlogPownas/appsettings.json` ska vara `https://blog.pownas.se` för produktion; om den ändras
kan Giscus koppla inläggen till nya diskussioner. Samma identifierare används även vid statisk export. Startsidan,
taggsidor och arkivsidor får ingen kommentarsfunktion. Inställningarna är publika Giscus-ID:n, inte hemligheter.

## Tester

Playwright-testerna körs med C#-sviten mot Bevels lokala webbserver. Installera Chromium och kör testerna från repots rot:

```bash
dotnet build tests/BlogPownas.PlaywrightTests/BlogPownas.PlaywrightTests.csproj
pwsh artifacts/bin/BlogPownas.PlaywrightTests/debug/playwright.ps1 install chromium
dotnet test tests/BlogPownas.PlaywrightTests/BlogPownas.PlaywrightTests.csproj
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
