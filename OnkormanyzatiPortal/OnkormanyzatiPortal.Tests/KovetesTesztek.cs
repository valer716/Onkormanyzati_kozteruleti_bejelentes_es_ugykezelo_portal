// Tesztek: követés, értékelés
using Microsoft.AspNetCore.Mvc;
using OnkormanyzatiPortal.Controllers;
using OnkormanyzatiPortal.Models;

namespace OnkormanyzatiPortal.Tests;

public class KovetesTesztek
{
    [Fact(DisplayName = "Követés: ismeretlen kód")]
    public async Task Kovetes_NemTalalhato_IsmeretlenKoddal()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.KovetesKeres("123456");

        var nezet = Assert.IsType<ViewResult>(eredmeny);
        Assert.Null(nezet.Model);
        var hibak = vezerlo.ModelState[string.Empty]!.Errors.Select(h => h.ErrorMessage);
        Assert.Contains("Nem található bejelentés ezzel a kóddal.", hibak);
    }

    [Theory(DisplayName = "Követés: 6 számjegyű kód, szóközzel is")]
    [InlineData("123456")]
    [InlineData("123 456")]
    [InlineData(" 123-456 ")]
    public async Task Kovetes_HatjegyuKoddalMukodik_SzokozzelEsKotojellelIs(string beirtKod)
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis, kovetokod: "123456");
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.KovetesKeres(beirtKod);

        var nezet = Assert.IsType<ViewResult>(eredmeny);
        var modell = Assert.IsType<BejelentesKovetesNezet>(nezet.Model);
        Assert.Equal("123456", modell.Kovetokod);
        Assert.Equal(BejelentesAllapot.Uj, modell.Allapot);
    }

    [Theory(DisplayName = "Követés: hibás kód üzenete")]
    [InlineData("123")]
    [InlineData("1234567")]
    [InlineData("abcdef")]
    [InlineData("")]
    public async Task Kovetes_ErthetoHibatAd_RovidVagyErvenytelenKodnal(string beirtKod)
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.KovetesKeres(beirtKod);

        Assert.IsType<ViewResult>(eredmeny);
        var hibak = vezerlo.ModelState[string.Empty]!.Errors.Select(h => h.ErrorMessage);
        Assert.Contains("Adj meg érvényes, 6 számjegyű követőkódot.", hibak);
    }

    [Fact(DisplayName = "Követés: csak állapot és határidő látszik")]
    public void Kovetes_CsakAllapototEsHataridotMutat_NincsBenneCimLeirasVagyHelyszin()
    {
        var tulajdonsagok = typeof(BejelentesKovetesNezet).GetProperties().Select(t => t.Name).ToList();

        Assert.DoesNotContain("Cim", tulajdonsagok);
        Assert.DoesNotContain("Leiras", tulajdonsagok);
        Assert.DoesNotContain("Helyszin", tulajdonsagok);
        Assert.Contains("Allapot", tulajdonsagok);
        Assert.Contains("Hatarido", tulajdonsagok);
    }

    [Fact(DisplayName = "Követés: állapot-idővonal")]
    public async Task Kovetes_StatuszIdovonalat_AllapotvaltozasbolEpitiFel()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var bejelentes = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, kovetokod: "654321");
        adatbazis.BejelentesNaplok.Add(new BejelentesNaplo
        {
            BejelentesId = bejelentes.Id,
            Muvelet = "Ellenorzes",
            ElozoAllapot = BejelentesAllapot.Uj,
            UjAllapot = BejelentesAllapot.Ellenorizve
        });
        adatbazis.BejelentesNaplok.Add(new BejelentesNaplo
        {
            BejelentesId = bejelentes.Id,
            Muvelet = "Megjegyzes",
            ElozoAllapot = BejelentesAllapot.Ellenorizve,
            UjAllapot = BejelentesAllapot.Ellenorizve
        });
        adatbazis.SaveChanges();
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.KovetesKeres("654321");

        var modell = Assert.IsType<BejelentesKovetesNezet>(Assert.IsType<ViewResult>(eredmeny).Model);
        var esemeny = Assert.Single(modell.Esemenyek!);
        Assert.Equal(BejelentesAllapot.Ellenorizve, esemeny.Allapot);
    }

    [Fact(DisplayName = "Értékelés: csak lezárt ügyre, egyszer")]
    public async Task Ertekel_CsakLezartUgyreMukodik_EsCsakEgyszer()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban, kovetokod: "111111");
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Lezart, kovetokod: "222222");
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var nemLezartUgy = await vezerlo.Ertekel("111111", 5);
        var elsoErtekeles = await vezerlo.Ertekel("222222", 4);
        var masodikErtekeles = await vezerlo.Ertekel("222222", 5);

        Assert.IsType<BadRequestObjectResult>(nemLezartUgy);
        Assert.IsType<ViewResult>(elsoErtekeles);
        Assert.IsType<BadRequestObjectResult>(masodikErtekeles);
        var lezartUgy = adatbazis.Bejelentesek.Single(b => b.Kovetokod == "222222");
        Assert.Equal(4, lezartUgy.Ertekeles);
    }

    [Theory(DisplayName = "Értékelés: csak 1-5 pont")]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public async Task Ertekel_Elutasitja_AzOtosSkalanKivuliPontszamot(int pontszam)
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Lezart, kovetokod: "222222");
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Ertekel("222222", pontszam);

        Assert.IsType<BadRequestObjectResult>(eredmeny);
        Assert.Null(adatbazis.Bejelentesek.Single().Ertekeles);
    }
}
