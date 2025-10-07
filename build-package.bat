@echo off
REM Build and Package Script for Duplicate File Finder
REM Created with love by Laststringx

setlocal EnableDelayedExpansion

echo ==========================================
echo   Duplicate File Finder - Build ^& Package
echo   Created with love by Laststringx
echo ==========================================
echo.

REM Set paths
set "PROJECT_FILE=DuplicateFinder.csproj"
set "PUBLISH_DIR=bin\Release\net8.0-windows\win-x64\publish"
set "OUTPUT_DIR=Output"

REM Create output directory
if not exist "%OUTPUT_DIR%" mkdir "%OUTPUT_DIR%"

REM Step 1: Clean
echo 🧹 Cleaning previous builds...
if exist "bin" rmdir /s /q "bin" 2>nul
if exist "obj" rmdir /s /q "obj" 2>nul
echo ✅ Cleanup completed

REM Step 2: Build
echo 🔨 Building application...
dotnet build "%PROJECT_FILE%" -c Release --nologo -v quiet
if errorlevel 1 (
    echo ❌ Build failed
    pause
    exit /b 1
)
echo ✅ Build completed successfully

REM Step 3: Publish
echo 📦 Publishing application...
dotnet publish "%PROJECT_FILE%" -c Release -r win-x64 --self-contained true --nologo -v quiet -o "%PUBLISH_DIR%"
if errorlevel 1 (
    echo ❌ Publish failed
    pause
    exit /b 1
)
echo ✅ Publish completed successfully

REM Step 4: Create ZIP package
echo 📋 Creating portable package...
powershell -Command "Compress-Archive -Path '%PUBLISH_DIR%\*' -DestinationPath '%OUTPUT_DIR%\DuplicateFinderPortable.zip' -Force"
if errorlevel 1 (
    echo ❌ Package creation failed
    pause
    exit /b 1
)
echo ✅ Portable ZIP package created

REM Summary
echo.
echo ==========================================
echo   📊 Build Summary
echo ==========================================
echo 📦 Published to: %PUBLISH_DIR%
echo 🎁 Package created: %OUTPUT_DIR%\DuplicateFinderPortable.zip
echo.
echo 🎉 Package creation completed!
echo    Created with ❤ by Laststringx

pause