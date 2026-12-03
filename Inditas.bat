@echo off
rem Portál indítása
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Inditas.ps1"
