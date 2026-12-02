// UgyintezoiFolyamatTesztek: az ellenőrzést, kiosztást, pontosítást, különleges kezelést és a listát ellenőrzi.
using Microsoft.AspNetCore.Mvc;
using OnkormanyzatiPortal.Controllers;
using OnkormanyzatiPortal.Models;

namespace OnkormanyzatiPortal.Tests;

public class UgyintezoiFolyamatTesztek
{
    [Fact]
    public async Task Ellenoriz_Elutasitja_MultbeliHatarido()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Ellenoriz(ugy.Id, DateTime.Today.AddDays(-1));

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.Equal(BejelentesAllapot.Uj, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact]
    public async Task Ellenoriz_UjbolEllenorizveAllapotba_NaplozMuveletet()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));
        var hatarido = DateTime.Today.AddDays(7);

        await vezerlo.Ellenoriz(ugy.Id, hatarido);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        var mentett = ellenorzoAdatbazis.Bejelentesek.Single();
        Assert.Equal(BejelentesAllapot.Ellenorizve, mentett.Allapot);
        Assert.Equal(hatarido, mentett.Hatarido);
        var naplosor = Assert.Single(ellenorzoAdatbazis.BejelentesNaplok.ToList());
        Assert.Equal(BejelentesAllapot.Uj, naplosor.ElozoAllapot);
        Assert.Equal(BejelentesAllapot.Ellenorizve, naplosor.UjAllapot);
        Assert.Equal("teszt-felhasznalo", naplosor.FelhasznaloId);
    }

    [Fact]
    public async Task Kioszt_Elutasitja_AzUgyHataridejetMeghaladoFeladathatarido()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, hatarido: DateTime.Today.AddDays(5));
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Kioszt(ugy.Id, 1, "Utjavitas", DateTime.Today.AddDays(6));

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.Empty(ellenorzoAdatbazis.Reszfeladatok.ToList());
        Assert.Equal(BejelentesAllapot.Ellenorizve, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact]
    public async Task Kioszt_FolyamatbaAllitjaAzUgyet_EsLetrehozzaAReszfeladatot()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, hatarido: DateTime.Today.AddDays(5));
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Kioszt(ugy.Id, 1, "Utjavitas", DateTime.Today.AddDays(4));

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        var reszfeladat = Assert.Single(ellenorzoAdatbazis.Reszfeladatok.ToList());
        Assert.Equal("Utjavitas", reszfeladat.Cim);
        Assert.Equal(1, reszfeladat.SzervezetId);
        Assert.Equal(BejelentesAllapot.Folyamatban, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
    }

    [Fact]
    public async Task Kioszt_NemMukodik_HaAzUgyMegNincsEllenorizve()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Kioszt(ugy.Id, 1, "Utjavitas", DateTime.Today.AddDays(1));

        Assert.IsType<BadRequestObjectResult>(eredmeny);
    }

    [Fact]
    public async Task KulonlegesKezeles_Osszevon_CsakAzonosKategoriaval()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, BejelentesKategoria.Uthiba);
        var masKategoriaju = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, BejelentesKategoria.Hulladek);
        var azonosKategoriaju = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, BejelentesKategoria.Uthiba);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.KulonlegesKezeles(ugy.Id, "osszevon", null, masKategoriaju.Id);
        Assert.NotNull(vezerlo.TempData["Hiba"]);
        Assert.Equal(BejelentesAllapot.Ellenorizve, adatbazis.Bejelentesek.Find(ugy.Id)!.Allapot);

        await vezerlo.KulonlegesKezeles(ugy.Id, "osszevon", null, azonosKategoriaju.Id);
        var osszevont = adatbazis.Bejelentesek.Find(ugy.Id)!;
        Assert.Equal(BejelentesAllapot.Osszevont, osszevont.Allapot);
        Assert.Equal(azonosKategoriaju.Id, osszevont.FoBejelentesId);
    }

    [Theory]
    [InlineData("teves", null)]
    [InlineData("teves", "   ")]
    [InlineData("hataskor", "")]
    public async Task KulonlegesKezeles_IndokotKer_TevesEsHataskoronKivuliDontesnel(string muvelet, string? indok)
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.KulonlegesKezeles(ugy.Id, muvelet, indok, null);

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        Assert.Equal(BejelentesAllapot.Ellenorizve, adatbazis.Bejelentesek.Find(ugy.Id)!.Allapot);
    }

    [Fact]
    public async Task KulonlegesKezeles_Teves_NyolcvanKarakternelHosszabbIndokotElutasit()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.KulonlegesKezeles(ugy.Id, "teves", new string('a', 81), null);

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        Assert.Equal(BejelentesAllapot.Ellenorizve, adatbazis.Bejelentesek.Find(ugy.Id)!.Allapot);
    }

    [Fact]
    public async Task KulonlegesKezeles_Teves_IndokkalMegtortenikEsNaplozodik()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.KulonlegesKezeles(ugy.Id, "teves", "Nem kozteruleti problema", null);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        Assert.Equal(BejelentesAllapot.Teves, ellenorzoAdatbazis.Bejelentesek.Single().Allapot);
        var naplosor = Assert.Single(ellenorzoAdatbazis.BejelentesNaplok.ToList());
        Assert.Contains("Nem kozteruleti problema", naplosor.Muvelet);
    }

    [Fact]
    public async Task Pontosit_MentiAzAdatokatEsNaploz()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Pontosit(ugy.Id, " Uj cim ", "Uj leiras", "Uj helyszin", BejelentesKategoria.Parkok);

        using var ellenorzoAdatbazis = kornyezet.UjAdatbazis();
        var mentett = ellenorzoAdatbazis.Bejelentesek.Single();
        Assert.Equal("Uj cim", mentett.Cim);
        Assert.Equal("Uj leiras", mentett.Leiras);
        Assert.Equal("Uj helyszin", mentett.Helyszin);
        Assert.Equal(BejelentesKategoria.Parkok, mentett.Kategoria);
        Assert.Single(ellenorzoAdatbazis.BejelentesNaplok.ToList());
    }

    [Fact]
    public async Task Pontosit_NemMenti_HaAzUjCimUres()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(adatbazis, cim: "Eredeti cim");
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        await vezerlo.Pontosit(ugy.Id, "  ", "Uj leiras", "Uj helyszin", BejelentesKategoria.Parkok);

        Assert.NotNull(vezerlo.TempData["Hiba"]);
        Assert.Equal("Eredeti cim", adatbazis.Bejelentesek.Find(ugy.Id)!.Cim);
    }

    [Fact]
    public async Task Mentes_NemMenthetoElavultVerzioval_ParhuzamosModositasnal()
    {
        using var kornyezet = new TesztKornyezet();
        using var elsoAdatbazis = kornyezet.UjAdatbazis();
        var ugy = TesztKornyezet.UjBejelentes(elsoAdatbazis);
        var elavultPeldany = elsoAdatbazis.Bejelentesek.Find(ugy.Id)!;

        using (var masikAdatbazis = kornyezet.UjAdatbazis())
        {
            var masikPeldany = masikAdatbazis.Bejelentesek.Find(ugy.Id)!;
            masikPeldany.Verzio = Guid.NewGuid();
            masikAdatbazis.SaveChanges();
        }

        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(elsoAdatbazis));
        await vezerlo.Ellenoriz(ugy.Id, DateTime.Today.AddDays(3));

        Assert.Equal("Az ügy közben megváltozott. Nézd át, majd próbáld újra.", vezerlo.TempData["Hiba"]);
        Assert.NotNull(elavultPeldany);
    }

    [Fact]
    public async Task Lista_TobbAllapotraEsKategoriaraSzurheto()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Uj, BejelentesKategoria.Uthiba, cim: "A");
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Ellenorizve, BejelentesKategoria.Uthiba, cim: "B");
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Lezart, BejelentesKategoria.Uthiba, cim: "C");
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Uj, BejelentesKategoria.Hulladek, cim: "D");
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Index(
            null,
            new[] { BejelentesKategoria.Uthiba },
            new[] { BejelentesAllapot.Uj, BejelentesAllapot.Ellenorizve },
            "cim",
            "novekvo");

        var lista = Assert.IsAssignableFrom<List<Bejelentes>>(Assert.IsType<ViewResult>(eredmeny).Model);
        Assert.Equal(new[] { "A", "B" }, lista.Select(b => b.Cim).ToArray());
    }

    [Fact]
    public async Task Lista_CsokkenoAzonositoSzerintRendezheto()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis);
        TesztKornyezet.UjBejelentes(adatbazis);
        TesztKornyezet.UjBejelentes(adatbazis);
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new BejelentesekController(adatbazis));

        var eredmeny = await vezerlo.Index(null, null, null, "azonosito", "csokkeno");

        var lista = Assert.IsAssignableFrom<List<Bejelentes>>(Assert.IsType<ViewResult>(eredmeny).Model);
        Assert.Equal(lista.OrderByDescending(b => b.Id).Select(b => b.Id), lista.Select(b => b.Id));
    }
}
