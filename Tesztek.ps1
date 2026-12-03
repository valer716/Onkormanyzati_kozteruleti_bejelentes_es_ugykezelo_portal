# Tesztek futtatása, eredmények listája
$ErrorActionPreference = 'Stop'
$projekt = Join-Path $PSScriptRoot 'OnkormanyzatiPortal\OnkormanyzatiPortal.Tests'
$eredmenyMappa = Join-Path ([IO.Path]::GetTempPath()) 'portal-tesztek'
$eredmenyFajl = Join-Path $eredmenyMappa 'eredmeny.trx'

$csoportNevek = @{
    BejelentesLetrehozasTesztek  = 'Beküldés, fotó'
    KovetesTesztek               = 'Követés, értékelés'
    UgyintezoiFolyamatTesztek    = 'Ügyintézés, lista'
    VegrehajtasEsLezarasTesztek  = 'Végrehajtás, lezárás'
    JogosultsagEsKimutatasTesztek = 'Jogosultság, vezetői kimutatás'
}

function OlvashatoNev($nev) {
    $reszek = $nev.Split('_') | ForEach-Object { ($_ -creplace '(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])', ' ').ToLower() }
    $szoveg = $reszek -join ' - '
    return $szoveg.Substring(0, 1).ToUpper() + $szoveg.Substring(1)
}

if (Get-NetTCPConnection -LocalPort 5131 -State Listen -ErrorAction SilentlyContinue) {
    Write-Host 'Az oldal fut. Előbb állítsd le.'
    exit 1
}

Write-Host 'Tesztek fordítása és futtatása'
if (Test-Path $eredmenyFajl) {
    Remove-Item $eredmenyFajl
}
$kimenet = & dotnet test $projekt --nologo -v quiet --logger 'trx;LogFileName=eredmeny.trx' --results-directory $eredmenyMappa 2>&1
if (-not (Test-Path $eredmenyFajl)) {
    $kimenet | Where-Object { "$_" -match 'error' } | ForEach-Object { Write-Host "$_" }
    Write-Host 'Fordítási hiba'
    exit 1
}

[xml]$xml = Get-Content $eredmenyFajl -Raw -Encoding UTF8
$osztalyok = @{}
foreach ($teszt in $xml.TestRun.TestDefinitions.UnitTest) {
    $osztalyok[$teszt.id] = @{
        Osztaly = $teszt.TestMethod.className.Split('.')[-1]
        Muvelet = $teszt.TestMethod.name
    }
}

$sorok = foreach ($eredmeny in $xml.TestRun.Results.UnitTestResult) {
    [pscustomobject]@{
        Osztaly = $osztalyok[$eredmeny.testId].Osztaly
        Muvelet = $osztalyok[$eredmeny.testId].Muvelet
        Sikeres = $eredmeny.outcome -eq 'Passed'
    }
}

foreach ($csoport in ($sorok | Group-Object Osztaly | Sort-Object Name)) {
    Write-Host ''
    Write-Host $csoportNevek[$csoport.Name]
    foreach ($muvelet in ($csoport.Group | Group-Object Muvelet | Sort-Object Name)) {
        $jel = if ($muvelet.Group.Sikeres -contains $false) { 'HIBA' } else { 'OK  ' }
        $darab = if ($muvelet.Count -gt 1) { " ($($muvelet.Count) eset)" } else { '' }
        Write-Host "$jel  $(OlvashatoNev $muvelet.Name)$darab"
    }
}

$hibas = @($sorok | Where-Object { -not $_.Sikeres }).Count
Write-Host ''
Write-Host "Összesen: $(@($sorok).Count), sikeres: $(@($sorok).Count - $hibas), hibás: $hibas"
if ($hibas -gt 0) {
    exit 1
}
