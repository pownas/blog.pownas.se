# Releaseprocess

## Publikt kompatibilitetskontrakt

Bloggens publika kontrakt är den färdigrenderade webbplatsen, inte källkodens
mappstruktur eller byggverktyget. Bevara:

- Det kanoniska värdnamnet (`https://blog.pownas.se`), inläggens permanenta
  länkar i formatet `/:year/:month/:day/:title/`, kategorilänkar under
  `/kategori/` och publicerade sidor som `/alla-inlagg/`.
- Atom-flödet på `/feed.xml`, paginering under `/sida/:num/` och fungerande
  länkar mellan inlägg, kategorier och startsidan.
- Publicering av Markdown-inlägg och sidor enligt repots dokumenterade
  arbetsflöde, inklusive metadata som används vid rendering.

Att flytta källfiler eller byta generator är inte i sig en brytande ändring,
om dessa resultat och publiceringsbeteendet förblir kompatibla. Ändringar av
URL:er, flödet eller publiceringskontraktet kräver en uttrycklig
kompatibilitetsgranskning; markera dem som brytande och reservera en
major-version.

## Historiska v1-gränser

Repot har för närvarande inga Git-taggar eller GitHub Releases. Tabellen visar
föreslagna mål för annoterade taggar och motsvarande sammanfattningar i
ändringsloggen. Datumen är datumen för de valda gränscommitsen. Skapa taggar
och GitHub Releases först efter att mål och release notes har granskats; flytta
aldrig en befintlig tagg.

| Version | Gränscommit | Motivering |
| --- | --- | --- |
| `v1.0.0` | [`c30e5c11cfdfab18676345d49bd5f80b2daec958`](https://github.com/pownas/blog.pownas.se/commit/c30e5c11cfdfab18676345d49bd5f80b2daec958), 2022-05-30 | Etablerar Jekyll Minima-layoutarnas grund. |
| `v1.1.0` | [`55179bbfb9972413148e04b51611cf3fa04910e0`](https://github.com/pownas/blog.pownas.se/commit/55179bbfb9972413148e04b51611cf3fa04910e0), 2025-06-14 | Inför kategoribaserad publicering, navigering och ny formgivning. Detta är en bakåtkompatibel funktionsrelease. |
| `v1.1.1` | [`9f08c130b4838c1cc173427e58e1a9129ae8b5f9`](https://github.com/pownas/blog.pownas.se/commit/9f08c130b4838c1cc173427e58e1a9129ae8b5f9), 2025-06-24 | Samlar en meningsfull leverans av förbättringar för paginering och tema. Flera fristående ändringar sammanförs i en patchrelease i stället för att få varsin tagg. |
| `v1.2.0` | [`042d3b3564b99aa69e1d7359bae3772de5a84a26`](https://github.com/pownas/blog.pownas.se/commit/042d3b3564b99aa69e1d7359bae3772de5a84a26), 2026-12-14 | Samlar den färdiga webbplatsen före v2.0, inklusive sid-/layoutarbetet ([`c0485a9`](https://github.com/pownas/blog.pownas.se/commit/c0485a920980017fdc6daa2143c3e7d45d129cc4), 2026-04-30), flytten av källfiler ([`1105f53`](https://github.com/pownas/blog.pownas.se/commit/1105f538e2212511df2d81f632a7f677a79cb518), 2026-05-10), responsiv navigering ([`c302e4c`](https://github.com/pownas/blog.pownas.se/commit/c302e4c312cf50baa0092b6337004110200fd3f6), 2026-06-28) och senare förbättringar av inlägg. Käll-/byggstrukturen ändrades, men kompatibilitetsgränsen är det publika kontraktet ovan. |

`v1.2.0` baseras på den senast granskade `master`-committen före migreringen,
inte enbart på navigeringsmilstolpen. Den pågående Bevel/.NET-migreringen i
issue #55 och PR #56 ingår inte; dess versionsgräns ska beslutas separat efter
granskning av migreringen. Slå inte samman migreringen till `main` innan
arbetet med releasehistoriken är klart.

## Kommande releaser

Release Please körs när ändringar skickas till `main` och skapar eller
uppdaterar en release-pull-request utifrån Conventional Commits.
Release-pull-requesten är granskningssteget: när den mergas uppdateras
`CHANGELOG.md`, SemVer-taggen skapas och en GitHub Release publiceras.
Manifestet och `version.txt` anger nu `1.3.0`. `bootstrap-sha` pekar på
`master` före migreringen, så första körningen återskapar inte en historisk
v1-release. Den förberedda funktionsreleasen är `v1.3.0`; samlade buggfixar
kan först ge en patchrelease, till exempel `v1.3.x`.

Bygget läser `version.txt` och bäddar in värdet som webbappens version.
Sidfoten visar den versionen på varje sida, så den publicerade webbplatsen
anger vilken release den bygger på.

Standardstrategin för versionshantering mappar `feat` till MINOR, `fix` till
PATCH och `!` eller en `BREAKING CHANGE:`-footer till MAJOR. En brytande
ändring går före den vanliga typen. `docs`, `chore`, `test`, `build`, `ci` och
liknande underhållstyper ger ingen versionshöjning, om inte den granskade
ändringen påverkar det dokumenterade publika kontraktet. Samla vanliga,
fristående buggfixar i en patchrelease i stället för att tagga varje fix.

Håll commit- och pull request-rubriker korta, till exempel
`feat(nav): add responsive category menu`. Vid squash-merge är rubriken den
kanoniska releasesignalen. Beskriv användarpåverkan i pull
request-beskrivningen. Arbetsflödet för Conventional Commit-rubriker granskar
rubriken före merge.

Granska genererade release notes mot de mergade ändringarna. Samla
användarsynliga ändringar under Keep a Changelog 1.1.0-rubrikerna (`Added`,
`Changed`, `Deprecated`, `Removed`, `Fixed`, `Security`); beskriv brytande
ändringar under `Changed`. Dölj poster som bara gäller underhåll. Lägg aldrig
till påståenden utan stöd eller låt AI hitta på innehåll till release notes.
Release-arbetsflödet har inte körts som del av den här ändringen, så granska
den första release-pull-requesten innan den mergas.
