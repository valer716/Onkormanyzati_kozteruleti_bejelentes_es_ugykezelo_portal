# Vázlat az előadáshoz

## Indítás
- Inditas.bat, leállítás q vagy Ctrl+C
- Tesztek.bat, előtte leállítani az oldalt
- belépések (jelszó mindhez: Sze!2026), a többi a README-ben

| Ki | E-mail |
|---|---|
| ügyintéző | erika.ugyintezo@portal.test |
| végrehajtó (Útfenntartás) | balint.utfenntartas@portal.test |
| vezető | bela.vezeto@portal.test |
| bejelentő | nem kell belépni |

## Mit mutatunk
1. bejelentés vendégként, kód felírása
2. követés a kóddal
3. ügyintéző: határidő, feladat kiosztása
4. végrehajtó: megjegyzés, fotó, kész
5. ügyintéző: lezárás
6. vezető: számok, térkép, export

## Felépítés

![felépítés](felepites.svg)

ASP.NET Core MVC, .NET 10, Entity Framework Core, SQL Server LocalDB, Identity, Bootstrap, Leaflet, Chart.js

- Program.cs: innen indul, beállítások, webszerver
- Controllers: a működés
- Models: adatosztályok, egy objektum egy sor a táblában
- Data: adatbázis, mintaadat
- Views: oldalak
- Areas/Identity: belépés, regisztráció
- wwwroot: stílus, képek, JavaScript, könyvtárak

Kérés útja: böngésző, controller, adatbázis, view. A controller kérésenként új, az adatbázist a konstruktorban kapja. A kéréseket külön szálak szolgálják ki, async/await miatt várakozás közben nem foglalják a szálat.

## Mi mit irányít
A cím mondja meg: /Controller/Művelet. A controller kéri le az adatot, a View jeleníti meg, a Views/Shared/_Layout.cshtml a közös keret.

| Oldal | Controller | View |
|---|---|---|
| főoldal | HomeController | Views/Home |
| beküldés, követés, ügyintézés | BejelentesekController | Views/Bejelentesek |
| munkafeladatok | MunkafeladatokController | Views/Munkafeladatok |
| vezetői kimutatás | VezetoiController | Views/Vezetoi |
| belépés, regisztráció | Identity oldalak | Areas/Identity |

- wwwroot: kész fájlok a böngészőnek (stílus, képek, JavaScript)
- bin, obj: a fordítás eredménye, magától készül, nincs feltöltve
- Data/Migrations: az adatbázis változásai időrendben
- MintaAdatok: mintaadatok.json és a kepek mappa (bj-sorszám_kép.jpg)
## Mi hol van
Mappa: OnkormanyzatiPortal/OnkormanyzatiPortal, a szám a sor.

| Mi | Hol |
|---|---|
| beküldés | Controllers/BejelentesekController.cs 35 |
| követőkód | uo. 108 |
| ügyintézői lista | uo. 161 |
| határidő | uo. 243 |
| adatok javítása | uo. 299 |
| kiosztás | uo. 440 |
| lezárás | uo. 512 |
| követés | uo. 579 |
| értékelés | uo. 622 |
| összevonás, téves, veszélyes | uo. 691 |
| végrehajtó | Controllers/MunkafeladatokController.cs 104 |
| kimutatás, export | Controllers/VezetoiController.cs 17, 182 |
| fotó ellenőrzése | Models/FotoFeltoltes.cs 8 |
| belépés | Areas/Identity/Pages/Account/Login.cshtml.cs 36 |
| adatbázis, szerepkörök | Program.cs 12, 60 |
| táblák | Data/ApplicationDbContext.cs 14 |
| térkép a beküldésnél | Views/Bejelentesek/Letrehozas.cshtml 93 |
| térkép, diagramok a vezetőnél | Views/Vezetoi/Index.cshtml 474, 357 |

## Diagramok a vezetői oldalon
Chart.js (JavaScript könyvtár, nem ASP.NET elem), a számokat a VezetoiController adja. Views/Vezetoi/Index.cshtml.

| Diagram | Típus | Sor |
|---|---|---|
| kategóriák: nyitott, lezárt, egyéb | oszlop | 357 |
| állapotok | gyűrű | 375 |
| érkezett bejelentések 12 hónapban | oszlop | 389 |

## Megoldások
- jogosultság: [Authorize(Roles = "...")] a controllereken, a bejelentő nem lát ügyintézői oldalt
- követőkód: 6 szám, nem kell fiók, csak állapot és határidő látszik
- napló: minden változás bekerül, ebből épül az idővonal
- Verzio mező: két ember ne írja felül egymást
- fotó: a fájl belsejét ellenőrizzük (tényleg JPEG vagy PNG), mert a .jpg végződést bármire rá lehet írni
- mintaadat: győri bejelentések, saját gyűjtő szkripttel (MintaAdatok/Generator), név és hozzászólás nélkül

## Tesztek
- Tesztek.bat kiírja egyenként
- OnkormanyzatiPortal.Tests mappa
- memóriában futó SQLite, a rendes adatbázist nem bántják