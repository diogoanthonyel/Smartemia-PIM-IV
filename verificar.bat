@echo off
title Verificador de dependencias do Smartemia
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0verificar.ps1"
set RESULTADO=%ERRORLEVEL%
if "%~1"=="" pause
exit /b %RESULTADO%
