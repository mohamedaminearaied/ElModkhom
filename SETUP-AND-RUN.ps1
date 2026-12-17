$ErrorActionPreference = 'Stop'
$projectDir = Join-Path $PSScriptRoot 'ElModkhom.Web'
Set-Location $projectDir

Write-Host ''
Write-Host '==========================================' -ForegroundColor Cyan
Write-Host '   EL MODKHOM - LOCAL DEMO INSTALLATION' -ForegroundColor Cyan
Write-Host '==========================================' -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET 10 SDK was not found. Install the .NET 10 SDK, then run this script again.'
}
$version = (& dotnet --version).Trim()
if (-not $version.StartsWith('10.')) {
    Write-Warning "This project targets .NET 10. Detected SDK: $version"
}

Write-Host ''
Write-Host 'Before continuing:'
Write-Host '  1. Install and start MySQL Server on THIS computer.'
Write-Host '  2. Open Database\create-local-database.sql in MySQL Workbench and execute it.'
Write-Host '  3. Return here and enter the credentials for your own local MySQL account.'
Write-Host ''
$null = Read-Host 'Press Enter after creating el_modkhom_demo in MySQL Workbench'

$dbUser = Read-Host 'Local MySQL username (for example root)'
$securePassword = Read-Host 'Local MySQL password' -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
try { $dbPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr) }
finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr) }

if ([string]::IsNullOrWhiteSpace($dbUser)) { throw 'MySQL username cannot be empty.' }
# Credentials are stored in this user's .NET User Secrets, not in the project folder.
$escapedUser = $dbUser.Replace('\', '\\').Replace(';', '\;')
$escapedPassword = $dbPassword.Replace('\', '\\').Replace(';', '\;')
$connection = "Server=localhost;Port=3306;Database=el_modkhom_demo;User ID=$escapedUser;Password=$escapedPassword;"
& dotnet user-secrets set 'ConnectionStrings:DefaultConnection' $connection
if ($LASTEXITCODE -ne 0) { throw 'Could not save the local connection string in .NET User Secrets.' }

Write-Host ''
Write-Host 'Restoring NuGet packages...' -ForegroundColor Cyan
& dotnet restore
if ($LASTEXITCODE -ne 0) { throw 'Package restore failed.' }

Write-Host ''
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Write-Host 'Starting El Modkhom. First launch applies migrations and inserts the demo dataset...' -ForegroundColor Cyan
Write-Host 'Open http://localhost:5085 if the browser does not open automatically.' -ForegroundColor Green
& dotnet run --no-launch-profile --urls 'http://localhost:5085'
exit $LASTEXITCODE
