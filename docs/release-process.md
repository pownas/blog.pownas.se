# Releaseprocess

## Publikt kompatibilitetskontrakt

Bloggens publika kontrakt är den färdigrenderade webbplatsen, inte källkodens
mappstruktur eller byggverktyget. Bevara:

- Det kanoniska värdnamnet (`https://blog.pownas.se`) och svenska inläggslänkar
  i formatet `/:year/:month/:day/:slug/`. Taggsidor använder `/tag/:slug/`;
  äldre `/kategori/:slug/`-länkar fortsätter att fungera. Arkivet finns på
  `/alla-inlagg/`.
- De engelska sidorna på `/en/`, `/en/all-posts/`, `/en/tag/:slug/` och
  engelska inläggslänkar på `/en/:year/:month/:day/:slug/`. När en engelsk
  inläggsöversättning saknas leder reservlänken till Google Translate. En
  publicerad översättning kopplas till originalet med `translationId`; den
  svenska URL:en ändras inte.
- RSS-flödet på `/feed.xml`, paginering under `/sida/:num/` och fungerande
  länkar mellan inlägg, taggar och startsidan.
- Publicering av Markdown-inlägg och sidor enligt repots dokumenterade
  arbetsflöde, inklusive språkmetadata som används vid rendering.

Att flytta källfiler eller byta generator är inte i sig en brytande ändring,
om dessa resultat och publiceringsbeteendet förblir kompatibla. Ändringar av
URL:er, flödet eller publiceringskontraktet kräver en uttrycklig
kompatibilitetsgranskning; markera dem som brytande och reservera en
major-version.

## Historiska v1-gränser

Taggarna för v1-releaserna finns i Git-historiken. Tabellen dokumenterar de valda gränserna och skälen till dem; ändra eller flytta inte befintliga taggar.

| Version | Gränscommit | Motivering |
| --- | --- | --- |
| `v1.0.0` | [`c30e5c11cfdfab18676345d49bd5f80b2daec958`](https://github.com/pownas/blog.pownas.se/commit/c30e5c11cfdfab18676345d49bd5f80b2daec958), 2022-05-30 | Etablerar Jekyll Minima-layoutarnas grund. |
| `v1.1.0` | [`55179bbfb9972413148e04b51611cf3fa04910e0`](https://github.com/pownas/blog.pownas.se/commit/55179bbfb9972413148e04b51611cf3fa04910e0), 2025-06-14 | Inför kategoribaserad publicering, navigering och ny formgivning. Detta är en bakåtkompatibel funktionsrelease. |
| `v1.1.1` | [`9f08c130b4838c1cc173427e58e1a9129ae8b5f9`](https://github.com/pownas/blog.pownas.se/commit/9f08c130b4838c1cc173427e58e1a9129ae8b5f9), 2025-06-24 | Samlar en meningsfull leverans av förbättringar för paginering och tema. Flera fristående ändringar sammanförs i en patchrelease i stället för att få varsin tagg. |
| `v1.2.0` | [`042d3b3564b99aa69e1d7359bae3772de5a84a26`](https://github.com/pownas/blog.pownas.se/commit/042d3b3564b99aa69e1d7359bae3772de5a84a26), 2026-12-14 | Samlar den färdiga webbplatsen före v2.0, inklusive sid-/layoutarbetet ([`c0485a9`](https://github.com/pownas/blog.pownas.se/commit/c0485a920980017fdc6daa2143c3e7d45d129cc4), 2026-04-30), flytten av källfiler ([`1105f53`](https://github.com/pownas/blog.pownas.se/commit/1105f538e2212511df2d81f632a7f677a79cb518), 2026-05-10), responsiv navigering ([`c302e4c`](https://github.com/pownas/blog.pownas.se/commit/c302e4c312cf50baa0092b6337004110200fd3f6), 2026-06-28) och senare förbättringar av inlägg. Käll-/byggstrukturen ändrades, men kompatibilitetsgränsen är det publika kontraktet ovan. |

`v1.2.0` är den sista valda v1-gränsen före migreringen. Migreringen slutfördes senare i v2.0.0; den publika URL-, feed- och publiceringskompatibiliteten beskrivs ovan.

## Kommande releaser

Release Please körs när ändringar skickas till `main` och skapar eller uppdaterar en release-pull-request utifrån Conventional Commits. Release-pull-requesten är granskningssteget: när den mergas uppdateras `CHANGELOG.md`, versionsmanifestet och `version.txt`, och en SemVer-tagg och GitHub Release publiceras. Håll `.release-please-manifest.json` och `version.txt` synkroniserade.

Bygget läser `version.txt` och bäddar in värdet som webbappens version. Sidfoten visar den versionen på varje sida och länkar till motsvarande GitHub-release.

Standardstrategin för versionshantering mappar `feat` till MINOR, `fix` till
PATCH och `!` eller en `BREAKING CHANGE:`-footer till MAJOR. En brytande
ändring går före den vanliga typen. `docs`, `chore`, `test`, `build`, `ci` och
liknande underhållstyper ger ingen versionshöjning, om inte den granskade
ändringen påverkar det dokumenterade publika kontraktet. Samla vanliga,
fristående buggfixar i en patchrelease i stället för att tagga varje fix.

För v2.0.3 har patchnumret valts uttryckligen trots att de bakåtkompatibla tilläggen annars skulle ge en minorhöjning. Det är ett engångsundantag; den vanliga SemVer-mappningen gäller för kommande releaser.

Håll commit- och pull request-rubriker korta, till exempel
`feat(nav): add responsive category menu`. Vid squash-merge är rubriken den
kanoniska releasesignalen. Beskriv användarpåverkan i pull
request-beskrivningen. Arbetsflödet för Conventional Commit-rubriker granskar
rubriken före merge.

Granska genererade release notes mot de ändringar som faktiskt har mergats. Samla användarsynliga ändringar under Keep a Changelog 1.1.0-rubrikerna (`Added`, `Changed`, `Deprecated`, `Removed`, `Fixed`, `Security`); beskriv brytande ändringar under `Changed`. Dölj poster som bara gäller underhåll. Lägg aldrig till påståenden utan stöd, och granska varje release-pull-request före merge.
