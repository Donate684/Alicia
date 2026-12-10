@echo off
setlocal
cd /d "%~dp0"
set "PATH=%USERPROFILE%\.cargo\bin;%PATH:"=%"

set "PUBLISH_DIR=src\Alicia.App\bin\Public\publish"
rem Public profiles live under publish\user.

echo [1/5] Building native client patch (Alicia.ClientPatch)...
call "%~dp0subprojects\Alicia.ClientPatch\build.bat" --public --no-pause
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Alicia.ClientPatch build failed.
    exit /b %ERRORLEVEL%
)

if not exist "..\Alicia.RuTrans\EXPORT_GAME_TRANSLATION.bat" goto use_committed_ru
echo [2/5] Exporting runtime translation from private Alicia.RuTrans...
call "%~dp0..\Alicia.RuTrans\EXPORT_GAME_TRANSLATION.bat" --no-pause
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Alicia.RuTrans export failed.
    exit /b %ERRORLEVEL%
)
if not exist "assets\client" mkdir "assets\client"
copy /Y "..\Alicia.RuTrans\export\alicia_ru.json" "assets\client\alicia_ru.json" >nul
goto after_ru_export

:use_committed_ru
echo [2/5] Using committed compiled translation (assets\client\alicia_ru.json)...

:after_ru_export

echo [3/5] Building Alicia (Public / Player self-contained single-file release)...
dotnet publish "src\Alicia.App\Alicia.App.csproj" -c Release -r win-x64 --self-contained -p:AliciaPublicBuild=true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o "%PUBLISH_DIR%"
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Public build failed.
    exit /b %ERRORLEVEL%
)

del /q "%PUBLISH_DIR%\*.pdb" 2>nul

echo [4/5] Packing assets bundle (assets.alice)...
dotnet run --project "tools\Alicia.Inspect\Alicia.Inspect.csproj" -c Release -- pack-assets "assets" "%PUBLISH_DIR%\assets.alice"
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Failed to pack assets.alice.
    exit /b %ERRORLEVEL%
)

echo [5/5] Packing client patch and translation bundle (client.alice)...
dotnet run --project "tools\Alicia.Inspect\Alicia.Inspect.csproj" -c Release -- pack-client "subprojects\Alicia.ClientPatch\dist\public" "assets\client\alicia_ru.json" "%PUBLISH_DIR%\client.alice"
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Failed to pack client.alice.
    exit /b %ERRORLEVEL%
)

echo.
echo Done: %~dp0%PUBLISH_DIR%\Alicia.exe + assets.alice + client.alice
