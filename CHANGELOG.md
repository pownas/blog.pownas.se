# Ändringslogg för blog.pownas.se
Denna fil innehåller en historik över ändringar som gjorts i bloggen.

Ändringsloggen följer [Keep a Changelog](https://keepachangelog.com/sv/1.1.0/) och projektets versionsnummer följer [Semantisk versionshantering (SemVer)](https://semver.org/lang/sv/spec/v2.0.0.html).


## [2.1.2](https://github.com/pownas/blog.pownas.se/compare/v2.1.1...v2.1.2) (2026-12-31)


### Felrättningar (Fixed)

* **content:** translate embedded English post text ([5c1f1a2](https://github.com/pownas/blog.pownas.se/commit/5c1f1a20d94542e5d46d8263b7a38802d813da93))
* **content:** translate embedded English post text ([4575cd5](https://github.com/pownas/blog.pownas.se/commit/4575cd5a411a5875619e55b639afac474fde3d55))

## [2.1.1](https://github.com/pownas/blog.pownas.se/compare/v2.1.0...v2.1.1) (2026-12-31)

### Ny funktionalitet (Added)
- Lagt till ett engelskt RSS-flöde på `/en/feed.xml` med engelsk flödeslänk i sidfoten och språkberoende RSS-autodiscovery.
- Lagt till paginering på den engelska startsidan och språkväxling mellan motsvarande sidor på svenska och engelska.
- Visar en AI-översättningsnotis på engelska översättningar med länk till det svenska originalet.

### Ändrad funktionalitet (Changed)
- Förbättrat pagineringen på båda startsidorna med konfigurerbar sidstorlek, sidnummerfönster och mobilradie. På sida 2 och framåt visas pagineringen både före och efter inläggen, välkomsttexten döljs och taggarna flyttas längst ned.
- Samlat webbplats-, paginerings- och RSS-inställningar under den validerade `BlogSettings`-sektionen och Giscus-inställningar under `GiscusSettings`.
- Lokaliserat datumformatet för svenska och engelska sidor och laddar Mermaid först när en sida innehåller diagram.
- Förbättrat sammanfattningar och källänkar i engelska bloggposter.

### Felrättningar (Fixed)
- Rättat Giscus-konfigurationen så att kommentarsfältet fungerar på både svenska och engelska versioner av bloggposter.
- Rättat bredden på kommentarspanelen så att den inte blir för smal på stora skärmar.
- Rättat blogg-posterna som avslutade med kodstängsel (```) så att de inte längre får en extra tom rad i slutet av inlägget.
- Lokaliserat länkarna till huvudsajten så att engelska sidor leder till den engelska versionen.
- Ändrat versionslänken i sidfoten så att den öppnar ändringsloggen.


## [2.1.0](https://github.com/pownas/blog.pownas.se/compare/v2.0.3...v2.1.0) (2026-12-31)

### Ny funktionalitet (Added)
- Lagt till engelska översättningar av bloggposterna med egna engelska URL-sluggar och koppling mellan språkversionerna. Google Translate används som reserv när en engelsk översättning saknas.
- Lagt till engelska taggsidor med engelska namn, beskrivningar och URL-sluggar.
- Lagt till språkväxling mellan svenska och engelska för bloggposter, taggar, arkiv och standardsidor, med tydligare markering av aktivt språk.

### Ändrad funktionalitet (Changed)
- Bytt till `MapStaticAssets` för statiska filer och lagt till innehållsbaserade hashvärden i CSS- och JavaScript-URL:er så att ändrade filer hämtas på nytt.

### Felrättningar (Fixed)
- Lokaliserat 404-sidan och temaväxlarens etiketter på engelska.
- Gjort inläggskorten på svenska och engelska taggsidor enhetliga, inklusive tagglänkar och länkar för att läsa vidare.


## [2.0.3](https://github.com/pownas/blog.pownas.se/compare/v2.0.2...v2.0.3) (2026-12-30)

### Ny funktionalitet (Added)
- Lagt till en länk på versionsnumret i sidfoten som öppnar motsvarande GitHub-release.
- Utökat tagglistan och sorterat taggarna alfabetiskt efter visningstitel på startsidan och i navigeringen.

## [2.0.2](https://github.com/pownas/blog.pownas.se/compare/v2.0.1...v2.0.2) (2026-12-26)

### Ny funktionalitet (Added)
- Lagt till kommentarsfält på bloggposter med Giscus, kopplat till GitHub Discussions.

### Felrättningar (Fixed)
- Korrigerat YAML-formateringen av taggarna i det senaste blogginlägget så att de läses in korrekt.

## [2.0.1](https://github.com/pownas/blog.pownas.se/compare/v2.0.0...v2.0.1) (2026-12-26)

### Felrättningar (Fixed)
- Rättat Giscus-konfigurationens repository-ID så att kommentarsfältet kopplas till bloggens GitHub-repository.

## [2.0.0] - 2026-12-26 - Helomskrivning från Jekyll till Bevel på .NET 11

v2.0.0 är en fullständig omskrivning av webbplatsen från Jekyll till ASP.NET Core, Bevel och .NET 11. Innehållet
är fortsatt Markdown, men dataladdning, sidgenerering, routing och publicering har byggts om för den nya plattformen.

### Ny funktionalitet (Added)
- Lagt till Bevel-baserad läsning av Markdown, front matter och separata JSON-datakällor.
- Lagt till Razor-sidor för startsida med paginering, alla inlägg, enskilda inlägg, taggar och en anpassad 404-sida.
- Lagt till RSS-flöde och sitemap genererade av Bevel.
- Lagt till beskrivningar och visningstitlar för taggar i `BlogPownas/Data/Tags/tags.json`.
- Lagt till responsiva webbläsartester för stående och liggande vyer på mobil, vikbar enhet, iPad och desktop.

### Ändrad funktionalitet (Changed)
- Bytt från Jekyll, Liquid och Ruby till ASP.NET Core, Razor och Bevel på `.NET 11`.
- Ändrat GitHub Actions-publiceringen till att bygga den statiska webbplatsen med .NET 11 och publicera Bevels output till GitHub Pages.
- Flyttat inläggen till `BlogPownas/Data/Posts/` med filnamn på formatet `YYYY-MM-DD-<slug>.md`.
- Behållit inläggens permanenta URL-format `/år/månad/dag/slug/`. Datum hämtas från `date` i front matter och sluggen från filnamnet.
- Flyttat webbplatsens titel och beskrivning till `BlogPownas/Data/Site/site.json`; copyrightens slutår följer året då webbplatsen byggs.
- Behållit stöd för GitHub Pages sökvägsbas och anpassad webbplatsadress via `BEVEL_PATH_BASE` och `BEVEL_SITE_URL`.
- Uppdaterat utvecklings- och publiceringsinstruktionerna för `.NET 11 och Bevel`.
- Moderniserat presentationen av inlägg med en tydlig vertikal kortlayout som fungerar på mobil, vikbara enheter, surfplattor och desktop.
- Anpassat navigeringen efter skärmstorlek och orientering: hamburgermeny på smala skärmar och i stående tabletvy, datornavigation i liggande tabletvy och på större skärmar.

### Föråldrad funktionalitet (Deprecated)
- Tagit bort Ruby och Jekyll som beroenden; de är inte längre nödvändiga för utveckling eller publicering.

### Borttagen funktionalitet (Removed)
- Tagit bort separata `year`, `month`, `day`, `slug` och `authorId`-fält från inläggens front matter. Författaren Pownas sätts automatiskt.
- Ersatt kategorier med `tags`-arrayer av strängar; taggarnas metadata hanteras separat i JSON.
- Tagit bort kravet på Ruby och Jekyll för utveckling och publicering.

### Felrättningar (Fixed)
- Säkerställt att menypanelen är stängd från start och inte öppnas av misstag när fönstret ändrar storlek.
- Låtit navigeringslogiken utgå från den faktiskt synliga menykontrollen så att CSS och JavaScript inte hamnar i olika responsiva lägen.
- Flera mindre rättningar efter uppdateringen till Bevel och .NET 11, inklusive korrigering av URL-generering, paginering och taggvisning.

### Säkerhet (Security)
- Tagit bort Ruby och Jekyll som beroenden, vilket minskar attackytan och säkerhetsriskerna.


## [1.3.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.3.0) - 2026-12-24 — Statistik via Cloudflare och Giscus-kommentarer

### Ny funktionalitet (Added)
- Giscus-kommentarer på bloggposter, kopplade till respektive posts kanoniska URL.
- Cloudflare Web Analytics på publicerade sidor när en token är konfigurerad.

## [1.2.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.2.0) - 2026-12-14 — Stöd för Mermaid-diagram, rubriklänkar och innehållsförteckning i bloggposter

### Ny funktionalitet (Added)
- Stöd för Mermaid-diagram, rubriklänkar och innehållsförteckning i
  bloggposter.
- Responsiv navigering och temakontroller byggdes om; senare förbättringar
  förfinade mobilmenyn och dess tillgänglighet.
- Tabeller i bloggposter kan rullas horisontellt på smala skärmar.

### Ändrad funktionalitet (Changed)
- Sidor och layout förbättrades, bland annat genom att sidor flyttades till
  `_pages`.
- Källfiler flyttades till `src/`; Jekylls byggflöde, Docker och Compose
  uppdaterades för den nya källmappen.
- Startsida, navigering, kategorivyer och inläggskort har fått fortsatta
  användbarhets- och layoutförbättringar.

### Felrättningar (Fixed)
- Förbättrad layout för sidan med alla inlägg och storleken på inläggskort på
  mobila enheter.

## [1.1.1](https://github.com/pownas/blog.pownas.se/releases/tag/v1.1.1) - 2025-06-24 — Förbättrad paginering och ökad tillgänglighet genom bättre tangentbordsstöd, fokushantering och färgkontrast

### Ny funktionalitet (Added)
- Pagineringen fick tydliga föregående-/nästa-knappar, sidnummer och
  ellipser samt responsiv utformning och ARIA-stöd.
- Kodblock och syntaxmarkering fick särskilda stilar för ljust och mörkt tema.
- Temaväxlaren fick sol-/mån-ikoner, tooltip och visuell återkoppling.
- Temat följer systemets inställning för mörkt läge när inget sparat val finns.
- Mobilnavigeringen fick tangentbordsstöd, Escape-stängning, tydligare
  expanderade tillstånd och förbättrad fokushantering.
- Interaktiva element fick tydligare fokusmarkeringar och förbättrad
  färgkontrast.

### Ändrad funktionalitet (Changed)
- Temaväxlaren flyttades till sidfoten och mobilmenyns samspel med den
  förbättrades.
- Navigeringens och kodblockens färger justerades för bättre kontrast i mörkt
  läge.
- Pagineringens layout och Liquid-logik förbättrades för första och sista sidan
  samt mellanliggande sidnummer.
- CSS organiserades med temavariabler och samlades i `assets/main.scss`;
  oanvända stilar togs bort och kommentarer om stilsektionerna återställdes.
- Inkrementell byggning aktiverades för snabbare lokal utveckling.
- Mobilnavigering, dropdown-menyer och temaknappens placering förbättrades.

### Felrättningar (Fixed)
- Temat återställs inte längre mellan sidnavigeringar, och sparade
  temainställningar valideras med felhantering för `localStorage`.
- Länken till `/sida/1` leder till startsidan och pagineringen hanterar
  sidnummer korrekt.
- Kontrastproblem i mörkt läge, inklusive text i navigeringsmenyer och
  kodblock, åtgärdades.
- Liquid- och SCSS-syntaxfel som hindrade korrekt rendering eller byggning
  åtgärdades.
- Startsida, kategorier och GitHub Pages-konfiguration korrigerades så att
  bloggen och dess innehåll visas korrekt.
- Bilden `IMG_1903.jpeg` flyttades till bildmappen och en motstridig
  `index.html`-fil togs bort.
- YAML-fel i bloggposten `2025-01-09-comparing-lists.md` rättades och
  filändelse lades till på DevSum 2025-inlägget.

## [1.1.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.1.0) - 2025-06-14 — Bloggplattformen byggs om med kategorisering av inlägg och dark mode

### Ny funktionalitet (Added)
- Bloggplattformen byggdes om med kategorisering av inlägg, kategorisidor,
  kategorilista på startsidan och kategori-taggar på inlägg.
- En sida med alla inlägg, förbättrad startsida och navigering med menyer för
  kategorier och senaste inlägg tillkom.
- Publiceringsguide och instruktioner för att lägga till inlägg och kategorier
  dokumenterades.
- Stöd för ljust och mörkt tema med en växlingsknapp tillkom.
- Bloggen använder Jekyll med Minima som grund och anpassade layouter för
  kategorier och inlägg.

### Ändrad funktionalitet (Changed)
- Layouter, header, footer, konfiguration och Gemfile anpassades för
  kategoribaserad publicering.
- Inlägg kan kopplas till flera kategorier genom kommaseparerade värden i
  front matter, till exempel `category: "HTML-Code,JavaScript-Code"`.
- Startsidan visar de senaste inläggen och en förbättrad inläggslista.
- Navigeringen anpassades för mobil och dator med dropdown-menyer.
- Dokumentationen för lokal utveckling, publicering och kategorier förbättrades.

### Felrättningar (Fixed)
- Pagineringen använder en startsida som fungerar med Jekylls
  `jekyll-paginate`-plugin.
- Kategorifiler skapades för kategorier som redan användes i inläggen.
- Layout och länkar för inlägg, kategorier och startsida korrigerades.

## [1.0.1](https://github.com/pownas/blog.pownas.se/releases/tag/v1.0.1) — Nya bloggposter

### Ny funktionalitet (Added)
- Nya bloggposter.

## [1.0.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.0.0) - 2022-05-30 — Major release v1.0: Jekyll Minima-baserade layouter för startsida, sidor och inlägg

### Ny funktionalitet (Added)
- Jekyll Minima-baserade layouter för startsida, sidor, inlägg och
  standardlayout.

## [0.0.4](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.4) — Lade till Jekyll Minima-temat

### Ny funktionalitet (Added)
- Jekyll Minima-temat lades till.

## [0.0.3](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.3) — Skapade YouTube-kanalen

### Ny funktionalitet (Added)
- YouTube-kanalen skapades.

## [0.0.2](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.2) — Andra release med förbättringar

### Ny funktionalitet (Added)
- Förbättringar inför den andra releasen.

## [0.0.1](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.1) — Skapade bloggen

### Ny funktionalitet (Added)
- Bloggen skapades.


# Mall för ny version
## [x.y.z](https://github.com/pownas/blog.pownas.se/releases/tag/vX.Y.Z) - YYYY-MM-DD - Titel på versionen

### Ny funktionalitet (Added)

### Ändrad funktionalitet (Changed)

### Föråldrad funktionalitet (Deprecated)

### Borttagen funktionalitet (Removed)

### Felrättningar (Fixed)

### Säkerhet (Security)
