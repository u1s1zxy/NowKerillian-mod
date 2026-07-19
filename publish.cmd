@echo off
setlocal

dotnet publish balala.csproj -c Release %*
if errorlevel 1 (
    echo publish failed. >&2
    exit /b 1
)

endlocal
