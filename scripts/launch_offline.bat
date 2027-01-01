@echo off
rem StarTrack offline single-player one-click launcher:
rem boot the Android emulator AVD (startrack64) when needed, then open com.bilibili.xzgj.offline.
rem The single APK hosts its own local server, so no PC server is needed.
rem Keep this file ASCII-only: cmd parses .bat in the system code page (cp936 here).
rem Keep this file CRLF: cmd can fail to resolve call/goto labels in LF-only .bat files.
rem Optional argument "check" prints the probed paths and current devices, then exits.
setlocal EnableExtensions
title StarTrack offline single-player
for %%I in ("%~dp0..") do set "REPO=%%~fI"
set "TMP1=%TEMP%\startrack_offline_launch_1.txt"
set "TMP2=%TEMP%\startrack_offline_launch_2.txt"

rem Probe the SDK and AVD locations instead of hardcoding one layout: this machine has both
rem E:\android-sdk and D:\Android\sdk, and the AVDs live under D:\Android\avd (not USERPROFILE).
set "ADB="
for %%A in (
  "E:\android-sdk\platform-tools\adb.exe"
  "D:\Android\sdk\platform-tools\adb.exe"
  "C:\Android\sdk\platform-tools\adb.exe"
  "%LOCALAPPDATA%\Android\Sdk\platform-tools\adb.exe"
) do if not defined ADB if exist "%%~A" set "ADB=%%~A"
if not defined ADB set "ADB=adb"

set "EMULATOR="
for %%E in (
  "E:\android-sdk\emulator\emulator.exe"
  "D:\Android\sdk\emulator\emulator.exe"
  "C:\Android\sdk\emulator\emulator.exe"
  "%LOCALAPPDATA%\Android\Sdk\emulator\emulator.exe"
) do if not defined EMULATOR if exist "%%~E" set "EMULATOR=%%~E"

rem aapt2 only reads APK versionCode for the auto-update check; it is optional (oldest build-tools
rem layout still has it under build-tools\<ver>\aapt2.exe).
set "AAPT2="
for %%S in (
  "E:\android-sdk"
  "D:\Android\sdk"
  "C:\Android\sdk"
  "%LOCALAPPDATA%\Android\Sdk"
) do if not defined AAPT2 if exist "%%~S\build-tools" for /d %%V in ("%%~S\build-tools\*") do if exist "%%~V\aapt2.exe" set "AAPT2=%%~V\aapt2.exe"

set "AVD_HOME="
if defined ANDROID_AVD_HOME if exist "%ANDROID_AVD_HOME%\startrack64.ini" set "AVD_HOME=%ANDROID_AVD_HOME%"
if not defined AVD_HOME if exist "%USERPROFILE%\.android\avd\startrack64.ini" set "AVD_HOME=%USERPROFILE%\.android\avd"
if not defined AVD_HOME if exist "D:\Android\avd\startrack64.ini" set "AVD_HOME=D:\Android\avd"
if not defined AVD_HOME if exist "E:\android-sdk\avd\startrack64.ini" set "AVD_HOME=E:\android-sdk\avd"
if not defined AVD_HOME if exist "%LOCALAPPDATA%\Android\Sdk\avd\startrack64.ini" set "AVD_HOME=%LOCALAPPDATA%\Android\Sdk\avd"
if defined AVD_HOME set "ANDROID_AVD_HOME=%AVD_HOME%"

if /i "%~1"=="check" goto diagnostic

call :require_adb
call :find_target
if defined SERIAL goto wait_boot

if not defined EMULATOR goto no_emulator
if not defined AVD_HOME goto no_avd
echo Starting Android emulator AVD startrack64...
rem /MIN keeps the console window out of the way; the emulator GUI opens normally.
rem -no-snapshot-load/-save match the flags the offline build was verified with, so a cold boot
rem uses the current userdata instead of an old snapshot.
start "StarTrack offline emulator" /MIN /D "%REPO%" "%EMULATOR%" -avd startrack64 -gpu swiftshader_indirect -no-boot-anim -no-snapshot-load -no-snapshot-save -no-metrics

:wait_boot
set /a WAITED=0
echo Waiting for AVD startrack64 to finish booting (a cold boot can take a minute or two)...
:wait_boot_loop
if not defined SERIAL call :find_target
if defined SERIAL goto check_booted
goto wait_boot_next
:check_booted
"%ADB%" -s %SERIAL% shell getprop sys.boot_completed > "%TMP2%" 2>nul
findstr /x "1" "%TMP2%" >nul 2>&1
if not errorlevel 1 goto booted
:wait_boot_next
if %WAITED% geq 150 goto boot_timeout
set /a WAITED+=1
"%SystemRoot%\System32\ping.exe" -n 3 127.0.0.1 >nul
goto wait_boot_loop

:booted
echo Emulator %SERIAL% is up.
"%ADB%" -s %SERIAL% shell input keyevent KEYCODE_WAKEUP >nul 2>&1
"%ADB%" -s %SERIAL% shell wm dismiss-keyguard >nul 2>&1
call :installed_vc
call :latest_apk
if "%LATEST_VC%"=="0" goto installed_ready
if %LATEST_VC% LEQ %INSTALLED_VC% goto installed_ready
echo Updating game: installed vc%INSTALLED_VC%, newer build vc%LATEST_VC%
echo Installing %LATEST_APK%
echo This can take a few minutes for the 1.5 GB APK; saves are kept (same package and signature).
"%ADB%" -s %SERIAL% install -r "%LATEST_APK%" > "%TMP1%" 2>&1
if errorlevel 1 goto install_failed
call :installed_vc
if not "%INSTALLED_VC%"=="%LATEST_VC%" goto install_failed
echo Installed vc%LATEST_VC%.
:installed_ready
if %INSTALLED_VC% LEQ 0 goto not_installed
echo Opening com.bilibili.xzgj.offline ...
rem MainActivity is not exported; monkey resolves the exported LAUNCHER activity itself
rem (com.bilibili.xzgj.AskPermissionActivity2), which then hands off to MainActivity.
"%ADB%" -s %SERIAL% shell monkey -p com.bilibili.xzgj.offline -c android.intent.category.LAUNCHER 1 > "%TMP1%" 2>&1
if errorlevel 1 goto launch_failed
findstr /i "Events injected: 1" "%TMP1%" >nul 2>&1
if errorlevel 1 goto launch_failed
echo Done: the offline single-player game (vc%INSTALLED_VC%) is opening on %SERIAL%.
exit /b 0

:installed_vc
rem Sets INSTALLED_VC to the versionCode on the device, or 0 when the package is absent.
set "INSTALLED_VC="
"%ADB%" -s %SERIAL% shell dumpsys package com.bilibili.xzgj.offline > "%TMP2%" 2>nul
for /f "tokens=2 delims== " %%v in ('findstr /r /c:"versionCode=[0-9]" "%TMP2%"') do if not defined INSTALLED_VC set "INSTALLED_VC=%%v"
if not defined INSTALLED_VC set "INSTALLED_VC=0"
exit /b 0

:latest_apk
rem Picks the highest versionCode among available APKs: released dist builds and the work\test-*.apk
rem builds produced while iterating. Ties keep the earlier candidate (dist is scanned first).
set "LATEST_APK="
set "LATEST_VC=0"
if not defined AAPT2 exit /b 0
call :scan_apks "%REPO%\dist" "StarTrack-Offline-*.apk"
call :scan_apks "%REPO%\work" "test-*.apk"
exit /b 0

:scan_apks
if not exist "%~1" exit /b 0
for %%F in ("%~1\%~2") do call :offer_apk "%%~fF"
exit /b 0

:offer_apk
set "APKVC="
"%AAPT2%" dump badging "%~1" > "%TMP1%" 2>nul
for /f "tokens=4 delims='" %%v in ('findstr /b "package:" "%TMP1%"') do set "APKVC=%%v"
if not defined APKVC exit /b 0
if %APKVC% GTR %LATEST_VC% (
  set "LATEST_VC=%APKVC%"
  set "LATEST_APK=%~1"
)
exit /b 0

:find_target
rem A running startrack64 emulator on any port is reused; other emulators (e.g. the online AVD on
rem emulator-5554) are never touched.
set "SERIAL="
"%ADB%" devices > "%TMP1%" 2>nul
for /f "tokens=1,2" %%a in ('findstr /b "emulator-" "%TMP1%"') do if /i "%%b"=="device" call :check_avd %%a
exit /b 0

:check_avd
set "AVDNAME="
"%ADB%" -s %1 emu avd name > "%TMP2%" 2>nul
set /p AVDNAME=<"%TMP2%"
if /i "%AVDNAME%"=="startrack64" set "SERIAL=%1"
exit /b 0

:require_adb
"%ADB%" version > "%TMP1%" 2>&1
if errorlevel 1 goto no_adb
exit /b 0

:no_adb
echo adb not found. Probe paths: E:\android-sdk, D:\Android\sdk, C:\Android\sdk, LOCALAPPDATA.
echo Put platform-tools on PATH (or set ANDROID_SDK_ROOT) and run this shortcut again.
pause
exit /b 1

:no_emulator
echo Android emulator.exe not found. Probe paths: E:\android-sdk, D:\Android\sdk, C:\Android\sdk, LOCALAPPDATA.
pause
exit /b 1

:no_avd
echo AVD startrack64 not found (probed ANDROID_AVD_HOME, USERPROFILE\.android\avd, D:\Android\avd, ...).
pause
exit /b 1

:boot_timeout
echo Timed out waiting for emulator AVD startrack64 to boot.
echo Current adb devices:
"%ADB%" devices 2>&1
echo If a stale emulator is holding the AVD, close it and run this shortcut again.
pause
exit /b 1

:install_failed
echo Failed to install %LATEST_APK% on %SERIAL%:
type "%TMP1%"
echo Check free space on the device (adb -s %SERIAL% shell df /data) and the error above.
pause
exit /b 1

:not_installed
echo The offline app com.bilibili.xzgj.offline is not installed on AVD startrack64 (%SERIAL%), and no newer build was found to install.
if not defined AAPT2 echo aapt2 was not found under the Android SDK build-tools; cannot read APK versionCode.
if not defined AAPT2 echo Build and install an offline APK once, then run this shortcut again.
if defined AAPT2 echo Put a build in dist\StarTrack-Offline-*.apk or work\test-*.apk, then run this shortcut again.
pause
exit /b 1

:launch_failed
echo Failed to start com.bilibili.xzgj.offline on %SERIAL%:
type "%TMP1%"
pause
exit /b 1

:diagnostic
echo REPO      = %REPO%
echo ADB       = %ADB%
echo EMULATOR  = %EMULATOR%
echo AAPT2     = %AAPT2%
echo AVD_HOME  = %AVD_HOME%
"%ADB%" version > "%TMP1%" 2>&1
if errorlevel 1 goto diag_no_adb
call :find_target
if defined SERIAL goto diag_running
echo running   = none
goto diag_devices
:diag_running
echo running   = %SERIAL% (AVD startrack64)
:diag_devices
"%ADB%" devices 2>&1
exit /b 0
:diag_no_adb
echo adb       = not working
exit /b 0
