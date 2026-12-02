@echo off
rem Tesztek.bat: lefuttatja az automata teszteket, közben az oldal nem futhat.
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo A .NET SDK nem talalhato. Telepitsd a .NET 10 SDK-t.
    pause
    exit /b 1
)

netstat -ano | findstr ":5131 " | findstr "LISTENING" >nul
if not errorlevel 1 (
    echo Az oldal most fut, ezert a tesztek nem fordithatok ujra.
    echo Allitsd le az oldalt a futo ablakban a q billentyuvel, majd inditsd ujra a teszteket.
    pause
    exit /b 1
)

echo Tesztek futtatasa...
echo.
dotnet test OnkormanyzatiPortal\OnkormanyzatiPortal.Tests --nologo -v quiet
echo.
if errorlevel 1 (
    echo Van hibas teszt, lasd fent.
) else (
    echo Minden teszt sikeres.
)
echo.
pause
