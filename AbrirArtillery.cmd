@echo off
setlocal
set "EDITOR=C:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe"
if defined UNITY_EDITOR set "EDITOR=%UNITY_EDITOR%"
if not exist "%EDITOR%" (
    echo No se encontro Unity 2022.3.62f3. Abre el proyecto desde Unity Hub.
    pause
    exit /b 1
)
start "" "%EDITOR%" -projectPath "%~dp0." --burst-disable-compilation
