# Compila NoBlackZone con el compilador incluido en Windows. -Test ejecuta antes las pruebas.
param([switch]$Test)
$ErrorActionPreference = 'Stop'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$dist = Join-Path $PSScriptRoot 'dist'
$src = Join-Path $PSScriptRoot 'src\NoBlackZone.cs'
$common = '/nologo', '/codepage:65001', '/target:winexe', '/r:System.Management.dll', '/r:System.Web.Extensions.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll'
foreach ($img in 'logo.png', 'mini.png', 'nombre.png') { $common += "/resource:$(Join-Path $PSScriptRoot "assets\$img"),$img" }
New-Item -ItemType Directory -Force $dist | Out-Null

if ($Test) {
    $exe = Join-Path $dist 'Tests.exe'
    $log = Join-Path $dist 'tests.txt'
    & $csc $common /define:TEST "/out:$exe" $src (Join-Path $PSScriptRoot 'tests\Tests.cs')
    if ($LASTEXITCODE -ne 0) { throw 'No compilan las pruebas' }
    $run = Start-Process $exe -ArgumentList "`"$log`"" -Wait -PassThru
    Get-Content $log -Encoding UTF8
    if ($run.ExitCode -ne 0) { throw 'Hay pruebas que fallan' }
}

& $csc $common /optimize "/win32icon:$(Join-Path $PSScriptRoot 'assets\NoBlackZone.ico')" "/out:$(Join-Path $dist 'NoBlackZone.exe')" $src
if ($LASTEXITCODE -ne 0) { throw 'No compila' }
'Compilado en dist\NoBlackZone.exe'
