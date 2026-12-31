# Ändringslogg för blog.pownas.se
Denna fil innehåller en historik över ändringar som gjorts i bloggen.

Ändringsloggen följer [Keep a Changelog](https://keepachangelog.com/sv/1.1.0/) och projektets versionsnummer följer [Semantisk versionshantering (SemVer)](https://semver.org/lang/sv/spec/v2.0.0.html).


## [3.0.0](https://github.com/pownas/blog.pownas.se/compare/v2.1.1...v3.0.0) (2026-12-31)


### ⚠ BREAKING CHANGES

* **translations:** add English posts with independent slugs

### Ny funktionalitet (Added)

* add English feed and improve localized pagination ([397a0c1](https://github.com/pownas/blog.pownas.se/commit/397a0c178161c9f1cb9754612567c6fcbf9d65c7))
* add English translations and Google Translate fallback ([4529c92](https://github.com/pownas/blog.pownas.se/commit/4529c9211f70ab40f9eaf28d12135c5aa6384c03))
* add hashed static asset URLs and tests ([dbc133e](https://github.com/pownas/blog.pownas.se/commit/dbc133e77662631c10aa6c7ce1c74bd1eccb2f9c))
* add localized English site content ([2a71382](https://github.com/pownas/blog.pownas.se/commit/2a713828d18ac6620a687d8c7fdd0aa72036da5b))
* add pagination to English posts ([c3dc12f](https://github.com/pownas/blog.pownas.se/commit/c3dc12fc98a1c95b2b8f2fb1d5ecde4aa0239cdf))
* **analytics:** add Cloudflare analytics to production export ([1e4850b](https://github.com/pownas/blog.pownas.se/commit/1e4850bd67d700f13d9948fc2139e9fef05b21b0))
* **blog:** clarify translations and align comments ([2a96315](https://github.com/pownas/blog.pownas.se/commit/2a96315a300d230199cf23eca844cb57bf920a50))
* **comments:** add Giscus to blog posts ([17402ff](https://github.com/pownas/blog.pownas.se/commit/17402ff01755607a72644b6deab4de33fac4e429))
* **comments:** add Giscus to blog posts in v1.3 ([8fea7f4](https://github.com/pownas/blog.pownas.se/commit/8fea7f45c9816cbad3aee11898954cecdb8ef63a))
* **comments:** add Giscus to post pages ([7ea44dd](https://github.com/pownas/blog.pownas.se/commit/7ea44ddf19eaf21ba75803f86e54d575cd7f518c))
* **config:** validate typed site settings ([ba6cde1](https://github.com/pownas/blog.pownas.se/commit/ba6cde15358c0c2253a777449906ae6cfe2f3954))
* Create giscus.json ([60269ba](https://github.com/pownas/blog.pownas.se/commit/60269bafc870bce21a3f6e9162156d679e4bf0c1))
* **footer:** länka versionsnummer till release ([1f877cb](https://github.com/pownas/blog.pownas.se/commit/1f877cb561a9ac5395bd2021713b8fa070834e21))
* **footer:** link version to release ([f632d32](https://github.com/pownas/blog.pownas.se/commit/f632d326a16e98f6c598f5be13d6ea7c62cb794a))
* format site dates and defer Mermaid loading ([2b7902c](https://github.com/pownas/blog.pownas.se/commit/2b7902c42192fd74ef47ed190356ae6c135b58cf))
* **home:** show tags on every page ([909223e](https://github.com/pownas/blog.pownas.se/commit/909223e8a5948a22f12687c57fc4d8cd8c89d33c))
* **pagination:** configure responsive page visibility ([2c194d4](https://github.com/pownas/blog.pownas.se/commit/2c194d447080ddf0dfc2dd442fbf765749af4201))
* **pagination:** improve responsive navigation and configuration ([f040161](https://github.com/pownas/blog.pownas.se/commit/f0401611a463d5438e853d7b68b854fadcb4c46f))
* **rss:** add English feed ([e8a554c](https://github.com/pownas/blog.pownas.se/commit/e8a554c2bccccb4ec1476a88e18626145eeef37a))
* sort and expand tag lists ([5e0eabd](https://github.com/pownas/blog.pownas.se/commit/5e0eabd2cba761e88b772217e88cb0f986949954))
* **tags:** add localized English tag pages ([81e9394](https://github.com/pownas/blog.pownas.se/commit/81e9394b872dea12a43da5edf2aa58f9e5074300))
* **tests:** add Giscus configuration tests for allowed origins and local development ([d6477cf](https://github.com/pownas/blog.pownas.se/commit/d6477cfa5478f13faf45f2987da42514948befab))
* **toc:** add responsive article navigation ([7f9abde](https://github.com/pownas/blog.pownas.se/commit/7f9abde7444b1cf016efd8068775efb8e39cc0d5))
* **toc:** include fifth-level headings ([0863d11](https://github.com/pownas/blog.pownas.se/commit/0863d1114bdda3ab44866c55e9931b8756ea6bd3))
* **translations:** add English posts with independent slugs ([8905b2e](https://github.com/pownas/blog.pownas.se/commit/8905b2ee99469d0b0c06149d934ada0b5ffa70c1))
* **versioning:** embed version from version.txt in footer and update version to 2.0.0 ([88cc7f5](https://github.com/pownas/blog.pownas.se/commit/88cc7f5338fd572337cc969fb176a25d486d7998))


### Ändrad funktionalitet (Changed)

* **comments:** configure blog base URL ([679c636](https://github.com/pownas/blog.pownas.se/commit/679c6360ba70a4a22967668dd32ff9b10f095096))
* migrate settings to options validation ([5938930](https://github.com/pownas/blog.pownas.se/commit/5938930fd3d526630a064826e619446dff8acd9b))


### Felrättningar (Fixed)

* **analytics:** add Cloudflare analytics to production pages ([513dd2b](https://github.com/pownas/blog.pownas.se/commit/513dd2b11c9cce2ca0cfd8f58f821483f0e0fd96))
* **comments:** show Giscus load failure ([7b963bd](https://github.com/pownas/blog.pownas.se/commit/7b963bd6421b15a7081f69830ee0f54c13570e67))
* **deps:** sync ASP.NET assets lockfile ([821bd84](https://github.com/pownas/blog.pownas.se/commit/821bd84f1564250805d05914c0db815df70389ce))
* **deps:** synkronisera ASP.NET-assets i lockfilen ([bf1829f](https://github.com/pownas/blog.pownas.se/commit/bf1829f063eadc83abf079ded7996fdc6f44e03a))
* **feed:** preserve canonical feed URL ([9c12055](https://github.com/pownas/blog.pownas.se/commit/9c12055fea510419ff60c8604e021782ee00de8d))
* **giscus:** use correct repository ID ([f378ac6](https://github.com/pownas/blog.pownas.se/commit/f378ac609c0fcb70ce5e05541d229971081e3b9b))
* **giscus:** visa kommentarer på engelska inlägg ([162021f](https://github.com/pownas/blog.pownas.se/commit/162021f118d0b5a1040ccbb92da5ecc022180a17))
* **giscus:** visa kommentarer på engelska inlägg ([de67d9c](https://github.com/pownas/blog.pownas.se/commit/de67d9c1056bd881cc00e116cce9d74d48f98436))
* link footer version to changelog ([f332865](https://github.com/pownas/blog.pownas.se/commit/f3328655886c8cfee2a6a71d1baaca17fdf736e5))
* localize 404 pages and unify tag cards ([e048baf](https://github.com/pownas/blog.pownas.se/commit/e048baf5c9edcc15398902afa36fc83265907b68))
* **navigation:** improve language switching for archives ([2d0a915](https://github.com/pownas/blog.pownas.se/commit/2d0a915e795eb0630fd3c54964ac44a212341b13))
* **navigation:** localize main-site links ([2b18304](https://github.com/pownas/blog.pownas.se/commit/2b18304e5a2d09c3bb867ae4b46577fd6b692cc1))
* **pagination:** improve paginated home layouts ([6571872](https://github.com/pownas/blog.pownas.se/commit/657187253d56c6a2feaf9718a8213d9b3bf148ba))
* **pagination:** reorder next-page label and arrow ([13c8596](https://github.com/pownas/blog.pownas.se/commit/13c859653f74402722294a55de0e49a9fcdb75c0))
* **posts:** quote latest post tags ([6ece3a9](https://github.com/pownas/blog.pownas.se/commit/6ece3a9edfd271093db227f7d69bc09a8d8ff361))
* **posts:** quote latest post tags ([80c2c12](https://github.com/pownas/blog.pownas.se/commit/80c2c127083d8ca662717289b429bd0c112ddb85))
* **release:** localize changelog sections ([b9f7d2d](https://github.com/pownas/blog.pownas.se/commit/b9f7d2d8255d4cd6360046793abec3fa2c06220a))
* rename docs folder proj ([dd3aad1](https://github.com/pownas/blog.pownas.se/commit/dd3aad1a171b2158f1ff06653039e8bf83bdddc2))
* **seo:** add page-specific meta descriptions ([337500e](https://github.com/pownas/blog.pownas.se/commit/337500ecb12cb9a9e847f69ed68c48d1ee1b39a6))
* shorten asset cache-busting hashes ([e637a76](https://github.com/pownas/blog.pownas.se/commit/e637a765deea71e20bece1df70e8aae03e92394a))
* **structure:** remove unused Jekyll includes ([5107644](https://github.com/pownas/blog.pownas.se/commit/5107644572df9045ebec72682400244e2051575e))
* **structure:** ta bort oanvända Jekyll-fragment ([55e2a7f](https://github.com/pownas/blog.pownas.se/commit/55e2a7fcde3a6285cdce34c957725f58c7492a0e))
* **tags:** space labels on post pages ([1d02d0f](https://github.com/pownas/blog.pownas.se/commit/1d02d0ff3408f4e0727dc14a8746c4c0204347d2))
* **tests:** remove obsolete visual baselines ([ad0c89e](https://github.com/pownas/blog.pownas.se/commit/ad0c89e244af79a216eece22fa65041bd15b4bce))
* **theme:** localize navigation theme toggle labels ([a3f82b6](https://github.com/pownas/blog.pownas.se/commit/a3f82b6664358bbf1356fca46420b77339fe0823))
* **ui:** tighten top pagination spacing ([043667f](https://github.com/pownas/blog.pownas.se/commit/043667f79cf5a0017d684e39f3dd19c2efe5339e))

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
