@echo off
rem ============================================================================
rem  Opens the window of StepMania Windows Builder, like the .exe in the main
rem  folder does. Use this one if an antivirus blocks the .exe, or to see the
rem  error when the window does not open (this console stays open meanwhile).
rem ============================================================================
powershell.exe -NoProfile -ExecutionPolicy Bypass -STA -File "%~dp0..\scripts\gui.ps1"
if errorlevel 1 pause
