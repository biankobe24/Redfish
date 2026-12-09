@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

rem ============================================================
rem  Redfish 一键编译脚本 (Windows)
rem  用法: 双击运行，或在命令行执行  build-release.bat [Release|Debug]
rem  产物: Redfish\bin\Release\Redfish.exe 及同目录 dll
rem ============================================================

set CONFIG=Release
if not "%~1"=="" set CONFIG=%~1

set VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe
if not exist "%VSWHERE%" set VSWHERE=%ProgramFiles%\Microsoft Visual Studio\Installer\vswhere.exe
if not exist "%VSWHERE%" (
    echo [错误] 未找到 vswhere.exe
    echo         请先安装 Visual Studio 2019 或 2022, 并勾选 ".NET 桌面开发" 工作负载。
    echo         下载: https://visualstudio.microsoft.com/downloads/
    exit /b 1
)

set MSBUILD=
for /f "usebackq tokens=*" %%i in (`"%VSWHERE%" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do set MSBUILD=%%i
if not defined MSBUILD (
    echo [错误] 未找到 MSBuild.exe, 请确认 Visual Studio 安装了 MSBuild 组件。
    exit /b 1
)
echo [1/3] MSBuild: %MSBUILD%

if exist packages\SMBLibrary.1.5.8.1\lib\net40\SMBLibrary.dll (
    echo [2/3] NuGet 依赖已存在, 跳过还原。
) else (
    echo [2/3] 还原 NuGet 依赖 SMBLibrary ...
    set NUGET=%~dp0tools\nuget.exe
    if not exist "%NUGET%" (
        if not exist "%~dp0tools" mkdir "%~dp0tools"
        powershell -NoProfile -Command "Invoke-WebRequest -Uri https://dist.nuget.org/win-x86-commandline/latest/nuget.exe -OutFile '%NUGET%'"
    )
    if not exist "%NUGET%" (
        echo [错误] nuget.exe 下载失败, 请手动下载后放到 tools\nuget.exe
        exit /b 1
    )
    "%NUGET%" restore Redfish.sln -PackagesDirectory packages -NonInteractive
    if errorlevel 1 (
        echo [错误] NuGet 还原失败, 请检查网络。
        exit /b 1
    )
)

echo [3/3] 编译 %CONFIG% ...
"%MSBUILD%" Redfish.sln /t:Rebuild /p:Configuration=%CONFIG% /p:Platform="Any CPU" /m /v:minimal
if errorlevel 1 (
    echo.
    echo [错误] 编译失败, 请查看上方输出。
    exit /b 1
)

set OUT=Redfish\bin\%CONFIG%
echo.
echo ============================================================
echo  编译成功
echo  程序目录: %CD%\%OUT%
echo  主程序:   %OUT%\Redfish.exe
echo ============================================================
dir /b "%OUT%\*.exe" "%OUT%\*.dll" 2>nul

rem 打包成 zip, 便于拷贝到其它机器
if exist "%OUT%\Redfish.exe" (
    powershell -NoProfile -Command "Compress-Archive -Path '%OUT%\*' -DestinationPath 'Redfish-%CONFIG%.zip' -Force"
    echo  已打包: Redfish-%CONFIG%.zip
)

echo.
echo 使用说明:
echo   Redfish.exe              打开界面
echo   Redfish.exe --install-service    安装并注册为 Windows 服务 (需管理员)
echo   日志开关: 主窗口 "启用日志" 勾选框
echo   共享别名: 选中共享后双击或点 "别名"
echo.
echo 注意: Redfish.exe 需要同目录下的 SMBLibrary.dll 与 SMBLibrary.Win32.dll 才能运行。
endlocal
