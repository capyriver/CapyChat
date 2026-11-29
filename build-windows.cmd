@echo off
rem Builds CapyChat AI: interface (src\ui -> src\ui.html), locale check, then the Windows EXE.
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Install the free .NET SDK 8 from https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
set NODE=%~dp0runtime\node\node.exe
"%NODE%" tools\extract-backend-text.cjs || goto failed
"%NODE%" tools\check-i18n.cjs || goto failed
"%NODE%" tools\build-ui.cjs || goto failed
dotnet publish src\LocalChat.csproj -c Release -r win-x64 -o publish || goto failed
xcopy /E /I /Y runtime publish\runtime >nul
echo EXE: %~dp0publish\CapyChatAI.exe - keep publish\runtime next to it
pause
exit /b 0
:failed
echo Build failed. See errors above.
pause
exit /b 1
