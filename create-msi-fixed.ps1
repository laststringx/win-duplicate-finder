# MSI Creator with WiX v4 compatibility
$AppName = "Duplicate File Finder"
$Publisher = "Laststringx"
$Version = "1.0.0"
$PublishDir = "bin\Release\Publish"
$OutputDir = "Output"
$SetupDir = "Setup"

Write-Host "Creating MSI installer for $AppName (WiX v4)..." -ForegroundColor Cyan

# Create WiX v4 compatible source
$WixContent = @"
<?xml version="1.0" encoding="UTF-8"?>
<Wix xmlns="http://wixtoolset.org/schemas/v4/wxs">
  <Package Name="$AppName" Language="1033" Version="$Version" 
           Manufacturer="$Publisher" UpgradeCode="{12345678-1234-5678-9ABC-123456789ABC}">
    
    <SummaryInformation Description="$AppName - Created with love by $Publisher" />
    
    <MajorUpgrade DowngradeErrorMessage="A newer version is already installed." />
    <MediaTemplate EmbedCab="yes" />
    
    <Feature Id="ProductFeature" Title="$AppName" Level="1">
      <ComponentGroupRef Id="ProductComponents" />
    </Feature>
    
    <StandardDirectory Id="ProgramFilesFolder">
      <Directory Id="INSTALLFOLDER" Name="$AppName" />
    </StandardDirectory>
    
    <StandardDirectory Id="ProgramMenuFolder">
      <Directory Id="ApplicationProgramsFolder" Name="$AppName"/>
    </StandardDirectory>
    
    <StandardDirectory Id="DesktopFolder" />
    
    <ComponentGroup Id="ProductComponents" Directory="INSTALLFOLDER">
      <Component Id="MainExecutable" Guid="{87654321-4321-1234-5678-210987654321}">
        <File Id="DuplicateFinderExe" Source="..\$PublishDir\DuplicateFinder.exe" />
        <Shortcut Id="StartMenuShortcut" Directory="ApplicationProgramsFolder" 
                  Name="$AppName" Description="Find and manage duplicate files" 
                  Target="[INSTALLFOLDER]DuplicateFinder.exe" />
        <Shortcut Id="DesktopShortcut" Directory="DesktopFolder" 
                  Name="$AppName" Description="Find and manage duplicate files" 
                  Target="[INSTALLFOLDER]DuplicateFinder.exe" />
      </Component>
      <Component Id="ReadmeFile" Guid="{11111111-2222-3333-4444-555555555555}">
        <File Id="ReadmeMd" Source="..\README.md" />
      </Component>
    </ComponentGroup>
    
    <Property Id="ARPPRODUCTICON" Value="DuplicateFinderExe" />
    <Property Id="ARPHELPLINK" Value="https://github.com/laststringx" />
    <Property Id="ARPNOMODIFY" Value="1" />
  </Package>
</Wix>
"@

# Ensure directories exist
New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
New-Item -ItemType Directory -Path $SetupDir -Force | Out-Null

# Save WiX source
$WixFile = Join-Path $SetupDir "Setup.wxs"
$WixContent | Out-File -FilePath $WixFile -Encoding UTF8

Write-Host "WiX v4 source file created: $WixFile" -ForegroundColor Green

# Build MSI
try {
    Write-Host "Building MSI installer with WiX v4..." -ForegroundColor Yellow
    $MsiPath = Join-Path $OutputDir "DuplicateFinderSetup.msi"
    
    Push-Location $SetupDir
    wix build Setup.wxs -o "..\$MsiPath" -v
    Pop-Location
    
    if (Test-Path $MsiPath) {
        $FileSize = [math]::Round((Get-Item $MsiPath).Length / 1MB, 2)
        Write-Host "MSI installer created successfully!" -ForegroundColor Green
        Write-Host "File: $MsiPath ($FileSize MB)" -ForegroundColor White
        Write-Host "You can now install the application using this MSI file" -ForegroundColor Cyan
        
        # Show installation instructions
        Write-Host ""
        Write-Host "Installation Instructions:" -ForegroundColor Yellow
        Write-Host "1. Double-click $MsiPath to start installation" -ForegroundColor White
        Write-Host "2. Follow the installation wizard" -ForegroundColor White
        Write-Host "3. The app will be installed to Program Files and shortcuts created" -ForegroundColor White
        Write-Host "4. Use Add/Remove Programs to uninstall if needed" -ForegroundColor White
    }
} 
catch {
    Write-Host "MSI creation failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Portable ZIP package is available as alternative" -ForegroundColor Yellow
}