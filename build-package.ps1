# Build and Package Script for Duplicate File Finder
# Created with love by Laststringx

param(
    [string]$Configuration = "Release",
    [switch]$SkipBuild = $false,
    [switch]$SkipPublish = $false,
    [switch]$SkipInstaller = $false,
    [switch]$Clean = $false
)

$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

# Script variables
$ScriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Definition
$ProjectRoot = Split-Path -Parent $ScriptRoot
$ProjectFile = Join-Path $ProjectRoot "DuplicateFinder.csproj"
$InstallerDir = Join-Path $ProjectRoot "Installer"
$PublishDir = Join-Path $ProjectRoot "bin\$Configuration\net8.0-windows\win-x64\publish"
$OutputDir = Join-Path $ProjectRoot "Output"

Write-Host "===========================================" -ForegroundColor Cyan
Write-Host "  Duplicate File Finder - Build & Package" -ForegroundColor Cyan
Write-Host "  Created with ❤ by Laststringx" -ForegroundColor Cyan
Write-Host "===========================================" -ForegroundColor Cyan
Write-Host ""

# Function to check if command exists
function Test-Command($Command) {
    $null = Get-Command $Command -ErrorAction SilentlyContinue
    return $?
}

# Function to install WiX if not available
function Install-WixToolset {
    Write-Host "🔧 Installing WiX Toolset..." -ForegroundColor Yellow
    
    if (Test-Command "winget") {
        try {
            winget install --id Microsoft.WiXToolset --silent --accept-package-agreements --accept-source-agreements
            Write-Host "✅ WiX Toolset installed successfully via winget" -ForegroundColor Green
            return $true
        }
        catch {
            Write-Host "❌ Failed to install WiX via winget: $($_.Exception.Message)" -ForegroundColor Red
        }
    }
    
    Write-Host "💡 Please install WiX Toolset manually from: https://github.com/wixtoolset/wix3/releases" -ForegroundColor Yellow
    Write-Host "   Or use: dotnet tool install --global wix" -ForegroundColor Yellow
    return $false
}

# Clean previous builds
if ($Clean) {
    Write-Host "🧹 Cleaning previous builds..." -ForegroundColor Yellow
    
    $DirsToClean = @("bin", "obj", "Output")
    foreach ($Dir in $DirsToClean) {
        $FullPath = Join-Path $ProjectRoot $Dir
        if (Test-Path $FullPath) {
            Remove-Item $FullPath -Recurse -Force
            Write-Host "   Cleaned: $Dir" -ForegroundColor Gray
        }
    }
    Write-Host "✅ Cleanup completed" -ForegroundColor Green
}

# Create output directory
if (!(Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
}

# Step 1: Build the application
if (!$SkipBuild) {
    Write-Host "🔨 Building application..." -ForegroundColor Yellow
    
    try {
        dotnet build $ProjectFile -c $Configuration --nologo -v quiet
        Write-Host "✅ Build completed successfully" -ForegroundColor Green
    }
    catch {
        Write-Host "❌ Build failed: $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
}

# Step 2: Publish the application
if (!$SkipPublish) {
    Write-Host "📦 Publishing application..." -ForegroundColor Yellow
    
    try {
        dotnet publish $ProjectFile -c $Configuration -r win-x64 --self-contained true --nologo -v quiet -o $PublishDir
        Write-Host "✅ Publish completed successfully" -ForegroundColor Green
        Write-Host "   Published to: $PublishDir" -ForegroundColor Gray
    }
    catch {
        Write-Host "❌ Publish failed: $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
}

# Step 3: Create MSI installer
if (!$SkipInstaller) {
    Write-Host "📋 Creating MSI installer..." -ForegroundColor Yellow
    
    # Check if WiX is available
    $HasWix = Test-Command "wix" -or Test-Command "candle" -or Test-Command "light"
    
    if (!$HasWix) {
        Write-Host "⚠️  WiX Toolset not found. Trying to install..." -ForegroundColor Yellow
        $HasWix = Install-WixToolset
    }
    
    if ($HasWix) {
        try {
            # Try modern WiX first
            if (Test-Command "wix") {
                Write-Host "   Using WiX v4..." -ForegroundColor Gray
                Push-Location $InstallerDir
                wix build DuplicateFinder.wxs -o "$OutputDir\DuplicateFinderSetup.msi" -define "PublishDir=$PublishDir" -define "SourceDir=$ProjectRoot"
                Pop-Location
            }
            # Fall back to WiX v3
            elseif ((Test-Command "candle") -and (Test-Command "light")) {
                Write-Host "   Using WiX v3..." -ForegroundColor Gray
                Push-Location $InstallerDir
                
                # Compile
                candle DuplicateFinder.wxs -dPublishDir="$PublishDir" -dSourceDir="$ProjectRoot" -out "$OutputDir\DuplicateFinder.wixobj"
                
                # Link
                light "$OutputDir\DuplicateFinder.wixobj" -ext WixUIExtension -out "$OutputDir\DuplicateFinderSetup.msi"
                
                Pop-Location
            }
            
            if (Test-Path "$OutputDir\DuplicateFinderSetup.msi") {
                Write-Host "✅ MSI installer created successfully" -ForegroundColor Green
                Write-Host "   Installer: $OutputDir\DuplicateFinderSetup.msi" -ForegroundColor Gray
            }
            else {
                throw "MSI file was not created"
            }
        }
        catch {
            Write-Host "❌ MSI creation failed: $($_.Exception.Message)" -ForegroundColor Red
            Write-Host "💡 Falling back to ZIP package..." -ForegroundColor Yellow
            
            # Create ZIP package as fallback
            $ZipPath = Join-Path $OutputDir "DuplicateFinderPortable.zip"
            Compress-Archive -Path "$PublishDir\*" -DestinationPath $ZipPath -Force
            Write-Host "✅ Portable ZIP package created: $ZipPath" -ForegroundColor Green
        }
    }
    else {
        Write-Host "⚠️  WiX not available, creating portable ZIP package..." -ForegroundColor Yellow
        $ZipPath = Join-Path $OutputDir "DuplicateFinderPortable.zip"
        Compress-Archive -Path "$PublishDir\*" -DestinationPath $ZipPath -Force
        Write-Host "✅ Portable ZIP package created: $ZipPath" -ForegroundColor Green
    }
}

# Summary
Write-Host ""
Write-Host "===========================================" -ForegroundColor Cyan
Write-Host "  📊 Build Summary" -ForegroundColor Cyan
Write-Host "===========================================" -ForegroundColor Cyan

if (Test-Path $PublishDir) {
    $PublishedFiles = Get-ChildItem $PublishDir -File
    Write-Host "📦 Published Files: $($PublishedFiles.Count)" -ForegroundColor Green
    Write-Host "📁 Publish Directory: $PublishDir" -ForegroundColor Gray
}

if (Test-Path $OutputDir) {
    $OutputFiles = Get-ChildItem $OutputDir -File
    Write-Host "🎁 Output Packages: $($OutputFiles.Count)" -ForegroundColor Green
    Write-Host "📁 Output Directory: $OutputDir" -ForegroundColor Gray
    
    foreach ($File in $OutputFiles) {
        $Size = [Math]::Round($File.Length / 1MB, 2)
        Write-Host "   📄 $($File.Name) ($Size MB)" -ForegroundColor White
    }
}

Write-Host ""
Write-Host "🎉 Package creation completed!" -ForegroundColor Green
Write-Host "   Created with ❤ by Laststringx" -ForegroundColor Gray