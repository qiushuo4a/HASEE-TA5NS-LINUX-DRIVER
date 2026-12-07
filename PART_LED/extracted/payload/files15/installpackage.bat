@echo off
cd /d "%~dp0"

@echo install App
Dism /Online /Add-ProvisionedAppxPackage /PackagePath:EnergySave.appxbundle /LicensePath:EnergySave_License1.xml /Region="all"
