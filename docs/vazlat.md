# Vázlat

## Indítás
- Inditas.bat, leállítás: q vagy Ctrl+C
- Tesztek.bat, leállított oldalnál
- jelszó: Sze!2026

| Ki | E-mail |
|---|---|
| ügyintéző | erika.ugyintezo@portal.test |
| végrehajtó (Útfenntartás) | balint.utfenntartas@portal.test |
| vezető | bela.vezeto@portal.test |
| bejelentő | nincs belépés |

## Bemutatás
1. bejelentés vendégként, kód felírása
2. követés a kóddal
3. ügyintéző: határidő, kiosztás
4. végrehajtó: megjegyzés, fotó, kész
5. ügyintéző: lezárás
6. vezető: számok, térkép, export

## Felépítés

![felépítés](felepites.svg)

ASP.NET Core MVC, .NET 10, Entity Framework Core, SQL Server LocalDB, Identity, Bootstrap, Leaflet, Chart.js

## Mi hol van

| Téma | Fájl |
|---|---|
| **Indulás** | |
| indulás, szerepkörök, adatbázis-kapcsolat | Program.cs, appsettings.json |
| **Bejelentő** | |
| beküldés, követés, értékelés | Controllers/BejelentesekController.cs |
| űrlap és térkép | Views/Bejelentesek/Letrehozas.cshtml |
| követő oldal | Views/Bejelentesek/Kovetes.cshtml |
| fotó ellenőrzése | Models/FotoFeltoltes.cs |
| **Ügyintéző** | |
| lista, ellenőrzés, kiosztás, lezárás | Controllers/BejelentesekController.cs |
| oldalak | Views/Bejelentesek/Index.cshtml, Reszletek.cshtml |
| **Végrehajtó** | |
| feladatok, rögzítés | Controllers/MunkafeladatokController.cs |
| oldalak | Views/Munkafeladatok |
| **Vezető** | |
| számok, export | Controllers/VezetoiController.cs |
| diagramok, térkép | Views/Vezetoi/Index.cshtml |
| **Belépés** | |
| belépés, regisztráció | Areas/Identity/Pages/Account |
| **Adatok** | |
| adatosztályok | Models |
| táblák, kapcsolatok | Data/ApplicationDbContext.cs |
| adatbázis változásai | Data/Migrations |
| mintaadat betöltése | Data/MintaAdatBetoltes.cs |
| mintaadat, képek | MintaAdatok |
| **Egyéb** | |
| közös keret, menü | Views/Shared/_Layout.cshtml |
| stílus, JavaScript, könyvtárak | wwwroot |
| tesztek | OnkormanyzatiPortal.Tests |

## Diagramok (vezetői oldal, Chart.js)
- kategóriák: oszlop
- állapotok: gyűrű
- érkezett bejelentések 12 hónapban: oszlop

## Megoldások
- jogosultság: [Authorize(Roles = "...")]
- követőkód: 6 szám, fiók nélkül
- napló: minden változás, ebből az idővonal
- Verzio mező: párhuzamos módosítás ellen
- fotó: a fájl tartalma számít, nem a végződés
- mintaadat: győri bejelentések, saját gyűjtő szkript

## Tesztek
- memóriában futó SQLite, a rendes adatbázist nem érinti
