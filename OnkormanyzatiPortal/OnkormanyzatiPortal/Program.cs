// Program: az alkalmazás indulása. Beállítja a szolgáltatásokat, frissíti az adatbázist, létrehozza a szerepköröket és betölti a mintaadatot.
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnkormanyzatiPortal.Data;
using OnkormanyzatiPortal.Models;

var builder = WebApplication.CreateBuilder(args);

// Szolgáltatások: adatbázis, belépés, nézetek.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = !builder.Environment.IsDevelopment())
    .AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<IdentityHibaLeiro>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Kérések feldolgozása.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // Éles módban: hibaoldal és HSTS.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// Indulás: adatbázis frissítése, szerepkörök, mintaadat, fejlesztői fiókbeállítások.
using (var scope = app.Services.CreateScope())
{
    if (app.Environment.IsDevelopment())
    {
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    }

    var szerepkorKezelo = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    foreach (var nev in new[] { "Ugyintezo", "Vegrehajto", "Vezeto" })
    {
        if (!await szerepkorKezelo.RoleExistsAsync(nev))
        {
            var eredmeny = await szerepkorKezelo.CreateAsync(new IdentityRole(nev));
            if (!eredmeny.Succeeded)
                throw new InvalidOperationException($"Nem sikerült létrehozni a szerepkört: {nev}");
        }
    }

    if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Fejlesztes:MintaAdatBetoltes"))
    {
        await MintaAdatBetoltes.Betolt(scope.ServiceProvider, app.Environment.ContentRootPath);
    }

    var email = app.Configuration["Fejlesztes:UgyintezoEmail"];

    if (app.Environment.IsDevelopment() && !string.IsNullOrWhiteSpace(email))
    {
        var felhasznaloKezelo = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var fiok = await felhasznaloKezelo.FindByEmailAsync(email);

        if (fiok is not null && !await felhasznaloKezelo.IsInRoleAsync(fiok, "Ugyintezo"))
        {
            var eredmeny = await felhasznaloKezelo.AddToRoleAsync(fiok, "Ugyintezo");
            if (!eredmeny.Succeeded)
                throw new InvalidOperationException("Nem sikerült kiosztani az ügyintézői szerepkört.");
        }
    }

    if (app.Environment.IsDevelopment())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var felhasznalok = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        var vezetoEmail = app.Configuration["Fejlesztes:VezetoEmail"];

        if (!string.IsNullOrWhiteSpace(vezetoEmail))
        {
            var vezeto = await felhasznalok.FindByEmailAsync(vezetoEmail);

            if (vezeto is not null && !await felhasznalok.IsInRoleAsync(vezeto, "Vezeto"))
            {
                var eredmeny = await felhasznalok.AddToRoleAsync(vezeto, "Vezeto");

                if (!eredmeny.Succeeded)
                    throw new InvalidOperationException("Nem sikerült kiosztani a vezetői szerepkört.");
            }
        }

        foreach (var beallitas in app.Configuration.GetSection("Fejlesztes:Vegrehajtok").GetChildren())
        {
            var vegrehajtoEmail = beallitas["Email"];
            if (string.IsNullOrWhiteSpace(vegrehajtoEmail))
                continue;

            var vegrehajto = await felhasznalok.FindByEmailAsync(vegrehajtoEmail);
            if (vegrehajto is null)
                continue;

            var szervezetId = beallitas.GetValue<int>("SzervezetId");
            if (!await db.Szervezetek.AnyAsync(s => s.Id == szervezetId))
                throw new InvalidOperationException($"Nem létezik a(z) {szervezetId} szervezet.");

            var tag = await db.SzervezetiTagok.FindAsync(vegrehajto.Id);
            if (tag is null)
            {
                db.SzervezetiTagok.Add(new SzervezetiTag
                {
                    FelhasznaloId = vegrehajto.Id,
                    SzervezetId = szervezetId
                });
            }
            else
            {
                tag.SzervezetId = szervezetId;
            }

            await db.SaveChangesAsync();

            if (!await felhasznalok.IsInRoleAsync(vegrehajto, "Vegrehajto"))
            {
                var eredmeny = await felhasznalok.AddToRoleAsync(vegrehajto, "Vegrehajto");
                if (!eredmeny.Succeeded)
                    throw new InvalidOperationException("Nem sikerült kiosztani a végrehajtói szerepkört.");
            }
        }
    }
}

app.Run();
