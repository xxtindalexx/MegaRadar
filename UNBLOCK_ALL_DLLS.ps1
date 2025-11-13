# Unblock all DLL files for MegaRadar Plugin
# Right-click this file and choose "Run with PowerShell"

Write-Host "====================================" -ForegroundColor Cyan
Write-Host "MegaRadar DLL Unblock Utility" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# Get the directory where this script is located
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path

# Find all DLL files in the current directory
$dllFiles = Get-ChildItem -Path $scriptPath -Filter "*.dll" -Recurse

if ($dllFiles.Count -eq 0) {
    Write-Host "No DLL files found in: $scriptPath" -ForegroundColor Yellow
    Write-Host "Make sure this script is in the same folder as MegaRadar.dll" -ForegroundColor Yellow
    pause
    exit
}

Write-Host "Found $($dllFiles.Count) DLL file(s):" -ForegroundColor Green
Write-Host ""

foreach ($dll in $dllFiles) {
    Write-Host "  - $($dll.Name)" -ForegroundColor White
}

Write-Host ""
Write-Host "Unblocking files..." -ForegroundColor Yellow
Write-Host ""

$unblocked = 0
$errors = 0

foreach ($dll in $dllFiles) {
    try {
        Unblock-File -Path $dll.FullName -ErrorAction Stop
        Write-Host "[OK] $($dll.Name)" -ForegroundColor Green
        $unblocked++
    }
    catch {
        Write-Host "[FAIL] $($dll.Name) - $($_.Exception.Message)" -ForegroundColor Red
        $errors++
    }
}

Write-Host ""
Write-Host "====================================" -ForegroundColor Cyan
Write-Host "Results:" -ForegroundColor Cyan
Write-Host "  Unblocked: $unblocked" -ForegroundColor Green
Write-Host "  Errors: $errors" -ForegroundColor $(if ($errors -gt 0) { "Red" } else { "Green" })
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

if ($errors -eq 0) {
    Write-Host "All DLL files have been unblocked successfully!" -ForegroundColor Green
    Write-Host "You can now copy MegaRadar.dll to your Decal plugins folder and register it." -ForegroundColor White
} else {
    Write-Host "Some files could not be unblocked. Try running this script as Administrator." -ForegroundColor Yellow
}

Write-Host ""
pause
