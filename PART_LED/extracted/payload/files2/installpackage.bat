@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:FanSpeedSetting.appxbundle /LicensePath:FanSpeedSetting_License1.xml /Region="all"
