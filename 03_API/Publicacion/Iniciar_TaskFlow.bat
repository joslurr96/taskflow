@echo off
title Iniciar TaskFlow

cd /d "%~dp0"

echo ==========================================
echo          INICIANDO TASKFLOW
echo ==========================================
echo.

echo [1/2] Iniciando API REST...
start "TaskFlow API" /D "%~dp0Taskflow.Api" "TaskFlow.Api.exe"

echo Esperando al servidor...
timeout /t 5 /nobreak >nul

echo [2/2] Iniciando aplicacion de escritorio...
start "TaskFlow Desktop" /D "%~dp0Taskflow.Desktop" "TaskFlow.Desktop.exe"

echo.
echo TaskFlow iniciado correctamente.
exit
