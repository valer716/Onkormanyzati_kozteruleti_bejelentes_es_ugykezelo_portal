@echo off
rem Inditas.bat: elindítja az Inditas.ps1 szkriptet.
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Inditas.ps1"
