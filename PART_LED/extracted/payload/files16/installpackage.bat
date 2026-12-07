@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:BatteryUtility.appxbundle /LicensePath:BatteryUtility_License1.xml /Region="all"
