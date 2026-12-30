@echo off
rem 在当前目录安装 .NET SDK 10（无需管理员权限，约 300MB）
setlocal
set "ROOT=%~dp0..\.dotnet"
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$ErrorActionPreference='Stop'; Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force; Invoke-WebRequest -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile '%ROOT%\dotnet-install.ps1'; & '%ROOT%\dotnet-install.ps1' -Channel 10.0 -InstallDir '%ROOT' -NoPath"
if errorlevel 1 (
  echo 安装失败，请检查网络。
  pause
  exit /b 1
)
echo 安装完成：%ROOT%
pause
