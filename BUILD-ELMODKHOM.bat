@echo off
setlocal
cd /d "%~dp0ElModkhom.Web"
echo Building El Modkhom...
call "%~dp0STOP-ELMODKHOM.bat" /quiet
where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: Install the .NET 10 SDK first.
  pause
  exit /b 1
)
dotnet restore
if errorlevel 1 goto failed
dotnet build
if errorlevel 1 goto failed
echo.
echo BUILD COMPLETED.
pause
exit /b 0
:failed
echo.
echo BUILD FAILED. Read the errors above.
pause
exit /b 1
