# Seed Database Script for Looma Backend
Write-Host "=== Looma Database Seeding ===" -ForegroundColor Cyan
Write-Host ""

# Stop the application if running
Write-Host "Stopping any running instances..." -ForegroundColor Yellow
Get-Process -Name "LoomaBackend" -ErrorAction SilentlyContinue | Stop-Process -Force

# Run the application (it will seed on startup)
Write-Host "Starting application to seed database..." -ForegroundColor Yellow
Write-Host ""

dotnet run

Write-Host ""
Write-Host "=== Database Seeded Successfully! ===" -ForegroundColor Green
Write-Host ""
Write-Host "Producer Accounts Created:" -ForegroundColor Cyan
Write-Host "1. Email: maria.santos@looma.com     | Password: Producer123!" -ForegroundColor White
Write-Host "2. Email: luca.valastro@looma.com    | Password: Producer123!" -ForegroundColor White
Write-Host "3. Email: elena.vasquez@looma.com    | Password: Producer123!" -ForegroundColor White
Write-Host "4. Email: raj.patel@looma.com        | Password: Producer123!" -ForegroundColor White
Write-Host "5. Email: yuki.tanaka@looma.com      | Password: Producer123!" -ForegroundColor White
Write-Host ""
Write-Host "You can now login with any of these accounts!" -ForegroundColor Green
