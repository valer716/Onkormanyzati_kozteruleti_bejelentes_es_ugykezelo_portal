# Tesztesetek

A teszteknek beszédes nevük van: `Művelet_Elvárás_Feltétel`, így a névből kiderül, mit ellenőriznek. Az eredmény oszlopban **Nincs futtatva** szerepel, amíg a tesztet ténylegesen le nem futtattuk. Csak a lefuttatott teszt jelölhető sikeresnek.

Az automatikus tesztek helye az `OnkormanyzatiPortal/OnkormanyzatiPortal.Tests` projekt (futtatás: `dotnet test`). A kézi tesztek a böngészőben, a mintaadatokkal próbálhatók ki.

## Bejelentés és követés

| Azonosító | Teszt neve | Mit ellenőriz | Elvárt eredmény | Típus | Eredmény |
|---|---|---|---|---|---|
| T01 | Letrehozas_Elmenti_ErvenyesAdatokkal | Vendég érvényes adatokkal beküld | Mentés, követőkód megjelenik, kezdő állapot Uj | automata | Sikeres (2026-12-02, dotnet test) |
| T02 | Cim_Kotelezo, Cim_NemLehetHosszabbSzazhuszKarakternel | Cím hossza (kötelező, legfeljebb 120) | Hibaüzenet, nincs mentés | automata | Sikeres (2026-12-02, dotnet test) |
| T03 | Letrehozas_Elutasitja_ErvenytelenKoordinatat | Szélesség −90…90, hosszúság −180…180 | Hibaüzenet, nincs mentés | automata | Sikeres (2026-12-02, dotnet test) |
| T04 | Fotofeltoltes_Elutasitja_NemJpegVagyPngFajlt_AKiterjesztesNemSzamit | A fájl tartalmának ellenőrzése | Hiba, a kiterjesztés nem számít | automata | Sikeres (2026-12-02, dotnet test) |
| T05 | Fotofeltoltes_Elutasitja_OtMegabajtFelettiFajlt | Méretkorlát | Hiba | automata | Sikeres (2026-12-02, dotnet test) |
| T06 | Kovetes_NemTalalhato_IsmeretlenKoddal | Ismeretlen követőkód | „Nem található bejelentés" | automata | Sikeres (2026-12-02, dotnet test) |
| T07 | Kovetes_CsakAllapototEsHataridotMutat_NincsBenneCimLeirasVagyHelyszin | Szűkített lakossági nézet | Cím, leírás, helyszín nem szerepel a válaszban | automata | Sikeres (2026-12-02, dotnet test) |
| T08 | Ertekel_CsakLezartUgyreMukodik_EsCsakEgyszer | Értékelés csak lezárt ügyre, egyszer | Nem lezárt ügyre és második értékelésre hiba | automata | Sikeres (2026-12-02, dotnet test) |

## Ügyintézői folyamat

| Azonosító | Teszt neve | Mit ellenőriz | Elvárt eredmény | Típus | Eredmény |
|---|---|---|---|---|---|
| T09 | Ellenoriz_Elutasitja_MultbeliHatarido | Határidő ma vagy később | Hibaüzenet | automata | Sikeres (2026-12-02, dotnet test) |
| T10 | Ellenoriz_UjbolEllenorizveAllapotba_NaplozMuveletet | Állapotváltás és naplózás | Állapot Ellenorizve, napló sor régi és új állapottal | automata | Sikeres (2026-12-02, dotnet test) |
| T11 | Kioszt_Elutasitja_AzUgyHataridejetMeghaladoFeladathatarido | Részfeladat határideje legfeljebb az ügyé | Hibaüzenet | automata | Sikeres (2026-12-02, dotnet test) |
| T12 | Kioszt_FolyamatbaAllitjaAzUgyet_EsLetrehozzaAReszfeladatot | Kiosztás hatása | Állapot Folyamatban, részfeladat létrejön | automata | Sikeres (2026-12-02, dotnet test) |
| T13 | KulonlegesKezeles_Osszevon_CsakAzonosKategoriaval | Összevonás szabálya | Eltérő kategóriánál hiba | automata | Sikeres (2026-12-02, dotnet test) |
| T14 | KulonlegesKezeles_IndokotKer_TevesEsHataskoronKivuliDontesnel | Téves és hatáskörön kívüli döntés | Indok nélkül hiba, legfeljebb 80 karakter | automata | Sikeres (2026-12-02, dotnet test) |

## Végrehajtás és lezárás

| Azonosító | Teszt neve | Mit ellenőriz | Elvárt eredmény | Típus | Eredmény |
|---|---|---|---|---|---|
| T15 | Rogzit_MegjegyzesNelkulNemMenthet | Helyszíni megjegyzés kötelező | Hibaüzenet | automata | Sikeres (2026-12-02, dotnet test) |
| T16 | Rogzit_IdegenSzervezetFeladatatNemModosithatja | Végrehajtó csak saját feladatot módosíthat | Nem található (404) | automata | Sikeres (2026-12-02, dotnet test) |
| T17 | Rogzit_LezarasraVarAllapotbaVisz_HaMindenReszfeladatKesz | Készre jelentés hatása | Utolsó részfeladat után az ügy LezarasraVar | automata | Sikeres (2026-12-02, dotnet test) |
| T18 | Lezar_NemZarhatoLe_HaVanKeszulatlanReszfeladat | Félkész lezárás tiltása | Hibaüzenet, az ügy nem Lezart | automata | Sikeres (2026-12-02, dotnet test) |
| T19 | Lezar_NemZarhatoLe_HaNincsReszfeladat | Részfeladat nélküli lezárás tiltása | Hibaüzenet | automata | Sikeres (2026-12-02, dotnet test) |
| T20 | Lezar_Lezarja_HaMindenReszfeladatKesz | Sikeres lezárás | Állapot Lezart, LezarvaUtc kitöltve, napló sor | automata | Sikeres (2026-12-02, dotnet test) |
| T21 | Mentes_NemMenthetoElavultVerzioval | Párhuzamos módosítás | „Az ügy közben megváltozott" üzenet | automata | Sikeres (2026-12-02, dotnet test) |

## Jogosultság és kimutatás

| Azonosító | Teszt neve | Mit ellenőriz | Elvárt eredmény | Típus | Eredmény |
|---|---|---|---|---|---|
| T22 | Jogosultsag_UgyintezoiMuveletekhezUgyintezoiSzerepkorKell | Védett oldal vendégnek | Átirányítás a belépéshez | automata | Sikeres (2026-12-02, dotnet test; T22-T23 az engedélyező attribútumot ellenőrzi, a böngészős próba külön) |
| T23 | Jogosultsag_VezetoiOldalCsakVezetoknek_AVegrehajtoNemLatja | Szerepkör szerinti tiltás | Hozzáférés megtagadva | automata | Sikeres (2026-12-02, dotnet test; T22-T23 az engedélyező attribútumot ellenőrzi, a böngészős próba külön) |
| T24 | Vezetoi_AtlagosMegoldasiIdo_CsakLezartUgyekbolSzamit | Átlag számítása | Csak a Lezart ügyek számítanak | automata | Sikeres (2026-12-02, dotnet test) |
| T25 | Vezetoi_Export_NemTartalmazSzemelyesVagyBizalmasAdatot | Export tartalma | Csak kategória, állapot, darabszám | automata | Sikeres (2026-12-02, dotnet test; T22-T23 az engedélyező attribútumot ellenőrzi, a böngészős próba külön) |
| T26 | Vezetoi_Terkep_CsakKoordinatasUgyetMutat | Hiányzó koordináta kezelése | Koordináta nélküli ügy nem kerül a térképre | kézi | Nincs futtatva (a felületen nem hozható létre koordináta nélküli ügy, a mintaadatban mind megvan) |

## Ügyintézői lista és követés

| Azonosító | Teszt neve | Mit ellenőriz | Elvárt eredmény | Típus | Eredmény |
|---|---|---|---|---|---|
| T29 | Kovetes_HatjegyuKoddalMukodik_SzokozzelEsKotojellelIs | A követőkód 6 számjegy, szóközzel is beírható | Az ügy állapota és a státusz-idővonal megjelenik, rövid vagy ismeretlen kódnál érthető hibaüzenet | automata | Sikeres (2026-12-02, dotnet test) |
| T30 | Lista_TobbAllapotraEsKategoriaraSzurheto | Jelölőnégyzetes szűrők és oszlopfejléces rendezés | Csak a kijelölt állapotú és kategóriájú ügyek látszanak, a rendezés a lapozásnál is megmarad | automata | Sikeres (2026-12-02, dotnet test) |
| T31 | Pontosit_MentiAzAdatokatEsNaploz | Az ügyintéző javítja a címet, leírást, helyszínt és kategóriát | Az új adatok mentődnek, a státusztörténetben megjelenik a művelet | automata | Sikeres (2026-12-02, dotnet test) |
| T32 | Letrehozas_HelyszinNelkulIsElmentheto_TerkepiPonttal | Az utca megadása nem kötelező | A helyszín a térképi pont koordinátája lesz, térképi pont nélkül hibaüzenet | automata | Sikeres (2026-12-02, dotnet test) |

## Reszponzivitás

| Azonosító | Teszt neve | Mit ellenőriz | Elvárt eredmény | Típus | Eredmény |
|---|---|---|---|---|---|
| T27 | Reszponziv_BejelentoUrlap_TelefonMeretben | Az űrlap és a térkép 375 px szélességben (böngésző eszközei, eszköz-nézet) | Nincs vízszintes görgetés, a mezők és a térkép használható | kézi | Későbbi terv (a bemutató számítógépen lesz) |
| T28 | Reszponziv_UgyListaEsVezetoiOldal_TabletMeretben | Az ügylista és a vezetői oldal 768 px szélességben | A táblázat olvasható, a térkép és a kimutatás elfér | kézi | Későbbi terv (a bemutató számítógépen lesz) |
