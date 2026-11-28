@echo off
setlocal
cd /d "%~dp0"

echo [check] TargetFramework ...
findstr /C:"<TargetFramework>net8.0-windows</TargetFramework>" ClassIslandDeviceDot.csproj >nul
if errorlevel 1 (
    echo.
    echo ERROR: ClassIslandDeviceDot.csproj 里的 TargetFramework 不是 net8.0-windows。
    echo        插件用 net8.0-windows 编译，靠 .NET 向前兼容同时支持 2.1.0.1 与 2.1.2.0，
    echo        否则别人 clone 后构建路径对不上。
    echo.
    pause
    exit /b 1
)

echo [1/2] dotnet build -c Release ...
dotnet build -c Release
if errorlevel 1 goto fail

echo.
echo [2/2] python pack.py ...
python pack.py
if errorlevel 1 goto fail

echo.
echo Done: cipx\ClassIslandDeviceDot.cipx
pause
exit /b 0

:fail
echo.
echo BUILD FAILED. See messages above.
pause
exit /b 1
