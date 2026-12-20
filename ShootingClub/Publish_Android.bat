@echo off
cd /d "%~dp0"
dotnet publish ShootingClub.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=apk
if errorlevel 1 goto fail
echo Use the file that ends with -Signed.apk
explorer "bin\Release\net10.0-android"
pause
exit /b 0
:fail
echo PUBLISH FAILED. Copy the red text above.
pause
exit /b 1
