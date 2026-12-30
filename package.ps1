# Builds the Thunderstore package: dist\Slingshot-<version>.zip
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$version = ([xml](Get-Content Slingshot.csproj)).Project.PropertyGroup.Version
$manifest = Get-Content thunderstore\manifest.json -Raw | ConvertFrom-Json
if ($manifest.version_number -ne $version) { throw "manifest.json says $($manifest.version_number), Slingshot.csproj says $version" }
if (-not (Test-Path thunderstore\icon.png)) { throw 'thunderstore\icon.png is missing (256x256 PNG)' }

dotnet build Slingshot.csproj -c Release -o dist\build
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

$zip = "dist\Slingshot-$version.zip"
Compress-Archive -Force -DestinationPath $zip -Path dist\build\Slingshot.dll, thunderstore\manifest.json, thunderstore\icon.png, README.md, CHANGELOG.md, LICENSE
Write-Host "Package ready: $zip"
