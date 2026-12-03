@echo off
rem Tesztek futtatása
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Tesztek.ps1"
pause
