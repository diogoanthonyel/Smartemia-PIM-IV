@echo off
title Desligando o Smartemia
echo Desligando o Smartemia...

taskkill /IM Smartemia.Api.exe /F >nul 2>&1
taskkill /IM Smartemia.Admin.exe /F >nul 2>&1
taskkill /IM Smartemia.Portal.exe /F >nul 2>&1

powershell -NoProfile -Command "Get-NetTCPConnection -LocalPort 5080,5090,5100,8123,8124,8125 -State Listen -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique | ForEach-Object { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue }"
taskkill /FI "WINDOWTITLE eq Smartemia*" /T /F >nul 2>&1

docker stop smartemia-sql >nul 2>&1

echo Pronto. O banco de dados foi parado e os dados continuam salvos.
if "%~1"=="" pause
