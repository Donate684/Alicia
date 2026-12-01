@echo off
setlocal
cd /d "%~dp0"

where cargo >nul 2>nul
if errorlevel 1 if exist "%USERPROFILE%\.cargo\bin\cargo.exe" set "PATH=%USERPROFILE%\.cargo\bin;%PATH%"

cargo test --workspace
if errorlevel 1 exit /b %errorlevel%

cargo build --workspace --release
if errorlevel 1 exit /b %errorlevel%

if not exist "dist" mkdir "dist"
copy /Y "target\release\ext.dll" "dist\ext.dll" >nul
copy /Y "target\release\version.dll" "dist\version.dll" >nul

echo.
echo [OK] Built dist\ext.dll and dist\version.dll
if not "%~1"=="--no-pause" pause
