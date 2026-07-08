@echo off
setlocal

cd /d "%~dp0"

set "DOTNET_CLI_HOME=%CD%\.dotnet-home"
set "DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1"
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"

if not exist "%DOTNET_CLI_HOME%\.dotnet\tools" (
    mkdir "%DOTNET_CLI_HOME%\.dotnet\tools"
)

echo Iniciando servidor en http://localhost:5000 ...
start "Parking Server" /D "%CD%\Parking.Server" cmd /k "dotnet run --property:UseSharedCompilation=false --urls http://0.0.0.0:5000"

timeout /t 4 /nobreak > nul

echo Iniciando cliente...
start "Parking Client" /D "%CD%\Parking.Client" cmd /k "dotnet run --property:UseSharedCompilation=false"

endlocal
