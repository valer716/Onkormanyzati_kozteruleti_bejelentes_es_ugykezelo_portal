# A feladat és az állapota

A 9. feladat: Önkormányzati közterületi bejelentés- és ügykezelő portál. Az eredeti szöveg képként: [feladat.png](feladat.png).

Jelölések: **KÉSZ**, **RÉSZBEN**, **HIÁNYZIK**, **NEM KÖTELEZŐ** (a szöveg csak lehetőségként említi).

## Elvárt működés

| Követelmény | Állapot |
|---|---|
| A lakos térképi hely, kategória, leírás és fénykép megadásával küld bejelentést, akár regisztráció nélkül | **KÉSZ** |
| Az ügyintéző ellenőrzi, pontosítja, összevonja a hasonló eseteket, felelős szervezethez irányítja, határidőt állít | **KÉSZ** (az ügyintéző a lezárásig javíthatja az adatokat és a kategóriát, az összevonáshoz listából választ) |
| A végrehajtó munkafeladatot kap, helyszíni megjegyzést és előtte-utána fényképet tölt fel | **KÉSZ** |
| A lezárást az ügyintéző ellenőrzi, a bejelentő visszajelzést adhat, személyes adata nem jelenik meg a nyilvános nézetben | **KÉSZ** (értékelés, a követés oldal csak állapotot és határidőt mutat) |
| Téves, hatáskörön kívüli, veszélyes és tömegesen jelzett ügyek kezelése, minden lényeges állapotváltozás naplózása | **KÉSZ** |

## Adatok és integráció

| Követelmény | Állapot |
|---|---|
| Tárolás: bejelentések, helyek, kategóriák, csatolmányok, szervezetek, feladatok, határidők, státusztörténet, visszajelzések | **KÉSZ** |
| Térképen megjelenő ügyek | **KÉSZ** |
| Geokódoló vagy térképi API a koordinátából képzett címhez | **NEM KÖTELEZŐ**, nincs meg |
| Anonimizált JSON-adatcsere külső városüzemeltetési rendszer felé | **NEM KÖTELEZŐ**, az összesített export megvan, a teljes bejelentés-export nincs |

## Riportok és bővítések

| Követelmény | Állapot |
|---|---|
| Térképes és táblázatos vezetői nézet a nyitott ügyekről | **KÉSZ** (szűrhető, csoportosított térkép, időszak szerinti szűrés, ügyelőnézet) |
| Átlagos megoldási idő | **KÉSZ** |
| Határidő-túllépés | **KÉSZ** |
| Kategóriánkénti gyakoriság | **KÉSZ** |
| Területi sűrűség | **KÉSZ** (sűrűségtérkép a vezetői oldalon) |
| Bejelentés több részfeladatból, csak mindegyik után zárható | **KÉSZ** |
| Bővítések (duplikációgyanú, körzetfelelős értesítés, nyilvános adatportál, elégedettségi mutató) | **NEM KÖTELEZŐ**, nincsenek meg |

## Projektminimum

| Követelmény | Állapot |
|---|---|
| Áttekinthető, reszponzív felület | **RÉSZBEN** (telefonos és tabletes ellenőrzés hátra van) |
| Legalább három szerepkör, többlépéses folyamat, keresés, szűrés, adatvalidáció, vezetői kimutatás | **KÉSZ** |
| Mintaadatok | **KÉSZ** |
| Dokumentált tesztesetek | **RÉSZBEN** (az automata tesztek lefutottak, a kézi tesztek T26, T27 és T28 még nincsenek futtatva) |
| Adatmodell, szerepkör- és jogosultsági mátrix | **KÉSZ** |
| Legalább egy import, export vagy külső API | **KÉSZ** (mintaadat-betöltés, JSON-export, térkép) |
| Naplózás, hibás vagy hiányzó adatok kezelése | **KÉSZ** (a napló, a térképi pont kötelező érthető hibaüzenettel, az utca nem kötelező) |
