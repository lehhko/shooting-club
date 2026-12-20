@echo off
cd /d "%~dp0"
dotnet publish ShootingClub.csproj -f net10.0-windows10.0.19041.0 -c Release -p:RuntimeIdentifierOverride=win-x64 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:SelfContained=true
if errorlevel 1 goto fail
explorer "bin\Release\net10.0-windows10.0.19041.0\win-x64\publish"
pause
exit /b 0
:fail
echo PUBLISH FAILED. Copy the red text above.
pause
exit /b 1
