# Playwright-tester för blog.pownas.se

Både C#/MSTest-sviten och den befintliga TypeScript-sviten finns kvar. C#-tester körs mot Bevel-applikationen i `BlogPownas/` om inget annat anges.

## Installera och köra C#-tester lokalt på Windows

Förutsättningar:

- .NET 11 SDK (installera via Visual Studio Installer eller Microsofts .NET-installationssida).
- PowerShell 7 (`pwsh`) för Playwrights webbläsarinstallation.
- Chromium installeras separat enligt stegen nedan. Node.js/npm behövs inte för C#-sviten.

Öppna PowerShell 7 i repositoryts rotmapp och kör:

```powershell
dotnet --version
dotnet build .\tests\BlogPownas.PlaywrightTests\BlogPownas.PlaywrightTests.csproj
pwsh .\tests\BlogPownas.PlaywrightTests\bin\Debug\net11.0\playwright.ps1 install chromium
dotnet test .\tests\BlogPownas.PlaywrightTests\BlogPownas.PlaywrightTests.csproj
```

Installera Chromium igen om Playwright-paketets version ändras. Testsviten startar den byggda webbappen på en ledig lokal port och stänger den när testerna är klara.

För att köra mot en redan startad eller publicerad webbplats kan `BLOG_BASE_URL` anges; då startas ingen lokal app:

```powershell
$env:BLOG_BASE_URL = "https://blog.pownas.se"
dotnet test .\tests\BlogPownas.PlaywrightTests\BlogPownas.PlaywrightTests.csproj
Remove-Item Env:BLOG_BASE_URL
```

GitHub Actions-flödet i `.github/workflows/pages.yml` bygger test- och webbprojekten i Release, installerar Chromium och kör MSTest innan den statiska webbplatsen exporteras. Ett testfel stoppar export och deployment.

De visuella C#-tester kontrollerar att startsida, taggsida, inlägg och paginering fungerar på desktop, surfplatta och mobil i båda temana, utan horisontellt spill eller vertikal logotyp. De jämför inte längre pixlar med TypeScript-svittens PNG-filer: dessa referensbilder avser den äldre Jekyll-designen och motsvarar inte den nya Bevel-designen.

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
