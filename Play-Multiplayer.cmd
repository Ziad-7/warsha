@echo off
setlocal
cd /d "%~dp0"
if exist X:\Unity\Temp\ (
 set "TEMP=X:\Unity\Temp"
 set "TMP=X:\Unity\Temp"
)
if not exist "BuildPhase3Integrated\Warsha.exe" (
 echo Build Phase 3 first. See MULTIPLAYER.md.
 pause
 exit /b 1
)
if not exist Logs mkdir Logs
start "" "BuildPhase3Integrated\Warsha.exe" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "%CD%\Logs\Room-%RANDOM%.log"
