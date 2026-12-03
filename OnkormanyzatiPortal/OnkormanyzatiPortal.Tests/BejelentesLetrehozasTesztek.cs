// Tesztek: beküldés, fotó
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using OnkormanyzatiPortal.Controllers;
using OnkormanyzatiPortal.Models;

namespace OnkormanyzatiPortal.Tests;

public class BejelentesLetrehozasTesztek
{
    private static Bejelentes UjUrlapAdat(string helyszin = "Gyor, Fo utca 1.")
    {
        return new Bejelentes
        {
            Cim = "Katyu a foutvonalon",
            Leiras = "Mely katyu az uttesten.",
            Helyszin = helyszin,
            Kategoria = BejelentesKategoria.Uthiba
        };
    }

    private static bool ModellErvenyes(Bejelentes bejelentes)
    {
        var kontextus = new ValidationContext(bejelentes);
        return Validator.TryValidateObject(bejelentes, kontextus, new List<ValidationResult>(), true);
    }

    [Fact(DisplayName = "Beküldés: érvényes bejelentés mentése")]
    public async Task Letrehozas_Elmenti_ErvenyesAdatokkal()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Letrehozas(UjUrlapAdat(), "47.68", "17.63", null);

        var atiranyitas = Assert.IsType<RedirectToActionResult>(eredmeny);
        Assert.Equal("Kovetes", atiranyitas.ActionName);

        var mentett = Assert.Single(adatbazis.Bejelentesek.ToList());
        Assert.Equal(BejelentesAllapot.Uj, mentett.Allapot);
        Assert.Matches("^[0-9]{6}$", mentett.Kovetokod);
        Assert.Equal(mentett.Kovetokod, vezerlo.TempData["Kovetokod"]);
        Assert.Single(adatbazis.BejelentesNaplok.ToList());
    }

    [Theory(DisplayName = "Beküldés: a cím kötelező")]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("Rovid cim", true)]
    public void Cim_Kotelezo(string cim, bool vartErvenyes)
    {
        var bejelentes = UjUrlapAdat();
        bejelentes.Cim = cim;

        Assert.Equal(vartErvenyes, ModellErvenyes(bejelentes));
    }

    [Fact(DisplayName = "Beküldés: a cím legfeljebb 120 karakter")]
    public void Cim_NemLehetHosszabbSzazhuszKarakternel()
    {
        var bejelentes = UjUrlapAdat();

        bejelentes.Cim = new string('a', 120);
        Assert.True(ModellErvenyes(bejelentes));

        bejelentes.Cim = new string('a', 121);
        Assert.False(ModellErvenyes(bejelentes));
    }

    [Theory(DisplayName = "Beküldés: érvénytelen koordináta elutasítása")]
    [InlineData("91", "17.63")]
    [InlineData("-91", "17.63")]
    [InlineData("47.68", "181")]
    [InlineData("47.68", "-181")]
    [InlineData("nem szam", "17.63")]
    [InlineData("47.68", "nem szam")]
    public async Task Letrehozas_Elutasitja_ErvenytelenKoordinatat(string szelesseg, string hosszusag)
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Letrehozas(UjUrlapAdat(), szelesseg, hosszusag, null);

        Assert.IsType<ViewResult>(eredmeny);
        Assert.False(vezerlo.ModelState.IsValid);
        Assert.Empty(adatbazis.Bejelentesek.ToList());
    }

    [Fact(DisplayName = "Beküldés: helyszín nélkül, térképi ponttal")]
    public async Task Letrehozas_HelyszinNelkulIsElmentheto_TerkepiPonttal()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Letrehozas(UjUrlapAdat(string.Empty), "47.68", "17.63", null);

        Assert.IsType<RedirectToActionResult>(eredmeny);
        var mentett = Assert.Single(adatbazis.Bejelentesek.ToList());
        Assert.Equal("Térképi pont: 47.68000, 17.63000", mentett.Helyszin);
    }

    [Fact(DisplayName = "Beküldés: koordináta nélkül elutasítás")]
    public async Task Letrehozas_Elutasitja_KoordinataEsHelyszinNelkul()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Letrehozas(UjUrlapAdat(string.Empty), null, null, null);

        Assert.IsType<ViewResult>(eredmeny);
        Assert.Empty(adatbazis.Bejelentesek.ToList());
    }

    [Fact(DisplayName = "Fotó: JPEG mentése")]
    public async Task Letrehozas_ElmentiAFotot_HaJpegetToltenekFel()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));
        var fajl = TesztKornyezet.UjFeltoltottFajl(TesztKornyezet.ErvenyesJpegBajtok());

        await vezerlo.Letrehozas(UjUrlapAdat(), "47.68", "17.63", fajl);

        var kep = Assert.Single(adatbazis.BejelentesFotok.ToList());
        Assert.Equal("image/jpeg", kep.TartalomTipus);
    }

    [Fact(DisplayName = "Fotó: nem kép elutasítása")]
    public async Task Fotofeltoltes_Elutasitja_NemJpegVagyPngFajlt_AKiterjesztesNemSzamit()
    {
        var szovegesTartalom = System.Text.Encoding.UTF8.GetBytes("ez nem kep, csak szoveg");
        var fajl = TesztKornyezet.UjFeltoltottFajl(szovegesTartalom, "kep.jpg");

        await Assert.ThrowsAsync<ArgumentException>(
            () => FotoFeltoltes.BeolvasAsync(fajl, BejelentesFotoTipus.Bejelentes));
    }

    [Fact(DisplayName = "Fotó: PNG elfogadása")]
    public async Task Fotofeltoltes_Elfogadja_PngFajlt()
    {
        var fajl = TesztKornyezet.UjFeltoltottFajl(TesztKornyezet.ErvenyesPngBajtok(), "kep.png");

        var kep = await FotoFeltoltes.BeolvasAsync(fajl, BejelentesFotoTipus.Bejelentes);

        Assert.NotNull(kep);
        Assert.Equal("image/png", kep.TartalomTipus);
    }

    [Fact(DisplayName = "Fotó: 5 MB felett elutasítás")]
    public async Task Fotofeltoltes_Elutasitja_OtMegabajtFelettiFajlt()
    {
        var tulNagyTartalom = new byte[5 * 1024 * 1024 + 1];
        tulNagyTartalom[0] = 255;
        tulNagyTartalom[1] = 216;
        tulNagyTartalom[2] = 255;
        var fajl = TesztKornyezet.UjFeltoltottFajl(tulNagyTartalom);

        await Assert.ThrowsAsync<ArgumentException>(
            () => FotoFeltoltes.BeolvasAsync(fajl, BejelentesFotoTipus.Bejelentes));
    }

    [Fact(DisplayName = "Fotó: nincs fájl")]
    public async Task Fotofeltoltes_NullatAdVissza_HaNincsFajl()
    {
        var kep = await FotoFeltoltes.BeolvasAsync(null, BejelentesFotoTipus.Bejelentes);

        Assert.Null(kep);
    }
}
