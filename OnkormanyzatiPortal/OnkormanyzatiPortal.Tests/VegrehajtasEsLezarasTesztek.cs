// Tesztek: végrehajtás, lezárás
using Microsoft.AspNetCore.Mvc;
using OnkormanyzatiPortal.Controllers;
using OnkormanyzatiPortal.Models;

namespace OnkormanyzatiPortal.Tests;

public class VegrehajtasEsLezarasTesztek
{
    private const string VegrehajtoAzonosito = "vegrehajto-1";

    [Fact(DisplayName = "Végrehajtás: megjegyzés kötelező")]
    public async Task Rogzit_MegjegyzesNelkulNemMenthet()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.VegrehajtoFelvetele(adatbazis, VegrehajtoAzonosito, 1);
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban);
        var feladat = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new MunkafeladatokController(adatbazis), VegrehajtoAzonosito);

        await vezerlo.Rogzit(feladat.Id, "   ", true, null, null);

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        Assert.False(adatbazis.Reszfeladatok.Find(feladat.Id)!.Elkeszult);
    }

    [Fact(DisplayName = "Végrehajtás: más szervezet feladata tiltott")]
    public async Task Rogzit_IdegenSzervezetFeladatatNemModosithatja()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.VegrehajtoFelvetele(adatbazis, VegrehajtoAzonosito, 2);
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban);
        var feladat = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new MunkafeladatokController(adatbazis), VegrehajtoAzonosito);

        var eredmeny = await vezerlo.Rogzit(feladat.Id, "Megjegyzes", true, null, null);

        Assert.IsType<NotFoundResult>(eredmeny);
        Assert.False(adatbazis.Reszfeladatok.Find(feladat.Id)!.Elkeszult);
    }

    [Fact(DisplayName = "Végrehajtás: minden kész, Lezárásra vár")]
    public async Task Rogzit_LezarasraVarAllapotbaVisz_HaMindenReszfeladatKesz()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.VegrehajtoFelvetele(adatbazis, VegrehajtoAzonosito, 1);
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban);
        var feladat = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new MunkafeladatokController(adatbazis), VegrehajtoAzonosito);

        await vezerlo.Rogzit(feladat.Id, "Elkeszult a javitas", true, null, null);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.True(ellenorzoAdatbazis.Reszfeladatok.Single().Elkeszult);
        Assert.Equal(BejelentesAllapot.LezarasraVar, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact(DisplayName = "Végrehajtás: nyitott feladatnál Folyamatban marad")]
    public async Task Rogzit_FolyamatbanHagyjaAzUgyet_HaMarVanMasikNyitottFeladat()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.VegrehajtoFelvetele(adatbazis, VegrehajtoAzonosito, 1);
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban);
        var elsoFeladat = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 2);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new MunkafeladatokController(adatbazis), VegrehajtoAzonosito);

        await vezerlo.Rogzit(elsoFeladat.Id, "Elkeszult", true, null, null);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.Equal(BejelentesAllapot.Folyamatban, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact(DisplayName = "Végrehajtás: fotó mentése")]
    public async Task Rogzit_ElmentiAzElotteFotot_HaErvenyesKepetToltenekFel()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.VegrehajtoFelvetele(adatbazis, VegrehajtoAzonosito, 1);
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban);
        var feladat = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new MunkafeladatokController(adatbazis), VegrehajtoAzonosito);
        var elotte = TesztKornyezet.UjFeltoltottFajl(TesztKornyezet.ErvenyesJpegBajtok());

        await vezerlo.Rogzit(feladat.Id, "Megjegyzes", false, elotte, null);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        var kep = Assert.Single(ellenorzoAdatbazis.BejelentesFotok.ToList());
        Assert.Equal(BejelentesFotoTipus.Elotte, kep.Tipus);
        Assert.Equal(feladat.Id, kep.ReszfeladatId);
    }

    [Fact(DisplayName = "Lezárás: félkész ügy nem zárható le")]
    public async Task Lezar_NemZarhatoLe_HaVanKeszulatlanReszfeladat()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.LezarasraVar);
        TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1, elkeszult: true);
        TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 2, elkeszult: false);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Lezar(ugy.Id);

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.Equal(BejelentesAllapot.LezarasraVar, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact(DisplayName = "Lezárás: feladat nélkül nem zárható le")]
    public async Task Lezar_NemZarhatoLe_HaNincsReszfeladat()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.LezarasraVar);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Lezar(ugy.Id);

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.Equal(BejelentesAllapot.LezarasraVar, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact(DisplayName = "Lezárás: sikeres")]
    public async Task Lezar_Lezarja_HaMindenReszfeladatKesz()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.LezarasraVar);
        TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1, elkeszult: true);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Lezar(ugy.Id);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        var mentett = ellenorzoAdatbazis.Bejelentesek.Single();
        Assert.Equal(BejelentesAllapot.Lezart, mentett.Allapot);
        Assert.NotNull(mentett.LezarvaUtc);
        var naplosor = Assert.Single(ellenorzoAdatbazis.BejelentesNaplok.ToList());
        Assert.Equal(BejelentesAllapot.Lezart, naplosor.UjAllapot);
    }

    [Fact(DisplayName = "Végrehajtás: lejárt szűrő, határidő szerinti rendezés")]
    public async Task Lista_LejartraSzurheto_EsHataridoSzerintRendezheto()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.VegrehajtoFelvetele(adatbazis, VegrehajtoAzonosito, 1);
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban);
        var regi = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        var friss = TesztKornyezet.UjReszfeladat(adatbazis, ugy.Id, 1);
        regi.Hatarido = DateTime.Today.AddDays(-3);
        friss.Hatarido = DateTime.Today;
        adatbazis.SaveChanges();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new MunkafeladatokController(adatbazis), VegrehajtoAzonosito);

        var lejart = (List<Reszfeladat>)Assert.IsType<ViewResult>(await vezerlo.Index(null, "lejart")).Model!;
        var csokkeno = (List<Reszfeladat>)Assert.IsType<ViewResult>(await vezerlo.Index(null, null, "keso")).Model!;

        Assert.Equal(new[] { regi.Id }, lejart.Select(f => f.Id).ToArray());
        Assert.Equal(new[] { friss.Id, regi.Id }, csokkeno.Select(f => f.Id).ToArray());
    }
}
