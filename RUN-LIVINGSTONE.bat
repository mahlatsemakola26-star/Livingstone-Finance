@echo off
cd /d "%~dp0"
echo ============================================
echo   LIVINGSTONE CHRISTIAN CHURCH FINANCE
echo   .NET 11 / SQLite
echo ============================================
echo.
dotnet --version >nul 2>&1
if errorlevel 1 (
  echo .NET SDK was not found.
  echo Install the .NET 11 SDK, then run this file again.
  echo Download: https://dotnet.microsoft.com/en-us/download/dotnet/11.0
  pause
  exit /b 1
)
echo Starting LivingStone and its SQLite database...
echo Keep this window open while using the system.
echo Chrome will open at http://localhost:5086
start "" /B cmd /c "timeout /t 5 >nul & start http://localhost:5086"
dotnet restore
if errorlevel 1 (
  echo Package restore failed. Check your internet connection and .NET 11 installation.
  pause
  exit /b 1
)
dotnet run
pause
