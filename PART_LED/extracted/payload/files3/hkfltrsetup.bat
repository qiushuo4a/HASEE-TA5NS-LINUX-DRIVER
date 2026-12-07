@echo off
if "%OS%" == "Windows_NT" (setlocal) else (goto errOS)

@rem Determine build of NT.
for /f "delims=[] tokens=2" %%i in ('ver') do set OSVer=%%i
for /f "tokens=2" %%i in ('echo %OSVer%') do set OSVer=%%i
for /f "tokens=1,2,3 delims=." %%i in ('echo %OSVer% ') do (
set MajorVer=%%i
set MinorVer=%%j
set BuildNum=%%k
)

@rem NT6.1(Win7)/NT6.2(Win8)/NT6.3(Win8.1)/NT10.0(Win10)
if %MajorVer% LSS 6 goto errOS
if %MajorVer% EQU 6 if %MinorVer% LSS 1 goto errOS

@rem CPU architectures section
if NOT "%PROCESSOR_ARCHITEW6432%" == ""  set PROCESSOR_ARCHITECTURE=%PROCESSOR_ARCHITEW6432%
if "%PROCESSOR_ARCHITECTURE%" == ""      set PROCESSOR_ARCHITECTURE=x86
if "%PROCESSOR_ARCHITECTURE%" == "x86"   set CPU_ARCH=x86
if "%PROCESSOR_ARCHITECTURE%" == "AMD64" set CPU_ARCH=x64
if "%PROCESSOR_ARCHITECTURE%" == "IA64"  goto errCPU
if "%CPU_ARCH%" == "" goto errCPU

@rem Determine the setup command, default is install (-i).
set SETUP_CMD=%1
if "%SETUP_CMD%" == "" (set SETUP_CMD=-i)
if "%SETUP_CMD%" == "-i" goto cmdSetup
if "%SETUP_CMD%" == "/i" goto cmdSetup
if "%SETUP_CMD%" == "-u" goto cmdSetup
if "%SETUP_CMD%" == "/u" goto cmdSetup
goto errCmd

@rem Setup section.
:cmdSetup

cd /d %CPU_ARCH%

@rem Setup action for keyboard driver.
call HKFltrInstaller.exe %SETUP_CMD% HKKbdFltr.inf
call HKFltrInstaller.exe %SETUP_CMD% HKMouFltr.inf

@rem Setup action for clipboard service.
call HKClipSvc.exe %SETUP_CMD%

goto exit

:errOS
echo [Error] Only support Windows 7 and later.
pause
goto exit

:errCPU
echo [Error] Not support for IA64 CPU.
pause
goto exit

:errCmd
echo [Error] Invalid setup command.
pause
goto exit

:exit

ENDLOCAL
