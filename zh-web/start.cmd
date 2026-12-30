@echo off
rem 启动本地中文版 autounattend.xml 生成器
rem 首次运行会自动编译，浏览器打开 http://127.0.0.1:5180 即可使用
setlocal
set "DOTNET_ROOT=%~dp0..\.dotnet"
if exist "%DOTNET_ROOT%\dotnet.exe" (
  set "PATH=%DOTNET_ROOT%;%PATH%"
) else (
  echo 未找到本地 .NET SDK：%DOTNET_ROOT%
  echo 请先在此目录运行 install-dotnet.cmd 安装 .NET SDK 10。
  pause
  exit /b 1
)
cd /d "%~dp0"
echo 正在启动… 浏览器访问 http://127.0.0.1:5180
dotnet run -p:TargetFrameworks=net10.0
pause
