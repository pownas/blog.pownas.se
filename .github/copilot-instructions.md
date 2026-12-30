# Instruktioner för bidrag

- Skriv commitmeddelanden och pull request-rubriker enligt Conventional
  Commits: `type(scope): kort imperativ sammanfattning`. Skriv committypen med
  gemener, till exempel `feat`, `fix`, `docs`, `refactor`, `test`, `build`,
  `ci` eller `chore`. Scope är valfritt.
- Använd `feat` för bakåtkompatibel funktionalitet (`MINOR`), `fix` för
  bakåtkompatibla buggfixar (`PATCH`) och `!` eller en `BREAKING CHANGE:`-footer
  (avslutande metadata) för inkompatibla ändringar (`MAJOR`). Brytande ändringar
  har företräde.
  Dokumentation, tester och underhåll ger inte versionshöjning i sig.
  Fristående buggfixar kan samlas i en patchrelease.
- Håll rubriker korta och beskriv användarpåverkan i pull request-beskrivningen.
  Vid squash-merge är pull request-rubriken det kanoniska Conventional
  Commit-meddelandet.
- Uppdatera rotens `CHANGELOG.md` via Release Please-release-pull-requesten.
  Skriv användarsynliga ändringar enligt Keep a Changelog och granska
  genererade anteckningar. Placera brytande ändringar under `Changed`. Lägg
  inte till påståenden som saknar stöd i de granskade ändringarna.
- Bevara den publika URL-, feed- och publiceringskontrakten som beskrivs i
  [`docs/release-process.md`](../docs/release-process.md). Samordna
  inkompatibla ändringar och versionsgränsen för v2.0 med issue #55; ta inte
  med v2-migreringen i en v1.x-release.
- Skriv nya bloggposter på svenska i `BlogPownas/Data/Posts/`. Skapa inte en
  engelsk översättning automatiskt om den inte efterfrågas. När en engelsk
  översättning läggs till, skapa motsvarande Markdown-fil i
  `BlogPownas/Data/EnglishPosts/` med exakt samma `YYYY-MM-DD-<slug>.md`
  filnamn som originalet. Datum och slug kopplar ihop språkversionerna; lägg
  inte till ett separat JSON-register eller ändra den publika svenska URL:en.
  Om den engelska filen saknas visar språkväxlaren Google Translate som reserv.
