<#
.SYNOPSIS
  Compiles "StepMania Windows Builder.exe" from launcher.cs.

.DESCRIPTION
  Uses the C# compiler that is part of Windows (.NET Framework 4): nothing to install or download.
  Only needed after changing launcher.cs, launcher.manifest or builder.ico: the compiled .exe is
  part of the builder. Every compilation gives a slightly different file, even from the same code.

.EXAMPLE
  .\scripts\launcher\build-launcher.ps1
#>
[CmdletBinding()]
param(
    [string]$OutFile      # default: "StepMania Windows Builder.exe" in the builder's folder
)

$ErrorActionPreference = 'Stop'
$here    = Split-Path -Parent $MyInvocation.MyCommand.Path
$scripts = Split-Path -Parent $here
if (-not $OutFile) { $OutFile = Join-Path (Split-Path -Parent $scripts) 'StepMania Windows Builder.exe' }

$csc = 'Framework64', 'Framework' | ForEach-Object { Join-Path $env:SystemRoot "Microsoft.NET\$_\v4.0.30319\csc.exe" } |
       Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $csc) { throw 'The C# compiler of .NET Framework 4 was not found in this Windows.' }

& $csc /nologo /target:winexe /platform:anycpu /optimize+ /warnaserror+ `
    /reference:System.dll /reference:System.Windows.Forms.dll `
    "/win32icon:$(Join-Path $scripts 'builder.ico')" `
    "/win32manifest:$(Join-Path $here 'launcher.manifest')" `
    "/out:$OutFile" `
    (Join-Path $here 'launcher.cs')
if ($LASTEXITCODE -ne 0) { throw "The compiler failed (exit code $LASTEXITCODE)." }

$f = Get-Item -LiteralPath $OutFile
Write-Host "Compiled: $($f.FullName) ($([math]::Round($f.Length / 1KB)) KB)" -ForegroundColor Green
Write-Host "SHA256:   $((Get-FileHash -LiteralPath $OutFile -Algorithm SHA256).Hash)"
