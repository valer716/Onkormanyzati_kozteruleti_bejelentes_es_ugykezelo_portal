# Inditas.ps1: lépésenként elindítja a portált, megkérdezi az adatbázis nullázását, q vagy Ctrl+C leállítja.
$ErrorActionPreference = 'Stop'
$gyoker = $PSScriptRoot
$projektMappa = Join-Path $gyoker 'OnkormanyzatiPortal\OnkormanyzatiPortal'
$cim = 'http://localhost:5131'
$adatbazisPeldany = 'mssqllocaldb'
$localDbIndultMiattam = $false
$szerver = $null
$kezelhetoBillentyuzet = -not [Console]::IsInputRedirected

function Lepes($szam, $szoveg) {
    Write-Host ''
    Write-Host "[$szam/6] $szoveg" -ForegroundColor Cyan
}

function Kesz($szoveg) {
    Write-Host "      $szoveg" -ForegroundColor Green
}

function AdatbazisTorlese($nev) {
    $kapcsolat = New-Object System.Data.SqlClient.SqlConnection 'Server=(localdb)\mssqllocaldb;Database=master;Trusted_Connection=True'
    $kapcsolat.Open()
    try {
        $parancs = $kapcsolat.CreateCommand()
        $parancs.CommandText = "IF DB_ID(N'$nev') IS NOT NULL BEGIN ALTER DATABASE [$nev] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$nev]; END"
        $parancs.ExecuteNonQuery() | Out-Null
    }
    finally {
        $kapcsolat.Close()
    }
}

function Leallitas {
    Write-Host ''
    Write-Host 'Leallitas...' -ForegroundColor Yellow

    if ($script:szerver -and -not $script:szerver.HasExited) {
        & taskkill /PID $script:szerver.Id /T /F | Out-Null
        Kesz 'A webszerver leallt.'
    }

    & dotnet build-server shutdown 2>&1 | Out-Null
    Kesz 'A forditoszerverek leallitva.'

    if ($script:localDbIndultMiattam) {
        & sqllocaldb stop $adatbazisPeldany 2>&1 | Out-Null
        Kesz 'Az adatbazis-peldany leallt.'
    }

    Write-Host 'Minden leallt. A bongeszolapot zard be kezzel.' -ForegroundColor Yellow
}

Write-Host '=== Onkormanyzati kozteruleti bejelento- es ugykezelo portal ===' -ForegroundColor White
Write-Host 'ASP.NET Core MVC, EF Core, SQL Server LocalDB, Identity, Bootstrap, Leaflet, Chart.js'

try {
    Lepes 1 'Eszkozok ellenorzese'
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw 'A .NET SDK nem talalhato. Telepitsd a .NET 10 SDK-t.'
    }
    $dotnetVerzio = (& dotnet --version).Trim()
    if ([int]($dotnetVerzio.Split('.')[0]) -lt 10) {
        throw "A .NET SDK verzioja $dotnetVerzio, legalabb 10 kell."
    }
    Kesz ".NET SDK: $dotnetVerzio"

    if (-not (Get-Command sqllocaldb -ErrorAction SilentlyContinue)) {
        throw 'A SQL Server LocalDB nem talalhato. Telepitsd a SQL Server Express LocalDB-t.'
    }
    Kesz 'SQL Server LocalDB: megtalalva'

    Lepes 2 'Adatbazis-peldany inditasa'
    $peldanyAdat = (& sqllocaldb info $adatbazisPeldany) -join ' '
    if ($peldanyAdat -notmatch 'Running') {
        & sqllocaldb start $adatbazisPeldany | Out-Null
        $localDbIndultMiattam = $true
        Kesz "A(z) $adatbazisPeldany peldany elindult."
    }
    else {
        Kesz "A(z) $adatbazisPeldany peldany mar futott."
    }

    Write-Host ''
    $valasz = ''
    if ($kezelhetoBillentyuzet) {
        $valasz = "$(Read-Host '      Adatbazis nullazasa? Minden adat torlodik, a mintaadat ujra betoltodik. (i = igen, Enter = nem)')"
    }
    if ($valasz.Trim().ToLower() -eq 'i') {
        AdatbazisTorlese 'OnkormanyzatiPortal'
        Kesz 'Az adatbazis torolve, az indulaskor ujra letrejon.'
    }
    else {
        Kesz 'Az adatbazis marad, a korabbi adatok megmaradnak.'
    }

    Lepes 3 'Port ellenorzese'
    $foglalt = Get-NetTCPConnection -LocalPort 5131 -State Listen -ErrorAction SilentlyContinue
    if ($foglalt) {
        throw 'Az 5131-es port foglalt. Zard be a korabban elinditott portalt, majd inditsd ujra.'
    }
    Kesz 'Az 5131-es port szabad.'

    Lepes 4 'A projekt felepitese'
    Write-Host '      Controllers  - a kerelmeket kezelo osztalyok (bejelentes, munkafeladat, vezetoi)'
    Write-Host '      Models       - az adatok osztalyai (bejelentes, naplo, reszfeladat, szervezet)'
    Write-Host '      Views        - a megjeleno oldalak (Razor sablonok)'
    Write-Host '      Data         - adatbazis-kapcsolat, migraciok, mintaadat-betoltes'
    Write-Host '      Areas/Identity - bejelentkezes es regisztracio'
    Write-Host '      wwwroot      - stilusok, kepek, kliensoldali szkriptek'
    & dotnet build $projektMappa --nologo -v quiet
    if ($LASTEXITCODE -ne 0) {
        throw 'A forditas nem sikerult.'
    }
    Kesz 'A forditas kesz.'

    Lepes 5 'A webszerver inditasa (adatbazis frissites, szerepkorok, mintaadatok)'
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_URLS = $cim
    ${env:Logging__LogLevel__Microsoft.EntityFrameworkCore} = 'Warning'
    $szerver = Start-Process -FilePath 'dotnet' `
        -ArgumentList "run --project `"$projektMappa`" --no-build --no-launch-profile" `
        -NoNewWindow -PassThru

    $keszIdo = (Get-Date).AddSeconds(180)
    $elindult = $false
    while ((Get-Date) -lt $keszIdo -and -not $szerver.HasExited) {
        try {
            Invoke-WebRequest -Uri $cim -UseBasicParsing -TimeoutSec 3 | Out-Null
            $elindult = $true
            break
        }
        catch {
            Start-Sleep -Seconds 2
        }
    }
    if (-not $elindult) {
        throw 'A webszerver nem indult el idoben. Nezd meg a fenti hibauzeneteket.'
    }
    Kesz "A webszerver fut: $cim"

    Lepes 6 'Bongeszo megnyitasa'
    Start-Process $cim
    Kesz 'Megnyitva.'

    Write-Host ''
    Write-Host 'Kesz. A leallitashoz nyomd meg a  q  billentyut vagy a  Ctrl+C  kombinaciot.' -ForegroundColor White

    if ($kezelhetoBillentyuzet) {
        [Console]::TreatControlCAsInput = $true
    }
    while (-not $szerver.HasExited) {
        if ($kezelhetoBillentyuzet -and [Console]::KeyAvailable) {
            $billentyu = [Console]::ReadKey($true)
            $ctrlC = ($billentyu.Key -eq 'C') -and (($billentyu.Modifiers -band [ConsoleModifiers]::Control) -ne 0)
            if ($billentyu.Key -eq 'Q' -or $ctrlC) {
                break
            }
        }
        Start-Sleep -Milliseconds 200
    }

    if ($szerver.HasExited) {
        Write-Host 'A webszerver leallt.' -ForegroundColor Red
    }
}
catch {
    Write-Host ''
    Write-Host "HIBA: $($_.Exception.Message)" -ForegroundColor Red
}
finally {
    if ($kezelhetoBillentyuzet) {
        [Console]::TreatControlCAsInput = $false
    }
    Leallitas
}

if ($kezelhetoBillentyuzet) {
    Write-Host ''
    Read-Host 'Nyomj Entert a kilepeshez' | Out-Null
}
