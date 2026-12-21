---
slug: avancerad-mjukvaruarkitektur-residuality
title: 'Avancerad mjukvaruarkitektur: Komplexitet, Residuality Theory och antifragila system'
date: '2026-11-28T00:00:00+00:00'
authorId: pownas
year: 2026
month: 11
day: 28
tags: ['arkitektur', 'konferens', 'systemutveckling', 'mjukvaruarkitektur', 'residuality-theory', 'antifragilitet', 'komplexitet', 'systemdesign']
summary: Reflektioner och lärdomar från tre intensiva dagar på kursen Advanced Software Architect med Barry O'Reilly och 20 arkitektkollegor.
---

Under tre intensiva dagar, den 25–27 november 2026, deltog jag i kursen **Advanced Software Architect** med Barry O’Reilly och 20 engagerade kollegor inom mjukvaruarkitektur.

Kursen utmanade flera traditionella föreställningar om hur vi designar och bygger mjukvarusystem. I stället för att försöka hitta den perfekta ritningen från början låg fokus på hur vi fattar hållbara arkitekturbeslut trots osäkerhet, tidspress och ständig förändring.

<!--more-->

## Från ingenjörsmässig visshet till komplexitet

Det traditionella *Engineering Paradigm* utgår ofta från att vi kan samla in fasta krav, dela upp problemet i mindre delar och steg för steg komma fram till en korrekt lösning. Det fungerar väl när problemet är förutsägbart. Men många moderna system utvecklas i miljöer där förutsättningarna ändras och orsak och verkan inte alltid går att förstå i förväg.

Kopplat till Cynefin-ramverket och Stacey-matrisen befinner sig mycket av dagens systemutveckling i det komplexa området. Där går det inte alltid att planera fram det rätta svaret. Vi behöver i stället prova oss fram, känna av vad som händer och anpassa oss – ofta beskrivet som *probe–sense–respond*.

Under kursen ställdes detta mot ett *Residuality Paradigm*:

| Dimension | Engineering Paradigm | Residuality Paradigm |
|---|---|---|
| Utgångspunkt | Visshet och fasta krav | Osäkerhet och förändring |
| Ideal | Perfekta abstraktioner | Överlevnad och anpassning över tid |
| Metod | Reduktionism och linjär problemlösning | Komplexitetslära, metaforer, narrativ och simulering |
| Mål | Att ha rätt i varje enskilt steg | Att utforma delar som håller även när omständigheterna ändras |

Det handlar inte om att ingenjörsmässighet saknar värde, utan om att komplettera den med ett synsätt som tar höjd för det vi ännu inte vet.

### Linjärt och lateralt tänkande

En annan viktig insikt var skillnaden mellan linjärt och lateralt tänkande:

- **Linjärt tänkande**, inspirerat av George Pólya och *How to Solve It*, är konkret och målinriktat. Det passar bra när vi behöver följa logiken steg för steg fram till ett tydligt svar.
- **Lateralt tänkande**, förknippat med Edward de Bono, handlar om att utforska alternativa perspektiv och ställa frågor som ”Tänk om …?”. Det hjälper oss att ifrågasätta antaganden och se fler möjliga lösningar.

Arkitekten behöver kunna använda båda. Vi kan utforska och experimentera i trygga testmiljöer innan vi bestämmer oss för en struktur – utan att kräva att varje tidigt antagande ska visa sig vara rätt.

## Från fragil till antifragil arkitektur

Med inspiration från Nassim Nicholas Talebs bokserie *Incerto* diskuterade vi hur system reagerar på påfrestningar och oväntade händelser:

1. **Fragilt – kaffekoppen:** går sönder vid en stöt.
2. **Robust – betongsuggan:** står emot en stöt, men förändras inte av den.
3. **Resilient – trädet:** kan skadas av en storm men återhämtar sig.
4. **Antifragilt – muskler eller immunförsvar:** blir starkare och bättre anpassat av lagom mycket stress och återkoppling.

För mjukvaruarkitektur räcker det alltså inte alltid att systemet står emot belastning eller återhämtar sig efter ett avbrott. Vi vill också skapa förutsättningar för att lära av störningar och förbättra systemet över tid. Det betyder inte att varje stress är nyttig, utan att vi kan utforma system och arbetssätt så att erfarenheter från förändringar omsätts i bättre förmåga.

## Residuality Theory: stressorer, attraktörer och rester

Kursens kärna var *Residuality Theory*. En rest (*residue*) kan beskrivas som en arkitektonisk beståndsdel som finns kvar och fortsätter bära systemet när det utsätts för stress, förändring och osäkerhet. Arbetet går ut på att förstå vilka delar som behöver överleva olika framtida lägen – och hur vi kan utforma dem utan att bygga en separat lösning för varje tänkbart scenario.

Metoden kan sammanfattas i tre steg:

### 1. Ta fram stressorer

I stället för att enbart utgå från vanliga funktionella krav identifierar vi konkreta scenarier som kan förändra verksamhetens förutsättningar. PESTLE hjälper oss att bredda perspektivet:

| Faktor | Exempel på stressorer |
|---|---|
| **Political – politiska** | Ändrade skatteregler, offentliga krav eller geopolitiska kriser |
| **Economic – ekonomiska** | Snabba ränteförändringar som påverkar kundernas efterfrågan |
| **Social – sociala** | Förändrade beteenden eller många kunder som loggar in samtidigt efter en nyhet |
| **Technological – teknologiska** | Nya cyberhot, plattformsbyte eller bortfall hos en extern leverantör |
| **Legal – juridiska** | Nya regler, exempelvis förändrade krav på dataskydd eller finansiell rapportering |
| **Environmental – miljömässiga** | Extremväder som påverkar datacenter eller elförsörjning |

Scenarierna kan också komma från affärsmodellen. En kraftig räntesänkning kan exempelvis leda till en stor ökning av kunder som vill omförhandla sina lån. Det kan vara en positiv affärshändelse men samtidigt skapa en teknisk belastning.

### 2. Identifiera attraktörer

En attraktor (*attractor*) är ett stabilt tillstånd eller ett återkommande beteendemönster som systemet hamnar i när det påverkas av en stressor. För varje scenario kan vi fråga:

- **Affärspåverkan:** Vilket affärsmål påverkas eller hotas?
- **Upptäckt:** Hur märker vi att stressorn har inträffat?
- **Verksamhetens reaktion:** Vad behöver verksamheten göra i det nya läget?

### 3. Utforma rester med hävstång

När vi jämför många stressorer kan vi leta efter återkommande behov. En frikopplad rest som hanterar en gemensam förändring kan då vara användbar i flera scenarier. Det är den hävstång som metoden söker: inte en särlösning per händelse, utan mindre beståndsdelar som kan bidra i flera olika lägen.

## Praktiskt exempel: bolånesystem och en incidensmatris

Under kursens labbar arbetade vi bland annat med ett bolåne- och kreditsystem. Ett scenario var ett nytt krav på att kunden med ett klick och sitt samtycke ska kunna dela verifierade låneuppgifter med en annan bank via ett standardiserat datakontrakt. Det var ett övningsscenario för att utforska arkitekturen, inte ett påstående om ett visst gällande lagkrav.

För att synliggöra hur olika förändringar kan påverka systemet kan vi göra en incidensmatris. Raderna är stressorer och kolumnerna systemkomponenter. En etta betyder i detta exempel att stressorn bedöms påverka komponenten; en nolla betyder att den inte gör det.

{.incidence-matrix}
| Stressor | Kundportal | Inloggning | Ansökningsmotor | Kreditupplysning | Delningstjänst | Databaslager | Bredd |
|---|---:|---:|---:|---:|---:|---:|---:|
| Ny version av MSSQL Server, den gamla tappar support | 0 | 0 | 1 | 0 | 0 | 1 | **2** |
| Kritisk sårbarhet i Windows Server kräver patchning eller Linux | 1 | 1 | 1 | 1 | 1 | 0 | **5** |
| NTLM behöver tas bort på grund av skärpta säkerhetskrav | 1 | 1 | 0 | 0 | 1 | 0 | **3** |
| Bootstrap behöver uppgraderas till en ny huvudversion | 1 | 0 | 0 | 0 | 0 | 0 | **1** |
| .NET eller Blazor får en inkompatibel ändring i en ny LTS-version | 1 | 1 | 1 | 1 | 1 | 0 | **5** |
| Ett centralt NuGet-paket överges | 0 | 0 | 1 | 0 | 1 | 0 | **2** |
| Nytt krav i övningsscenariot: kunden ska kunna dela data med andra banker | 1 | 1 | 0 | 0 | 1 | 1 | **4** |
| **Summa per komponent** | **5** | **4** | **3** | **2** | **5** | **2** | — |

Matrisen gör möjliga beroenden lättare att diskutera. Kundportalen och delningstjänsten träffas av flera av scenarierna, och en plattformsförändring påverkar många komponenter. Det är en signal att undersöka vidare – inte ett fullständigt mått på risk eller kritikalitet. Antalet träffar säger inte i sig hur sannolika eller allvarliga scenarierna är.

I övningen kunde vi sedan resonera om tänkbara rester:

1. **Isolerad identitets- och åtkomsthantering:** håll autentiseringslösningar och deras förändring bakom ett tydligt gränssnitt, så att ett byte inte sprider sig genom hela systemet.
2. **Plattformsoberoende tjänstekontrakt:** separera kärntjänster från specifika plattformar med stabila API:er. Asynkron fan-out kan vara ett alternativ när flera mottagare behöver samma data.
3. **Anti-Corruption Layer:** kapsla in externa paket och databasspecifik logik bakom egna gränssnitt för att minska beroenden till enskilda implementationer.

Vilka rester som är lämpliga beror på verksamheten och systemen. Matrisen är ett underlag för samtal och experiment, inte en automatisk ritning för lösningen.

## Fem fallgropar i stressoranalys

Under kursen diskuterade vi också vanliga misstag när man börjar arbeta med stressorer:

1. **Att fokusera för snävt.** Om vi bara listar scenarier vi redan tror är sannolika kan vi missa händelser som avslöjar viktiga beroenden.
2. **Att bara tänka teknik.** Serverfel och nätverksavbrott är relevanta, men förändringar i affärsmodell, marknad och regelverk kan påverka systemet minst lika mycket.
3. **Att avfärda kostnader för tidigt.** Innan vi vet hur flera scenarier hänger ihop kan en gemensam rest vara enklare än många separata lösningar.
4. **Att formulera stressorer för vagt.** ”Ny lagstiftning” är svårt att analysera. Ett konkret scenario ger bättre underlag för att diskutera påverkan.
5. **Att fastna i den egna bubblan.** Utan förståelse för verksamheten och dess omvärld blir stressorerna lätt irrelevanta.

## Mina viktigaste medskick

Tre dagar med Barry O’Reilly och 20 erfarna arkitektkollegor gav mig både teori och verktyg att använda i vardagen. Framför allt tar jag med mig tre saker:

- **Sluta jaga den perfekta ritningen.** Designa för förändring och osäkerhet i stället för att låsa systemet vid antaganden som kommer att åldras.
- **Använd stressorer som designverktyg.** Genom att undersöka både tekniska och affärsmässiga förändringar kan vi hitta beroenden innan de blir akuta.
- **Sök efter rester med hävstång.** Bra arkitektur handlar inte om att bygga mest, utan om att hitta hållbara beståndsdelar som hjälper systemet att anpassa sig.

För mig blev kursens tydligaste budskap att arkitektur inte är en färdig ritning. Det är en pågående förmåga att lära, välja och förändra när omvärlden inte följer planen.
