@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0SETUP-AND-RUN.ps1"
if errorlevel 1 (
  echo.
  echo Setup or startup failed. Read the error above.
  pause
)
