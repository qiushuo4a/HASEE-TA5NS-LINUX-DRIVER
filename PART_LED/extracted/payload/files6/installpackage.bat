@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:GPUOverclocking.appxbundle /LicensePath:GPUOverclocking_License1.xml /Region="all"
