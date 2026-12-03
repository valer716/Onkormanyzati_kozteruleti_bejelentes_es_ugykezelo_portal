// Tesztek: jogosultság, vezetői kimutatás
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnkormanyzatiPortal.Controllers;
using OnkormanyzatiPortal.Models;

namespace OnkormanyzatiPortal.Tests;

public class JogosultsagEsKimutatasTesztek
{
    [Theory(DisplayName = "Jogosultság: ügyintézői műveletek védve")]
    [InlineData(nameof(BejelentesekController.Index))]
    [InlineData(nameof(BejelentesekController.Reszletek))]
    [InlineData(nameof(BejelentesekController.Ellenoriz))]
    [InlineData(nameof(BejelentesekController.Pontosit))]
    [InlineData(nameof(BejelentesekController.Kioszt))]
    [InlineData(nameof(BejelentesekController.Lezar))]
    [InlineData(nameof(BejelentesekController.Foto))]
    [InlineData(nameof(BejelentesekController.KulonlegesKezeles))]
    public void Jogosultsag_UgyintezoiMuveletekhezUgyintezoiSzerepkorKell(string muveletNeve)
    {
        var muvelet = typeof(BejelentesekController).GetMethods().First(m => m.Name == muveletNeve);

        var jogosultsag = muvelet.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(jogosultsag);
        Assert.Equal("Ugyintezo", jogosultsag.Roles);
    }

    [Theory(DisplayName = "Jogosultság: lakossági oldalak nyilvánosak")]
    [InlineData(nameof(BejelentesekController.Letrehozas))]
    [InlineData(nameof(BejelentesekController.Kovetes))]
    [InlineData(nameof(BejelentesekController.KovetesKeres))]
    [InlineData(nameof(BejelentesekController.Ertekel))]
    public void Jogosultsag_LakossagiMuveletekNyilvanosak(string muveletNeve)
    {
        var muveletek = typeof(BejelentesekController).GetMethods().Where(m => m.Name == muveletNeve);

        Assert.All(muveletek, muvelet => Assert.Null(muvelet.GetCustomAttribute<AuthorizeAttribute>()));
    }

    [Fact(DisplayName = "Jogosultság: munkafeladatok csak végrehajtónak")]
    public void Jogosultsag_MunkafeladatokOldalCsakVegrehajtoknak()
    {
        var jogosultsag = typeof(MunkafeladatokController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(jogosultsag);
        Assert.Equal("Vegrehajto", jogosultsag.Roles);
    }

    [Fact(DisplayName = "Jogosultság: vezetői oldal csak vezetőnek")]
    public void Jogosultsag_VezetoiOldalCsakVezetoknek_AVegrehajtoNemLatja()
    {
        var jogosultsag = typeof(VezetoiController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(jogosultsag);
        Assert.Equal("Vezeto", jogosultsag.Roles);
        Assert.DoesNotContain("Vegrehajto", jogosultsag.Roles);
        Assert.DoesNotContain("Ugyintezo", jogosultsag.Roles);
    }

    [Fact(DisplayName = "Vezetői: átlagos megoldási idő")]
    public async Task Vezetoi_AtlagosMegoldasiIdo_CsakLezartUgyekbolSzamit()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        var kezdet = DateTime.UtcNow.AddDays(-30);
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Lezart, letrehozvaUtc: kezdet, lezarvaUtc: kezdet.AddDays(2));
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Lezart, letrehozvaUtc: kezdet, lezarvaUtc: kezdet.AddDays(4));
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Folyamatban, letrehozvaUtc: kezdet);
        TesztKornyezet.UjBejelentes(adatbazis, BejelentesAllapot.Teves, letrehozvaUtc: kezdet, lezarvaUtc: kezdet.AddDays(20));
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new VezetoiController(adatbazis));

        var eredmeny = await vezerlo.Index(null, null);

        var kimutatas = Assert.IsType<VezetoiKimutatasNezet>(Assert.IsType<ViewResult>(eredmeny).Model);
        Assert.NotNull(kimutatas.AtlagosMegoldasiNap);
        Assert.Equal(3.0, kimutatas.AtlagosMegoldasiNap.Value, 3);
        Assert.Equal(4, kimutatas.OsszesUgy);
        Assert.Equal(2, kimutatas.LezartUgy);
    }

    [Fact(DisplayName = "Vezetői: időszak szűrő")]
    public async Task Vezetoi_IdoszakSzuro_CsakABeallitottIntervallumUgyeitSzamolja()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis, letrehozvaUtc: new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc));
        TesztKornyezet.UjBejelentes(adatbazis, letrehozvaUtc: new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc));
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new VezetoiController(adatbazis));

        var eredmeny = await vezerlo.Index(new DateTime(2026, 3, 1), new DateTime(2026, 3, 31));

        var kimutatas = Assert.IsType<VezetoiKimutatasNezet>(Assert.IsType<ViewResult>(eredmeny).Model);
        Assert.Equal(1, kimutatas.OsszesUgy);
    }

    [Fact(DisplayName = "Vezetői: export személyes adat nélkül")]
    public async Task Vezetoi_Export_NemTartalmazSzemelyesVagyBizalmasAdatot()
    {
        using var kornyezet = new TesztKornyezet();
        using var adatbazis = kornyezet.UjAdatbazis();
        TesztKornyezet.UjBejelentes(adatbazis, cim: "TitkosCimSzoveg", helyszin: "TitkosHelyszinSzoveg", kovetokod: "987654");
        var vezerlo = TesztKornyezet.VezerloBeallitasa(new VezetoiController(adatbazis));

        var eredmeny = await vezerlo.Export();

        var fajl = Assert.IsType<FileContentResult>(eredmeny);
        var szoveg = System.Text.Encoding.UTF8.GetString(fajl.FileContents);
        Assert.DoesNotContain("TitkosCimSzoveg", szoveg);
        Assert.DoesNotContain("TitkosHelyszinSzoveg", szoveg);
        Assert.DoesNotContain("987654", szoveg);

        using var dokumentum = JsonDocument.Parse(fajl.FileContents);
        var sor = dokumentum.RootElement.GetProperty("sorok").EnumerateArray().Single();
        var mezok = sor.EnumerateObject().Select(m => m.Name).OrderBy(n => n).ToArray();
        Assert.Equal(new[] { "allapot", "darab", "kategoria" }, mezok);
    }
}
