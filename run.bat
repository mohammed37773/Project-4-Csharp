@echo off
echo ============================================
echo  RestaurantOS — Build and Run
echo ============================================
cd /d "%~dp0RestaurantOS"
echo Restoring packages...
dotnet restore
echo.
echo Building and starting...
dotnet run
pause
