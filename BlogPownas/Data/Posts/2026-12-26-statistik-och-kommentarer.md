---
title: "Statistik utan kakor och kommentarer via GitHub – så uppgraderade jag bloggen"
date: 2026-12-26
tags: ["github-pages", "cloudflare", "giscus", "webbstatistik", "blogg"]
description: "Hur jag kopplade upp min statiska blogg mot Cloudflare Web Analytics för integritetsvänlig statistik och Giscus för kommentarer via GitHub Discussions."
---

# Statistik utan kakor och kommentarer via GitHub

När man driver en statisk blogg på GitHub Pages finns det ingen egen databas eller backend som kan räkna sidvisningar eller spara kommentarer. Samtidigt ville jag undvika tunga tredjepartslösningar som kräver irriterande cookie-banners eller spårar besökare i onödan.

<!--more-->

Lösningen blev en kombination av två gratistjänster som passar perfekt för statiska sidor: **Cloudflare Web Analytics** för webbstatistik och **Giscus** för kommentarsfält. Här är en kort genomgång av hur jag satte upp det och en liten fallgrop att se upp för.

*(Du kan se själva ändringarna i koden här: [Commits på GitHub](https://github.com/pownas/blog.pownas.se/commits/main/))*

---

## 1. Integritetsvänlig statistik med Cloudflare Web Analytics

Målet med statistiken var enkelt: jag behöver ingen publik besöksräknare på själva blogginläggen, utan bara en egen vy för att se vilka inlägg som läses, varifrån trafiken kommer och hur ofta bloggen besöks.

Därför föll valet på **Cloudflare Web Analytics**:

* **Helt gratis** – och man behöver inte ens flytta sin domän eller DNS till Cloudflare.
* **Inga kakor (cookies)** – ingen spårning av personuppgifter, vilket innebär att ingen cookie-banner behövs.
* **Enkel installation** – bara ett litet `<script>`-block som läggs in i den globala HTML-mallen (före `</body>`), så att alla sidor och nya inlägg spåras automatiskt.

Datan dyker sedan upp direkt i Cloudflares gränssnitt uppdelat per URL, utan att belasta sidan eller irritera läsarna.

---

## 2. Kommentarer utan databas med Giscus

För att göra bloggen lite mer levande ville jag också ha ett kommentarsfält. **Giscus** är ett smidigt val för utvecklarbloggar eftersom det använder **GitHub Discussions** i bakgrunden. Det betyder att:

* Alla kommentarer lagras säkert i mitt eget GitHub-repository.
* Inga extra konton eller databaser behövs.
* Kommentarsfältet bäddas in i blogginläggen via en `<iframe>`.

### Fallgropen: "giscus.app nekade anslutning"

När jag väl skulle testa kommentarsfältet på den riktiga domänen möttes jag först av det klassiska felet **"giscus.app nekade anslutning"** (motsvarar *Refused to connect* / CSP `frame-ancestors`).

Orsaken var att jag använde en `giscus.json`-fil i roten på repot för att styra inställningarna, och då blockerar Giscus automatiskt alla domäner som inte uttryckligen står med i listan.

Lösningen var att se till att den exakta domänen (med `https://` och utan avslutande snedstreck) finns med under `origins`, samt att lägga till `originsRegex` för att lokal utveckling på `localhost` ska fortsätta fungera:

```json
{
  "origins": [
    "https://blog.pownas.se",
    "https://pownas.se"
  ],
  "originsRegex": [
    "http://localhost:[0-9]+"
  ]
}
```

Efter en push till GitHub och någon minuts väntan dök kommentarsfältet upp direkt som det skulle.

---

## Resultatet

Med bara några få rader konfiguration och ett litet skript har bloggen nu både webbstatistik och ett fungerande kommentarsfält – helt utan kakor, tunga beroenden eller egna servrar. Det håller sajten lika snabb och lättskött som tidigare, samtidigt som jag får bättre koll på vad som faktiskt läses och en enkel väg för besökare att höra av sig.
