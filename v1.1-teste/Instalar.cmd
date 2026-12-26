@echo off
setlocal
pushd "%~dp0" || goto :falha
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" goto :semcsc
echo Preparando Gravity Circuit PT-BR 1.1...
"%CSC%" /nologo /optimize+ /codepage:65001 /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /resource:fonte\dados.zip,dados.zip /resource:fonte\bandeira.lua,bandeira.lua /target:winexe /out:GravityCircuit-PTBR-1.1.exe fonte\Tradutor.cs fonte\Bandeira.cs fonte\Auditoria.cs
if errorlevel 1 goto :falha
start "" "%CD%\GravityCircuit-PTBR-1.1.exe"
popd
exit /b 0
:semcsc
echo O compilador do .NET Framework 4.x para Windows de 64 bits nao foi encontrado.
:falha
echo Extraia a pasta completa do ZIP em um local gravavel antes de executar.
pause
exit /b 1
