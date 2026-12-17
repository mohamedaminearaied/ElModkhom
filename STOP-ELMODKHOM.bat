@echo off
rem Stops any running El Modkhom process (PowerShell is used here only to stop it).
echo Stopping El Modkhom...
powershell -NoProfile -Command "Get-Process ElModkhom.Web -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue; Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -like '*ElModkhom.Web*' -and $_.ProcessId -ne $PID } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }"
timeout /t 2 /nobreak >nul
tasklist | find /i "ElModkhom.Web" >nul
if not errorlevel 1 (
  echo.
  echo WARNING: a process named ElModkhom.Web is still listed and Windows refuses to close it.
  echo Close VS Code / Visual Studio / terminals that started it, or restart the PC once.
) else (
  echo El Modkhom is stopped.
)
if /i not "%~1"=="/quiet" pause
exit /b 0
