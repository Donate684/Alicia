@echo off
setlocal
cd /d "%~dp0"

set "CLIENT_CARGO=cargo.exe"
if exist "%USERPROFILE%\.cargo\bin\cargo.exe" set "CLIENT_CARGO=%USERPROFILE%\.cargo\bin\cargo.exe"

set "CLIENT_DIST=dist"
set "CLIENT_TARGET=target"
set "CLIENT_FEATURES="
if /i "%~1"=="--public" (
    set "CLIENT_DIST=dist\public"
    set "CLIENT_TARGET=target\public"
    set "CLIENT_FEATURES=--no-default-features"
    shift
)

"%CLIENT_CARGO%" test --workspace --target-dir "%CLIENT_TARGET%" %CLIENT_FEATURES%
if errorlevel 1 exit /b %errorlevel%

"%CLIENT_CARGO%" build --workspace --release --target-dir "%CLIENT_TARGET%" %CLIENT_FEATURES%
if errorlevel 1 exit /b %errorlevel%

if not exist "%CLIENT_DIST%" mkdir "%CLIENT_DIST%"
copy /Y "%CLIENT_TARGET%\release\ext.dll" "%CLIENT_DIST%\ext.dll" >nul
if errorlevel 1 exit /b %errorlevel%
copy /Y "%CLIENT_TARGET%\release\version.dll" "%CLIENT_DIST%\version.dll" >nul
if errorlevel 1 exit /b %errorlevel%
if defined CLIENT_FEATURES (
    copy /Y "dist\ru_font.ttf" "%CLIENT_DIST%\ru_font.ttf" >nul
    if errorlevel 1 exit /b 1
)

echo.
echo [OK] Built %CLIENT_DIST%\ext.dll and %CLIENT_DIST%\version.dll
if not "%~1"=="--no-pause" pause
