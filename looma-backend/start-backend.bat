@echo off
echo ========================================
echo   Looma Backend - Starting Server
echo ========================================
echo.
echo Backend will start on: http://localhost:5297
echo Swagger UI: http://localhost:5297/swagger
echo.
echo Press Ctrl+C to stop the server
echo.
cd /d "%~dp0"
dotnet run
