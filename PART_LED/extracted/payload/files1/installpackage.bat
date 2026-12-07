@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:CPU_OC.appxbundle /LicensePath:CPU_OC_License1.xml /Region="all"