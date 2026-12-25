# Ändringslogg

Alla viktiga ändringar i blog.pownas.se dokumenteras här. Historiken från den
tidigare ändringsloggen har grupperats efter release och sammanförts med senare
förändringar. Releasegränser och motiveringar finns i
[`docs/release-process.md`](docs/release-process.md).

## [Unreleased]

## [1.3.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.3.0) - 2026-12-24 — Statistik via Cloudflare och Giscus-kommentarer

### Added
- Giscus-kommentarer på bloggposter, kopplade till respektive posts kanoniska URL.
- Cloudflare Web Analytics på publicerade sidor när en token är konfigurerad.

## [1.2.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.2.0) - 2026-12-14 — Stöd för Mermaid-diagram, rubriklänkar och innehållsförteckning i bloggposter

### Added
- Stöd för Mermaid-diagram, rubriklänkar och innehållsförteckning i
  bloggposter.
- Responsiv navigering och temakontroller byggdes om; senare förbättringar
  förfinade mobilmenyn och dess tillgänglighet.
- Tabeller i bloggposter kan rullas horisontellt på smala skärmar.

### Changed
- Sidor och layout förbättrades, bland annat genom att sidor flyttades till
  `_pages`.
- Källfiler flyttades till `src/`; Jekylls byggflöde, Docker och Compose
  uppdaterades för den nya källmappen.
- Startsida, navigering, kategorivyer och inläggskort har fått fortsatta
  användbarhets- och layoutförbättringar.

### Fixed
- Förbättrad layout för sidan med alla inlägg och storleken på inläggskort på
  mobila enheter.

## [1.1.1](https://github.com/pownas/blog.pownas.se/releases/tag/v1.1.1) - 2025-06-24 — Förbättrad paginering och ökad tillgänglighet genom bättre tangentbordsstöd, fokushantering och färgkontrast

### Added
- Pagineringen fick tydliga föregående-/nästa-knappar, sidnummer och
  ellipser samt responsiv utformning och ARIA-stöd.
- Kodblock och syntaxmarkering fick särskilda stilar för ljust och mörkt tema.
- Temaväxlaren fick sol-/mån-ikoner, tooltip och visuell återkoppling.
- Temat följer systemets inställning för mörkt läge när inget sparat val finns.
- Mobilnavigeringen fick tangentbordsstöd, Escape-stängning, tydligare
  expanderade tillstånd och förbättrad fokushantering.
- Interaktiva element fick tydligare fokusmarkeringar och förbättrad
  färgkontrast.

### Changed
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

### Fixed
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

### Added
- Bloggplattformen byggdes om med kategorisering av inlägg, kategorisidor,
  kategorilista på startsidan och kategori-taggar på inlägg.
- En sida med alla inlägg, förbättrad startsida och navigering med menyer för
  kategorier och senaste inlägg tillkom.
- Publiceringsguide och instruktioner för att lägga till inlägg och kategorier
  dokumenterades.
- Stöd för ljust och mörkt tema med en växlingsknapp tillkom.
- Bloggen använder Jekyll med Minima som grund och anpassade layouter för
  kategorier och inlägg.

### Changed
- Layouter, header, footer, konfiguration och Gemfile anpassades för
  kategoribaserad publicering.
- Inlägg kan kopplas till flera kategorier genom kommaseparerade värden i
  front matter, till exempel `category: "HTML-Code,JavaScript-Code"`.
- Startsidan visar de senaste inläggen och en förbättrad inläggslista.
- Navigeringen anpassades för mobil och dator med dropdown-menyer.
- Dokumentationen för lokal utveckling, publicering och kategorier förbättrades.

### Fixed
- Pagineringen använder en startsida som fungerar med Jekylls
  `jekyll-paginate`-plugin.
- Kategorifiler skapades för kategorier som redan användes i inläggen.
- Layout och länkar för inlägg, kategorier och startsida korrigerades.

## [1.0.1](https://github.com/pownas/blog.pownas.se/releases/tag/v1.0.1) — Nya bloggposter

### Added
- Nya bloggposter.

## [1.0.0](https://github.com/pownas/blog.pownas.se/releases/tag/v1.0.0) - 2022-05-30 — Major release v1.0: Jekyll Minima-baserade layouter för startsida, sidor och inlägg

### Added
- Jekyll Minima-baserade layouter för startsida, sidor, inlägg och
  standardlayout.

## [0.0.4](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.4) — Lade till Jekyll Minima-temat

### Added
- Jekyll Minima-temat lades till.

## [0.0.3](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.3) — Skapade YouTube-kanalen

### Added
- YouTube-kanalen skapades.

## [0.0.2](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.2) — Andra release med förbättringar

### Added
- Förbättringar inför den andra releasen.

## [0.0.1](https://github.com/pownas/blog.pownas.se/releases/tag/v0.0.1) — Skapade bloggen

### Added
- Bloggen skapades.
