# Vázlat az előadáshoz

## Indítás
- Inditas.bat, leállítás q vagy Ctrl+C
- Tesztek.bat, előtte leállítani az oldalt
- belépések a README-ben

## Mit mutatunk
1. bejelentés vendégként, kód felírása
2. követés a kóddal
3. ügyintéző: határidő, feladat kiosztása
4. végrehajtó: megjegyzés, fotó, kész
5. ügyintéző: lezárás
6. vezető: számok, térkép, export

## Felépítés
ASP.NET Core MVC, .NET 10, Entity Framework Core, SQL Server LocalDB, Identity, Bootstrap, Leaflet, Chart.js

- Program.cs: innen indul, beállítások, webszerver
- Controllers: a működés
- Models: adatosztályok, egy objektum egy sor a táblában
- Data: adatbázis, mintaadat
- Views: oldalak
- Areas/Identity: belépés, regisztráció
- wwwroot: stílus, képek, JavaScript, könyvtárak

Kérés útja: böngésző, controller, adatbázis, view. A controller kérésenként új, az adatbázist a konstruktorban kapja. A kéréseket külön szálak szolgálják ki, async/await miatt várakozás közben nem foglalják a szálat.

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
| belépés | Areas/Identity/Pages/Account/Login.cshtml.cs 35 |
| adatbázis, szerepkörök | Program.cs 12, 60 |
| táblák | Data/ApplicationDbContext.cs 13 |
| térkép a beküldésnél | Views/Bejelentesek/Letrehozas.cshtml 92 |
| térkép, diagramok a vezetőnél | Views/Vezetoi/Index.cshtml 473, 356 |

## Ha kérdezik
- Jogosultság: [Authorize(Roles = "...")] a controllereken, a bejelentő nem lát ügyintézői oldalt
- Követőkód: 6 szám, nem kell hozzá fiók, csak állapotot és határidőt mutat
- Napló: minden változás bekerül, ebből épül az idővonal
- Verzio mező: két ember ne írja felül egymást
- Fotó: a fájl tartalmát nézzük, nem a kiterjesztést
- Tesztek: memóriában futó SQLite, a rendes adatbázist nem bántják
- Mintaadat: győri bejelentések, saját gyűjtő szkripttel (MintaAdatok/Generator), név és hozzászólás nélkül
