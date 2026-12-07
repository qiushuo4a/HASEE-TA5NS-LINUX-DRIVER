@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:CC30.appxbundle /LicensePath:CC30_License1.xml /Region="all"
