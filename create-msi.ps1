# Simple MSI Creator for Duplicate File Finder
# This script creates an MSI installer using available Windows tools

$AppName = "Duplicate File Finder"
$Publisher = "Laststringx"
$Version = "1.0.0"
$PublishDir = "bin\Release\Publish"
$OutputDir = "Output"
$SetupDir = "Setup"

# Create directories
New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
New-Item -ItemType Directory -Path $SetupDir -Force | Out-Null

Write-Host "Creating MSI installer for $AppName..." -ForegroundColor Cyan

# Create a simple WiX source file that should work
$WixContent = @"
<?xml version="1.0" encoding="UTF-8"?>
<Wix xmlns="http://schemas.microsoft.com/wix/2006/wi">
  <Product Id="*" Name="$AppName" Language="1033" Version="$Version" 
           Manufacturer="$Publisher" UpgradeCode="{12345678-1234-5678-9ABC-123456789ABC}">
    
    <Package InstallerVersion="200" Compressed="yes" InstallScope="perMachine" 
             Description="$AppName - Created with love by $Publisher" />
    
    <MajorUpgrade DowngradeErrorMessage="A newer version is already installed." />
    <MediaTemplate EmbedCab="yes" />
    
    <Feature Id="ProductFeature" Title="$AppName" Level="1">
      <ComponentGroupRef Id="ProductComponents" />
    </Feature>
    
    <Directory Id="TARGETDIR" Name="SourceDir">
      <Directory Id="ProgramFilesFolder">
        <Directory Id="INSTALLFOLDER" Name="$AppName" />
      </Directory>
      <Directory Id="ProgramMenuFolder">
        <Directory Id="ApplicationProgramsFolder" Name="$AppName"/>
      </Directory>
      <Directory Id="DesktopFolder" Name="Desktop"/>
    </Directory>
    
    <ComponentGroup Id="ProductComponents" Directory="INSTALLFOLDER">
      <Component Id="MainExecutable" Guid="{87654321-4321-1234-5678-210987654321}">
        <File Id="DuplicateFinderExe" Source="$PublishDir\DuplicateFinder.exe" KeyPath="yes">
          <Shortcut Id="StartMenuShortcut" Directory="ApplicationProgramsFolder" 
                    Name="$AppName" Description="Find and manage duplicate files" 
                    WorkingDirectory="INSTALLFOLDER" />
          <Shortcut Id="DesktopShortcut" Directory="DesktopFolder" 
                    Name="$AppName" Description="Find and manage duplicate files" 
                    WorkingDirectory="INSTALLFOLDER" />
        </File>
      </Component>
      <Component Id="ReadmeFile" Guid="{11111111-2222-3333-4444-555555555555}">
        <File Id="ReadmeMd" Source="README.md" KeyPath="yes" />
      </Component>
    </ComponentGroup>
    
    <Property Id="ARPPRODUCTICON" Value="DuplicateFinderExe" />
    <Property Id="ARPHELPLINK" Value="https://github.com/laststringx" />
    <Property Id="ARPNOMODIFY" Value="1" />
  </Product>
</Wix>
"@

# Save WiX source
$WixFile = Join-Path $SetupDir "Setup.wxs"
$WixContent | Out-File -FilePath $WixFile -Encoding UTF8

Write-Host "WiX source file created: $WixFile" -ForegroundColor Green

# Try to install WiX toolset via dotnet tool
try {
    Write-Host "Installing WiX toolset..." -ForegroundColor Yellow
    dotnet tool install --global wix --version 4.0.5 2>$null
    Write-Host "WiX toolset installed successfully" -ForegroundColor Green
} catch {
    Write-Host "WiX may already be installed or installation failed" -ForegroundColor Yellow
}

# Try to build MSI
try {
    Write-Host "Building MSI installer..." -ForegroundColor Yellow
    $MsiPath = Join-Path $OutputDir "DuplicateFinderSetup.msi"
    
    # Change to setup directory for relative paths to work
    Push-Location $SetupDir
    wix build Setup.wxs -o "..\$MsiPath"
    Pop-Location
    
    if (Test-Path $MsiPath) {
        $FileSize = [math]::Round((Get-Item $MsiPath).Length / 1MB, 2)
        Write-Host "✅ MSI installer created successfully!" -ForegroundColor Green
        Write-Host "   File: $MsiPath ($FileSize MB)" -ForegroundColor White
        return $true
    }
} catch {
    Write-Host "MSI creation failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Fallback: Create ZIP package
Write-Host "Creating ZIP package as fallback..." -ForegroundColor Yellow
$ZipPath = Join-Path $OutputDir "DuplicateFinderPortable.zip"

# Create a comprehensive ZIP package
$TempDir = Join-Path $env:TEMP "DuplicateFinderPackage"
if (Test-Path $TempDir) { Remove-Item $TempDir -Recurse -Force }
New-Item -ItemType Directory -Path $TempDir -Force | Out-Null

# Copy files to temp directory
Copy-Item "$PublishDir\*" $TempDir -Recurse
Copy-Item "README.md" $TempDir
Copy-Item "TestFiles" $TempDir -Recurse -ErrorAction SilentlyContinue

# Create installation instructions
$InstallInstructions = @"
# Duplicate File Finder - Portable Installation
Created with ❤ by Laststringx

## Installation Instructions:
1. Extract all files to your desired location (e.g., C:\Program Files\Duplicate File Finder)
2. Run DuplicateFinder.exe to start the application
3. Optionally, create shortcuts on your desktop or start menu

## Features:
- Find duplicate files using SHA256 hashing
- Image preview functionality
- Auto-delete duplicates feature
- Progress tracking and cancellation
- Watermarked with love by Laststringx

## System Requirements:
- Windows 10/11 (x64)
- .NET 8 Runtime (included in this package)

Enjoy finding those duplicates!
"@

$InstallInstructions | Out-File -FilePath (Join-Path $TempDir "INSTALLATION.txt") -Encoding UTF8

# Create the ZIP
Compress-Archive -Path "$TempDir\*" -DestinationPath $ZipPath -Force
Remove-Item $TempDir -Recurse -Force

$ZipSize = [math]::Round((Get-Item $ZipPath).Length / 1MB, 2)
Write-Host "✅ Portable ZIP package created!" -ForegroundColor Green
Write-Host "   File: $ZipPath ($ZipSize MB)" -ForegroundColor White

Write-Host "`n🎉 Package creation completed!" -ForegroundColor Cyan
Write-Host "   Created with ❤ by Laststringx" -ForegroundColor Gray