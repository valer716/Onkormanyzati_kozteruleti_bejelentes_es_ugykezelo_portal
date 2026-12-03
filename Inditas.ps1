# Portál indítása, leállítása
$ErrorActionPreference = 'Stop'
$projektMappa = Join-Path $PSScriptRoot 'OnkormanyzatiPortal\OnkormanyzatiPortal'
$cim = 'http://localhost:5131'
$adatbazisPeldany = 'mssqllocaldb'
$localDbIndultMiattam = $false
$szerver = $null
$hiba = $false
$kezelhetoBillentyuzet = -not [Console]::IsInputRedirected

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

function AdatbazisElokeszitese($nev) {
    $mappa = Join-Path $PSScriptRoot 'adatbazis'
    $adatFajl = Join-Path $mappa "$nev.mdf"
    $naploFajl = Join-Path $mappa "${nev}_log.ldf"
    New-Item -ItemType Directory -Path $mappa -Force | Out-Null

    $csatolas = if (Test-Path -LiteralPath $adatFajl) { 'FOR ATTACH' } else { '' }
    $fajlok = "ON (NAME=N'$nev', FILENAME=N'$($adatFajl.Replace("'", "''"))')"
    if (Test-Path -LiteralPath $naploFajl) {
        $fajlok += ", (FILENAME=N'$($naploFajl.Replace("'", "''"))')"
    }
    elseif (-not $csatolas) {
        $fajlok += " LOG ON (NAME=N'${nev}_log', FILENAME=N'$($naploFajl.Replace("'", "''"))')"
    }

    $kapcsolat = New-Object System.Data.SqlClient.SqlConnection 'Server=(localdb)\mssqllocaldb;Database=master;Trusted_Connection=True'
    $kapcsolat.Open()
    try {
        $parancs = $kapcsolat.CreateCommand()
        $parancs.CommandText = "SELECT DB_ID(N'$nev')"
        if ($parancs.ExecuteScalar() -is [DBNull]) {
            $parancs.CommandText = "CREATE DATABASE [$nev] $fajlok $csatolas"
            $parancs.ExecuteNonQuery() | Out-Null
        }
    }
    finally {
        $kapcsolat.Close()
    }
}

function NullazasKerese {
    Write-Host 'Adatbázis nullázása? Írd be: igen (5 mp)'
    $beirt = ''
    $hatarido = (Get-Date).AddSeconds(5)
    while ((Get-Date) -lt $hatarido) {
        if ([Console]::KeyAvailable) {
            $billentyu = [Console]::ReadKey($true)
            if ($billentyu.Key -eq 'Enter') {
                break
            }
            if ($billentyu.Key -eq 'Backspace') {
                if ($beirt.Length -gt 0) {
                    $beirt = $beirt.Substring(0, $beirt.Length - 1)
                    Write-Host -NoNewline "`b `b"
                }
            }
            else {
                $beirt += $billentyu.KeyChar
                Write-Host -NoNewline $billentyu.KeyChar
            }
        }
        else {
            Start-Sleep -Milliseconds 50
        }
    }
    Write-Host ''
    return $beirt.Trim().ToLower() -eq 'igen'
}

function Leallitas {
    Write-Host ''
    Write-Host 'Leállítás'

    if ($script:szerver -and -not $script:szerver.HasExited) {
        & taskkill /PID $script:szerver.Id /T /F | Out-Null
    }

    & dotnet build-server shutdown 2>&1 | Out-Null

    if ($script:localDbIndultMiattam) {
        & sqllocaldb stop $adatbazisPeldany 2>&1 | Out-Null
    }

    Write-Host 'Leállt'
}

Write-Host 'Önkormányzati bejelentő portál'
Write-Host ''

try {
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw 'Hiányzik a .NET 10 SDK'
    }
    if ([int](((& dotnet --version).Trim()).Split('.')[0]) -lt 10) {
        throw 'Hiányzik a .NET 10 SDK'
    }
    if (-not (Get-Command sqllocaldb -ErrorAction SilentlyContinue)) {
        throw 'Hiányzik a SQL Server LocalDB'
    }
    if (Get-NetTCPConnection -LocalPort 5131 -State Listen -ErrorAction SilentlyContinue) {
        throw 'A portál már fut'
    }

    Write-Host 'Adatbázis indítása (SQL Server LocalDB)'
    if (((& sqllocaldb info $adatbazisPeldany) -join ' ') -notmatch 'Running') {
        & sqllocaldb start $adatbazisPeldany | Out-Null
        $localDbIndultMiattam = $true
    }

    if ($kezelhetoBillentyuzet -and (NullazasKerese)) {
        AdatbazisTorlese 'OnkormanyzatiPortal'
        foreach ($fajl in 'OnkormanyzatiPortal.mdf', 'OnkormanyzatiPortal_log.ldf') {
            Remove-Item -LiteralPath (Join-Path $PSScriptRoot "adatbazis\$fajl") -ErrorAction SilentlyContinue
        }
        Write-Host 'Adatbázis törölve'
    }
    else {
        Write-Host 'Adatok megmaradnak'
    }
    AdatbazisElokeszitese 'OnkormanyzatiPortal'

    Write-Host 'Program fordítása'
    $forditas = & dotnet build $projektMappa --nologo -v quiet -clp:ErrorsOnly
    if ($LASTEXITCODE -ne 0) {
        $forditas | Where-Object { "$_" -match 'error' } | ForEach-Object { Write-Host "$_" }
        throw 'Fordítási hiba'
    }

    Write-Host 'Webszerver indítása (adatbázis frissítése, mintaadatok)'
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_URLS = $cim
    $env:Logging__LogLevel__Default = 'Warning'
    ${env:Logging__LogLevel__Microsoft.Hosting.Lifetime} = 'Warning'
    ${env:Logging__LogLevel__Microsoft.EntityFrameworkCore} = 'Warning'
    ${env:Logging__LogLevel__Microsoft.AspNetCore.HttpsPolicy} = 'Error'
    $szerver = Start-Process -FilePath 'dotnet' `
        -ArgumentList "run --project `"$projektMappa`" --no-build --no-launch-profile" `
        -NoNewWindow -PassThru

    $hatarido = (Get-Date).AddSeconds(180)
    $elindult = $false
    while ((Get-Date) -lt $hatarido -and -not $szerver.HasExited) {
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
        throw 'A webszerver nem indult el'
    }

    Start-Process $cim
    Write-Host ''
    Write-Host "Fut: $cim"
    Write-Host 'Leállítás: q vagy Ctrl+C'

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
}
catch {
    $hiba = $true
    Write-Host ''
    Write-Host "Hiba: $($_.Exception.Message)"
}
finally {
    if ($kezelhetoBillentyuzet) {
        [Console]::TreatControlCAsInput = $false
    }
    Leallitas
}

if ($hiba -and $kezelhetoBillentyuzet) {
    Read-Host 'Enter: kilépés' | Out-Null
}
