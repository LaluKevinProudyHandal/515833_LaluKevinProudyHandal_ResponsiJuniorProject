# DevTrack - Single File Publisher (PowerShell Script)
# Author: LaluKevinProudyHandal

param(
    [Parameter()]
    [ValidateSet("standalone", "lightweight")]
    [string]$Mode = "standalone"
)

# Configuration
$ProjectName = "ProyekJunproTIF"
$ProjectPath = ".\$ProjectName\$ProjectName.csproj"

if ($Mode -eq "standalone") {
    $OutputDir = ".\publish"
    $SelfContained = "true"
  $Title = "Standalone (Self-Contained)"
    $Description = "Includes .NET Runtime - No installation required on target PC"
} else {
  $OutputDir = ".\publish-lightweight"
    $SelfContained = "false"
$Title = "Lightweight (Framework-Dependent)"
    $Description = "Requires .NET 8 Runtime on target PC"
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "DevTrack - Single File Publisher" -ForegroundColor Cyan
Write-Host "Mode: $Title" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host $Description -ForegroundColor Gray
Write-Host ""

# Check if dotnet is installed
Write-Host "[0/5] Checking .NET SDK..." -ForegroundColor Cyan
try {
    $dotnetVersion = dotnet --version
    Write-Host "? .NET SDK version: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "? .NET SDK not found! Please install .NET 8 SDK." -ForegroundColor Red
    Write-Host "Download from: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}
Write-Host ""

# Step 1: Clean
Write-Host "[1/5] Cleaning previous build..." -ForegroundColor Cyan
dotnet clean $ProjectPath -c Release --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Clean completed" -ForegroundColor Green
} else {
    Write-Host "? Clean failed" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Step 2: Restore
Write-Host "[2/5] Restoring NuGet packages..." -ForegroundColor Cyan
dotnet restore $ProjectPath --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Restore completed" -ForegroundColor Green
} else {
    Write-Host "? Restore failed" -ForegroundColor Red
 exit 1
}
Write-Host ""

# Step 3: Build
Write-Host "[3/5] Building project..." -ForegroundColor Cyan
dotnet build $ProjectPath -c Release --no-restore --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Build completed" -ForegroundColor Green
} else {
    Write-Host "? Build failed" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Step 4: Publish
Write-Host "[4/5] Publishing as single-file executable..." -ForegroundColor Cyan
Write-Host "This may take a few minutes..." -ForegroundColor Gray

$publishArgs = @(
    "publish", $ProjectPath,
    "-c", "Release",
    "-r", "win-x64",
  "--self-contained", $SelfContained,
    "-p:PublishSingleFile=true",
    "-p:PublishReadyToRun=true",
    "-p:PublishTrimmed=false",
  "-p:IncludeNativeLibrariesForSelfExtract=true",
    "-p:EnableCompressionInSingleFile=true",
    "-o", $OutputDir,
    "--verbosity", "minimal"
)

& dotnet $publishArgs

if ($LASTEXITCODE -eq 0) {
  Write-Host "? Publish completed" -ForegroundColor Green
} else {
    Write-Host "? Publish failed" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Step 5: Summary
Write-Host "[5/5] Build Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

$exePath = Join-Path $OutputDir "DevTrack.exe"
if (Test-Path $exePath) {
    $fileSize = (Get-Item $exePath).Length
    $fileSizeMB = [math]::Round($fileSize / 1MB, 2)
    
    Write-Host "? SUCCESS!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Output Location:" -ForegroundColor Yellow
    Write-Host "$exePath" -ForegroundColor White
    Write-Host ""
    Write-Host "File Size:" -ForegroundColor Yellow
    Write-Host "  $fileSizeMB MB" -ForegroundColor White
    Write-Host ""
    Write-Host "Executable Name:" -ForegroundColor Yellow
    Write-Host "  DevTrack.exe" -ForegroundColor White
    Write-Host ""
    
    if ($Mode -eq "standalone") {
 Write-Host "? This EXE can run on any Windows PC without .NET Runtime" -ForegroundColor Green
    } else {
        Write-Host "? This EXE requires .NET 8 Runtime on target PC" -ForegroundColor Yellow
    }
 
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    
    # Ask to open folder
    $openFolder = Read-Host "Open output folder? (Y/N)"
    if ($openFolder -eq "Y" -or $openFolder -eq "y") {
        Start-Process explorer.exe $OutputDir
    }
    
    # Ask to run executable
 $runExe = Read-Host "Run DevTrack.exe now? (Y/N)"
    if ($runExe -eq "Y" -or $runExe -eq "y") {
        Write-Host ""
        Write-Host "Launching DevTrack..." -ForegroundColor Cyan
        Start-Process $exePath
    }
    
} else {
    Write-Host "? FAILED: Executable not found!" -ForegroundColor Red
    Write-Host "Check build output for errors." -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
