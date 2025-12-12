@echo off
echo ========================================
echo DevTrack - Single File Publisher
echo ========================================
echo.

REM Set project name and directory
set PROJECT_NAME=ProyekJunproTIF
set OUTPUT_DIR=.\publish

echo [1/4] Cleaning previous build...
dotnet clean %PROJECT_NAME%\%PROJECT_NAME%.csproj -c Release

echo.
echo [2/4] Restoring NuGet packages...
dotnet restore %PROJECT_NAME%\%PROJECT_NAME%.csproj

echo.
echo [3/4] Publishing as single-file executable...
echo This may take a few minutes...
dotnet publish %PROJECT_NAME%\%PROJECT_NAME%.csproj ^
    -c Release ^
    -r win-x64 ^
    --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:PublishReadyToRun=true ^
    -p:PublishTrimmed=false ^
    -p:IncludeNativeLibrariesForSelfExtract=true ^
    -p:EnableCompressionInSingleFile=true ^
    -o %OUTPUT_DIR%

echo.
echo [4/4] Build completed!
echo.
echo ========================================
echo OUTPUT LOCATION:
echo %OUTPUT_DIR%\DevTrack.exe
echo ========================================
echo.
echo File size information:
dir /s %OUTPUT_DIR%\DevTrack.exe
echo.
echo Press any key to open output folder...
pause >nul
explorer %OUTPUT_DIR%
