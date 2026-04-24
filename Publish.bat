@echo off
cd /d "E:\PatpediApp"
echo Building final EXE...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o E:\PatpediApp
echo Done! Your EXE is in E:\PatpediApp
pause