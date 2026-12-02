// TesztKornyezet: közös segédek a tesztekhez. Memóriában futó adatbázis, vezérlő beállítása, minta adatok.
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OnkormanyzatiPortal.Data;
using OnkormanyzatiPortal.Models;

namespace OnkormanyzatiPortal.Tests;

public sealed class TesztKornyezet : IDisposable
{
    private readonly SqliteConnection kapcsolat;

    public TesztKornyezet()
    {
        kapcsolat = new SqliteConnection("DataSource=:memory:");
        kapcsolat.Open();

        using var adatbazis = UjAdatbazis();
        adatbazis.Database.EnsureCreated();
    }

    public ApplicationDbContext UjAdatbazis()
    {
        var beallitasok = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(kapcsolat)
            .Options;

        return new ApplicationDbContext(beallitasok);
    }

    public void Dispose()
    {
        kapcsolat.Dispose();
    }

    public static T VezerloBeallitasa<T>(T vezerlo, string felhasznaloId = "teszt-felhasznalo") where T : Controller
    {
        var azonosito = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, felhasznaloId) },
            "Teszt");

        var httpKontextus = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(azonosito)
        };

        vezerlo.ControllerContext = new ControllerContext
        {
            HttpContext = httpKontextus
        };

        vezerlo.TempData = new TempDataDictionary(httpKontextus, new UresTempDataSzolgaltato());
        return vezerlo;
    }

    public static Bejelentes UjBejelentes(
        ApplicationDbContext adatbazis,
        BejelentesAllapot allapot = BejelentesAllapot.Uj,
        BejelentesKategoria kategoria = BejelentesKategoria.Uthiba,
        DateTime? hatarido = null,
        string? kovetokod = null,
        DateTime? letrehozvaUtc = null,
        DateTime? lezarvaUtc = null,
        string cim = "Teszt cim",
        string helyszin = "Gyor, Teszt utca 1.")
    {
        var bejelentes = new Bejelentes
        {
            Cim = cim,
            Leiras = "Teszt leiras",
            Helyszin = helyszin,
            Kategoria = kategoria,
            Allapot = allapot,
            Hatarido = hatarido,
            Kovetokod = kovetokod,
            LetrehozvaUtc = letrehozvaUtc ?? DateTime.UtcNow,
            LezarvaUtc = lezarvaUtc,
            Szelesseg = 47.68,
            Hosszusag = 17.63
        };

        adatbazis.Bejelentesek.Add(bejelentes);
        adatbazis.SaveChanges();
        return bejelentes;
    }

    public static Reszfeladat UjReszfeladat(
        ApplicationDbContext adatbazis,
        int bejelentesAzonosito,
        int szervezetAzonosito = 1,
        bool elkeszult = false)
    {
        var reszfeladat = new Reszfeladat
        {
            BejelentesId = bejelentesAzonosito,
            SzervezetId = szervezetAzonosito,
            Cim = "Teszt feladat",
            Hatarido = DateTime.Today.AddDays(5),
            Elkeszult = elkeszult
        };

        adatbazis.Reszfeladatok.Add(reszfeladat);
        adatbazis.SaveChanges();
        return reszfeladat;
    }

    public static void VegrehajtoFelvetele(ApplicationDbContext adatbazis, string felhasznaloId, int szervezetAzonosito)
    {
        adatbazis.Users.Add(new IdentityUser { Id = felhasznaloId, UserName = felhasznaloId });
        adatbazis.SzervezetiTagok.Add(new SzervezetiTag
        {
            FelhasznaloId = felhasznaloId,
            SzervezetId = szervezetAzonosito
        });
        adatbazis.SaveChanges();
    }

    public static IFormFile UjFeltoltottFajl(byte[] tartalom, string fajlnev = "kep.jpg")
    {
        return new FormFile(new MemoryStream(tartalom), 0, tartalom.Length, "foto", fajlnev);
    }

    public static byte[] ErvenyesJpegBajtok()
    {
        return new byte[] { 255, 216, 255, 224, 0, 16, 74, 70, 73, 70, 0, 1, 255, 217 };
    }

    public static byte[] ErvenyesPngBajtok()
    {
        return new byte[] { 137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 0 };
    }
}

public class UresTempDataSzolgaltato : ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(HttpContext context)
    {
        return new Dictionary<string, object>();
    }

    public void SaveTempData(HttpContext context, IDictionary<string, object> values)
    {
    }
}
