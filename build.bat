@echo off
echo ============================================
echo Elo Ranking System - Build Script
echo ============================================
echo.

REM Check if .NET SDK is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK not found!
    echo Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo .NET SDK found!
echo.

:menu
echo What would you like to build?
echo.
echo 1. Single-File Self-Contained EXE (Recommended - ~70MB, no runtime needed)
echo 2. Framework-Dependent EXE (Smaller ~15MB, requires .NET 8 runtime)
echo 3. Development Build (Debug mode)
echo 4. Clean Build Artifacts
echo 5. Exit
echo.
set /p choice="Enter your choice (1-5): "

if "%choice%"=="1" goto selfcontained
if "%choice%"=="2" goto framework
if "%choice%"=="3" goto debug
if "%choice%"=="4" goto clean
if "%choice%"=="5" goto end
goto menu

:selfcontained
echo.
echo Building Self-Contained Single-File Executable...
echo This may take a few minutes...
echo.
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:EnableCompressionInSingleFile=true
if errorlevel 1 (
    echo.
    echo BUILD FAILED!
    pause
    goto menu
)
echo.
echo ============================================
echo BUILD SUCCESSFUL!
echo ============================================
echo.
echo Your executable is located at:
echo bin\Release\net8.0-windows\win-x64\publish\EloRankingSystem.exe
echo.
echo This is a standalone executable that does NOT require .NET runtime.
echo File size: approximately 60-80MB
echo.
pause
goto menu

:framework
echo.
echo Building Framework-Dependent Single-File Executable...
echo.
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
if errorlevel 1 (
    echo.
    echo BUILD FAILED!
    pause
    goto menu
)
echo.
echo ============================================
echo BUILD SUCCESSFUL!
echo ============================================
echo.
echo Your executable is located at:
echo bin\Release\net8.0-windows\win-x64\publish\EloRankingSystem.exe
echo.
echo This executable REQUIRES .NET 8 runtime to be installed.
echo File size: approximately 10-15MB
echo.
pause
goto menu

:debug
echo.
echo Building Debug Version...
echo.
dotnet build -c Debug
if errorlevel 1 (
    echo.
    echo BUILD FAILED!
    pause
    goto menu
)
echo.
echo ============================================
echo BUILD SUCCESSFUL!
echo ============================================
echo.
echo Debug files are in: bin\Debug\net8.0-windows\
echo Run with: dotnet run -c Debug
echo.
pause
goto menu

:clean
echo.
echo Cleaning build artifacts...
echo.
dotnet clean
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj
echo.
echo Clean complete!
echo.
pause
goto menu

:end
echo.
echo Goodbye!
timeout /t 2 >nul
