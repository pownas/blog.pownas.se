# Playwright-tester för blog.pownas.se

Både den nya C#/MSTest-sviten och den befintliga TypeScript-sviten finns kvar tills de har jämförts och verifierats mot varandra. Tester körs mot Bevel-applikationen i `BlogPownas/` om inget annat anges.

## C# / MSTest

Förutsättningar: .NET 11 SDK och PowerShell 7.

Bygg projektet och installera Chromium en gång:

```powershell
dotnet build .\tests\BlogPownas.PlaywrightTests\BlogPownas.PlaywrightTests.csproj
pwsh .\tests\BlogPownas.PlaywrightTests\bin\Debug\net11.0\playwright.ps1 install chromium
```

Kör alla MSTest Playwright-tester:

```powershell
dotnet test .\tests\BlogPownas.PlaywrightTests\BlogPownas.PlaywrightTests.csproj
```

Sviten startar webbappen på en ledig lokal port och stänger den efter testkörningen. För att köra mot en redan startad eller publicerad webbplats kan `BLOG_BASE_URL` anges; då startas ingen lokal app:

```powershell
$env:BLOG_BASE_URL = "https://blog.pownas.se"
dotnet test .\tests\BlogPownas.PlaywrightTests\BlogPownas.PlaywrightTests.csproj
Remove-Item Env:BLOG_BASE_URL
```

De visuella C#-tester jämför desktop-, surfplatte- och mobilbilder i båda temana mot samma referensbilder som TypeScript-sviten. Behåll TypeScript-sviten och referensbilderna tills resultatet har granskats.

## Befintlig TypeScript-svit (behålls tills vidare)

Förutsättningar: Node.js och npm.

```bash
npm install
npx playwright install
npm test
```

Den befintliga konfigurationen startar `BlogPownas/BlogPownas.csproj` på `http://localhost:4000`. För produktionskontroll:

```bash
npm run test:prod
```

Visuella referensbilder för TypeScript-sviten uppdateras vid avsiktliga designändringar med `npx playwright test --update-snapshots`.
