# Deployment Guide - Elo Ranking System

This guide covers how to package and distribute your Elo Ranking System application as a single executable.

## Table of Contents

1. [Quick Start](#quick-start)
2. [Build Options Comparison](#build-options-comparison)
3. [Step-by-Step Instructions](#step-by-step-instructions)
4. [Distribution Methods](#distribution-methods)
5. [Troubleshooting](#troubleshooting)

---

## Quick Start

### Using the Build Script (Easiest)

1. Double-click `build.bat`
2. Choose option 1 (Self-Contained EXE)
3. Wait for build to complete
4. Find your executable in `bin\Release\net8.0-windows\win-x64\publish\EloRankingSystem.exe`

**Done!** You can now share this single `.exe` file.

---

## Build Options Comparison

| Option | File Size | Runtime Required | Speed | Best For |
|--------|-----------|------------------|-------|----------|
| **Self-Contained** | ~70MB | ❌ None | Fast | **Recommended** - Share with anyone |
| Framework-Dependent | ~15MB | ✅ .NET 8 | Fast | Users with .NET installed |
| Native AOT | ~30MB | ❌ None | Fastest | Advanced users (requires code changes) |

---

## Step-by-Step Instructions

### Option 1: Self-Contained Single-File EXE (Recommended)

**Pros:**
- ✅ No installation required for end users
- ✅ Share a single .exe file
- ✅ Works on any Windows 10/11 PC
- ✅ No dependencies

**Cons:**
- ⚠️ Larger file size (~70MB)

**Command:**
```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:EnableCompressionInSingleFile=true
```

**Output Location:**
```
bin\Release\net8.0-windows\win-x64\publish\EloRankingSystem.exe
```

---

### Option 2: Framework-Dependent EXE

**Pros:**
- ✅ Much smaller file size (~15MB)
- ✅ Single .exe file

**Cons:**
- ⚠️ Users must install .NET 8 Runtime first

**Command:**
```bash
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
```

**Users need to install:**
- .NET 8 Desktop Runtime from: https://dotnet.microsoft.com/download/dotnet/8.0

---

### Option 3: Native AOT (Advanced - Future)

**Note:** Native AOT for WPF is still experimental. Use Options 1 or 2 for production.

**Pros:**
- ✅ Smallest size (~30MB)
- ✅ Fastest startup
- ✅ No runtime required

**Cons:**
- ⚠️ Requires code modifications for WPF
- ⚠️ Limited reflection support
- ⚠️ Currently experimental

---

## Distribution Methods

### Method 1: Share the Single EXE

**Best for:** Individual users, small teams

1. Build with Option 1 (Self-Contained)
2. Locate `EloRankingSystem.exe`
3. Share via:
   - Email attachment
   - Cloud storage (Dropbox, Google Drive)
   - USB drive
   - Internal file share

**What users do:**
- Download the .exe
- Double-click to run
- That's it!

---

### Method 2: ZIP Package with Sample Data

**Best for:** First-time users who want examples

**Create the package:**
```
EloRankingSystem_v1.0.zip
├── EloRankingSystem.exe
├── README.txt
└── SampleDatasets/
    └── Movies/
        ├── Movies.csv
        └── Movies_settings.json
```

**Steps:**
1. Build the self-contained EXE
2. Create a folder structure like above
3. Include sample CSV files
4. Write a simple README.txt with instructions
5. Zip everything
6. Share the .zip file

---

### Method 3: Windows Installer

**Best for:** Professional distribution, IT departments

**Using Inno Setup (Free):**

1. Download Inno Setup: https://jrsoftware.org/isinfo.php

2. Create script file `installer.iss`:
```iss
[Setup]
AppName=Elo Ranking System
AppVersion=1.0
DefaultDirName={pf}\EloRankingSystem
DefaultGroupName=Elo Ranking System
OutputBaseFilename=EloRankingSystemSetup

[Files]
Source: "bin\Release\net8.0-windows\win-x64\publish\EloRankingSystem.exe"; DestDir: "{app}"

[Icons]
Name: "{group}\Elo Ranking System"; Filename: "{app}\EloRankingSystem.exe"
Name: "{commondesktop}\Elo Ranking System"; Filename: "{app}\EloRankingSystem.exe"
```

3. Compile with Inno Setup
4. Distribute the `EloRankingSystemSetup.exe`

---

### Method 4: Microsoft Store (Advanced)

**Best for:** Wide public distribution

**Requirements:**
- Microsoft Store Developer Account ($19 one-time fee)
- App certification process
- Code signing certificate

**Benefits:**
- Automatic updates
- Built-in payment processing
- Wider audience reach
- Trusted distribution channel

---

## File Structure for Distribution

### Minimal (Single File)
```
EloRankingSystem.exe        (70MB)
```
Users can run immediately. Application will create `Datasets/` and `program_settings.json` automatically.

---

### Recommended Package
```
EloRankingSystem/
├── EloRankingSystem.exe
├── README.txt
├── QUICK_START.txt
└── Datasets/
    └── Example/
        ├── Example.csv
        └── Example_settings.json
```

**README.txt contents:**
```
Elo Ranking System v1.0

Quick Start:
1. Double-click EloRankingSystem.exe
2. Click Dataset → Load Dataset
3. Select "Example" to try the sample
4. Go to Matchup tab and start ranking!

For more info, see QUICK_START.txt
```

---

## Troubleshooting

### Build Issues

**"dotnet command not found"**
- Install .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
- Restart your command prompt after installation

**"The project file is invalid"**
- Ensure you're in the project directory
- Check that `EloRankingSystem.csproj` exists

**"NuGet packages failed to restore"**
```bash
dotnet restore
dotnet clean
dotnet build
```

---

### Runtime Issues

**"This app can't run on your PC"**
- Ensure you built for correct architecture (win-x64)
- User might need Windows 10/11 updates

**"Missing DLL" error**
- Use self-contained build (Option 1)
- Or ensure user has .NET 8 Desktop Runtime installed

**Antivirus blocks the .exe**
- This is common with unsigned executables
- Options:
  1. Get code signing certificate ($150-400/year)
  2. Submit to antivirus vendors for whitelisting
  3. Users can add exception

---

## Code Signing (Optional but Recommended)

### Why Code Sign?

- ✅ Reduces antivirus false positives
- ✅ Shows your identity in Windows SmartScreen
- ✅ Builds user trust
- ✅ Required for Microsoft Store

### How to Code Sign

1. **Purchase a code signing certificate**
   - Sectigo: ~$150/year
   - DigiCert: ~$400/year
   - Comodo: ~$200/year

2. **Sign your executable**
```bash
signtool sign /f MyCert.pfx /p PASSWORD /t http://timestamp.digicert.com EloRankingSystem.exe
```

3. **Verify signature**
```bash
signtool verify /pa EloRankingSystem.exe
```

---

## Version Updates

### When releasing updates:

1. **Update version in .csproj**
```xml
<Version>1.1.0</Version>
```

2. **Build with new version**
```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

3. **Create changelog**
```
v1.1.0 (2025-11-15)
- Added feature X
- Fixed bug Y
- Improved performance Z
```

4. **Distribute**
- Upload to your website
- Send to existing users
- Update documentation

---

## Best Practices

### For Users
- ✅ Use Option 1 (Self-Contained) for widest compatibility
- ✅ Include sample datasets in distributions
- ✅ Provide clear README
- ✅ Test on clean Windows VM before releasing

### For Developers
- ✅ Test builds on multiple Windows versions
- ✅ Keep dependencies up to date
- ✅ Version your releases
- ✅ Maintain changelog
- ✅ Consider code signing for professional use

---

## Testing Checklist

Before distributing, test on:

- [ ] Clean Windows 10 PC (without .NET)
- [ ] Clean Windows 11 PC (without .NET)
- [ ] PC with antivirus software
- [ ] VM with limited permissions
- [ ] PC with different screen resolutions
- [ ] PC with light/dark themes

---

## Distribution Checklist

Before sending to users:

- [ ] Tested on clean Windows install
- [ ] README included
- [ ] Version number in filename
- [ ] Changelog included
- [ ] Sample datasets included (optional)
- [ ] License information included
- [ ] Contact/support info provided

---

## Support

For build/deployment issues:
- Check .NET documentation: https://docs.microsoft.com/dotnet/
- WPF deployment guide: https://docs.microsoft.com/dotnet/desktop/wpf/

---

**You're all set!** Choose your build option, package your application, and distribute with confidence.
