@echo off
setlocal
cd /d "%~dp0"
echo Recover-DraftCapLand script 23
echo DemonKnight Safe Mode recovery. Leave Unity closed until this window says done.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Recover-DraftCapLand.ps1" %*
set ERR=%ERRORLEVEL%
echo.
if %ERR%==0 (
  echo Recovery finished. Open Unity and wait for compile.
) else (
  echo Recovery failed. Leave this window open and send the FAIL lines.
)
pause
exit /b %ERR%
