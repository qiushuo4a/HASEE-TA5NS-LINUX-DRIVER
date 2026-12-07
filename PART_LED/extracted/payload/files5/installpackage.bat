@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:FnKey.appxbundle /LicensePath:FnKey_License1.xml /Region="all"
