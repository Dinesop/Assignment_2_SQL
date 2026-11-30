# Tekniska krav
Du ska använda EF Core Code First. 
 - [x] Skapa en entitetsklass WeatherDataPoint med fält för (Lektion 5): 
	 - [x] Id
	 - [x] StationName 
	 - [x] Timestamp
	 - [x] Temperature
	 - [x] Humidity 
	 - [x] DataSource (t.ex. "CSV-File", "JSON-File" eller "API"). • 
 - [x] Databasen ska sättas upp och versionshanteras med EF Core Migrations (Lektion 5). 
 - [x] Alla migrationsfiler ska ligga med i ditt GitHub-repository (Lektion 5). 
 - [x] Anslutningssträngen (Connection String) ska ligga i appsettings.json (Lektion 7).
 - [x] Applikationen ska kunna läsa in extern mätdata från två olika källor:
	 - [x] **Du får en fil med 200 rader mätdata. (Lektion 6 - VehicleImporter.cs specifikt)** 
	       Filen simulerar en billig dataloggare och 7 % av raderna är korrupta (felaktiga datum, text istället för siffror, kommatecken som decimalseparator, saknade fält eller extrema mätfel). 
		- [x] Din kod måste validera varje rad defensivt med TryParse och rimlighetskontroller. 
		- [x] Korrupta rader ska förkastas och loggas som fel – applikationen får inte krascha.
		- [x] Krav på Fel-loggning (G & VG): Varje gång programmet stöter på en rad i filen som förkastas på grund av valideringsfel, ska den råa textraden dumpas till en lokal textfil som heter bad_data.log. Tips: Om filen redan finns när importen startar ska den rensas/skrivas över så att endast den senaste importens fel loggas.
	- [x] **Du ska hämta aktuell väderdata via HTTP. (Lektion 6)** 
	      API-Leverantör: Vi använder den öppna vädertjänsten Open-Meteo (hemsida: open-meteo.com). Tjänsten är helt gratis och kräver ingen APInyckel.
	      Fungerande API-länk (Göteborg): https://api.openmeteo.com/v1/forecast?latitude=57.6832&longitude=11.9511&hourly=temperature_2m,relative_humidity_2m 
	      Dokumentation: Fullständig parameterbeskrivning finns att läsa på openmeteo.com/en/docs. 
	      Hantering av API-svar: API:et returnerar ett JSON-objekt. Du ska navigera in i svaret, hämta aktuella värden och spara dem i din databas.
	      Ops-krav: API-anropet måste ligga i en try-catch som hanterar eventuella nätverksfel (t.ex. om servern är nere eller internet saknas) utan att applikationen dör.
- [x] **Förhindra dubbletter (Dev): (Lektion 6 - VehicleImporter.cs specifikt)** 
      Innan en datapunkt sparas till databasen (oavsett om den kommer från fil eller API) måste ditt program kontrollera om en mätning för exakt samma StationName och Timestamp redan existerar. Om den finns ska den inte sparas igen.
- [x] **Applikationen är en konsolapplikation: (Spectre Console)**
      För att få ett professionellt och lätthanterligt gränssnitt ska du installera och använda NuGet-paketet Spectre.Console.
- [x] **Interaktiv meny: (Spectre Console)** 
      När programmet startar ska användaren mötas av en interaktiv meny (förslagsvis SelectionPrompt från Spectre.Console) med följande val:
	- [x] Importera historisk data från fil: Läser in filen, validerar datan, hoppar över dubbletter och sparar i databasen. Visar en sammanfattning: "X rader importerade, Y rader förkastade på grund av fel".
	- [x] Hämta live-data från API: Gör ett live-anrop till Open-Meteo, sparar mätningen och skriver ut resultatet på skärmen.
	- [x] Visa väderstatistik (Filtrering/Sökning): Programmet ska presentera sparad data i en snygg Table från Spectre.Console utifrån användarens val: 
		- [x] • Visa en lista över alla unika mätstationer som finns lagrade. 
		- [x] • Låta användaren välja en mätstation och visa alla dess mätningar sorterade efter tidstämpel. 
		- [x] • Visa mätstationens högsta, lägsta och genomsnittliga temperatur (Tips: Använd LINQ-metoder som .Max(), .Min(), .Average()).
	- [x] Avsluta
## För G
För att erhålla betyget Godkänt ska du uppfylla samtliga tekniska grundkrav i instruktionen med hjälp av en fungerande, synkron kodstruktur (det vill säga vanliga metoder utan krav på async/await). Det innebär att du har visat grundläggande färdigheter och kunskaper inom följande områden:
 - [x] **Entity Framework Core (Lektion 5):** Applikationen använder EF Core Code First med en fungerande DbContext och tillhörande modell.
 - [x] **Migrations (Lektion 5):** Projektet innehåller en Migrations/-mapp, vilket bevisar att databasscheman har genererats via EF Core-verktyg.
 - [x] **Robust filinläsning (CSV eller JSON) (Lektion 6):** Applikationen kan läsa in den medföljande datafilen. Koden använder defensiva fältkontroller (TryParse) så jag att uppenbart korrupta rader hoppas över och loggas utan att hela applikationen kraschar.
 - [x] **Felloggning (Lektion 6):** Applikationen skapar en bad_data.log efter körning som innehåller exakt 14 rader. Detta visar att alla trasiga rader har fångats upp och hanterats.
 - [x] **API-integration (Lektion 6 & 7):** Programmet gör ett lyckat anrop till Open-Meteo API med hjälp av HttpClient och sparar mätdata i databasen.
 - [x] **Felhantering (Ops) (Lektion 7):** API-anropet och filinläsningen är inkapslade i try-catchblock så att programmet varnar användaren istället för att krascha vid externa fel (t.ex. vid nätverksproblem).
 - [x] **Dubbletthantering (Lektion 6):** Koden kontrollerar mot databasen innan den sparar, så att exakt samma mätstation med samma tidstämpel inte lagras flera gånger.
 - [x] **Användargränssnitt (Spectre Console):** Applikationen har en fungerande meny i konsolen där användaren kan navigera mellan funktionerna.
 - [x] **Konfiguration (Lektion 7):** Anslutningssträngen ligger i appsettings.json och hårdkodas inte som en ren textsträng i C#-klasserna.
## För VG
För att erhålla betyget Väl Godkänt ska du uppfylla samtliga krav för Godkänt, samt uppvisa en djupare arkitektonisk förståelse för prestanda, dataintegritet, asynkron utveckling samt molndriftsättning (Ops):
 - [x] **Molnbaserad Databashantering (Ops/Sec) (Lektion 7?):** Applikationen ska ha konfigurerats för att kunna köras mot en riktig molndatabas (t.ex. Azure SQL Database). I ditt GitHub-repository ska det framgå att du har förberett applikationen för produktion genom att tillhandahålla en fungerande anslutningssträng till molnet i din konfiguration (t.ex. i en separat appsettings.Production.json eller kommentar). Din tabellstruktur ska framgångsrikt ha migrerats upp till molnet via EF Core. Observera dock att endast databasen behöver ligga i molnet. Inte applikationen. (Det är svårt att köra konsolapplikationer på Azure.) Det enda som behöver justeras i applikationen är anslutningssträngen.
 - [x] **Felloggning (Lektion 6):** Applikationen skapar en bad_data.log som innehåller exakt 9 rader. Detta bevisar att koden framgångsrikt har lyckats tvätta och rädda de 5 rader som innehöll kommatecken istället för punkt.
 - [x] **Asynkron trådhantering (Dev/Ops) (Lektion 7?):** Koden använder asynkron programmering genomgående med async och await för all I/O- och databashantering (t.ex. ReadLinesAsync(), GetAsync(), AddAsync() och SaveChangesAsync()). Detta är ett krav för VG eftersom latensen (fördröjningen) blir betydligt högre när applikationen pratar med en databas i molnet än när den körs lokalt.
 - [x] **Avancerad datavalidering & Rimlighetskontroll (Sec) (Lektion 6):** Utöver att bara stoppa formateringsfel, hanterar koden mer subtila fel i datafilen: 
	 - [x] Den hanterar och korrigerar regionala skillnader i talformat (ersätter kommatecken med punkt så att parsing till decimaltal blir korrekt).
	 - [x] Den utför logiska rimlighetskontroller (t.ex. att temperaturer som 999.9 förkastas som ett felaktigt sensorvärde).
	 - [x] Den kontrollerar fält som inte får vara tomma (såsom StationName) innan data skickas till databasen, vilket skyddar mot databasfel (DbUpdateException).
- [x] **Professionellt gränssnitt med Spectre.Console (Spectre Console):** Det interaktiva gränssnittet är välpolerat. Menyn styrs helt med piltangenterna via Spectre.Consoles SelectionPrompt. All data och statistik (Max, Min, Medel) presenteras i en snygg, formaterad Table från Spectre.Console med tydliga kolumner, färger och ramar.
- [x] **Struktur och Separation of Concerns (Lektion 6):** Koden är inte skriven som ett enda långt skript i Main-metoden. Logiken för databasåtkomst, filhantering och API-anrop är prydligt uppdelad i egna metoder eller klasser.
- [x] **Skärmdump (Lektion 7?)** i din README.md som visar att dina tabeller ligger uppe och har migrerats till din molndatabas (t.ex. en bild inifrån Visual Studios SQL Server Object Explorer eller molnportalen)