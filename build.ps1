# Compila NoBlackZone con el compilador incluido en Windows. -Test ejecuta antes las pruebas; -Installer crea ademas el instalador (necesita Inno Setup 6).
param([switch]$Test, [switch]$Installer)
$ErrorActionPreference = 'Stop'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$dist = Join-Path $PSScriptRoot 'dist'
$src = Join-Path $PSScriptRoot 'src\NoBlackZone.cs'
$common = '/nologo', '/codepage:65001', '/target:winexe', '/r:System.Management.dll', '/r:System.Web.Extensions.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll'
foreach ($img in 'logo.png', 'mini.png', 'nombre.png') { $common += "/resource:$(Join-Path $PSScriptRoot "assets\$img"),$img" }
foreach ($md in 'CHANGELOG.md', 'CHANGELOG.en.md') { $common += "/resource:$(Join-Path $PSScriptRoot $md),$md" }
foreach ($img in Get-ChildItem (Join-Path $PSScriptRoot 'assets\escenas') -Filter *.png) { $common += "/resource:$($img.FullName),$($img.Name)" }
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

if ($Installer) {
    $iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:ProgramFiles\Inno Setup 6\ISCC.exe" | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $iscc) { throw 'Falta Inno Setup 6: https://jrsoftware.org/isinfo.php' }
    # Logo cuadrado para la ventana del instalador
    Add-Type -AssemblyName System.Drawing
    $logo = [Drawing.Image]::FromFile((Join-Path $PSScriptRoot 'assets\logo.png')); $bmp = New-Object Drawing.Bitmap 220, 220, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [Drawing.Graphics]::FromImage($bmp); $g.InterpolationMode = 'HighQualityBicubic'
    $k = [Math]::Min(220 / $logo.Width, 220 / $logo.Height); $w = $logo.Width * $k; $h = $logo.Height * $k
    $g.DrawImage($logo, [single]((220 - $w) / 2), [single]((220 - $h) / 2), [single]$w, [single]$h)
    $bmp.Save((Join-Path $dist 'instalador.png'), [Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $bmp.Dispose(); $logo.Dispose()
    & $iscc /Qp (Join-Path $PSScriptRoot 'installer\NoBlackZone.iss')
    if ($LASTEXITCODE -ne 0) { throw 'No se ha podido crear el instalador' }
    'Creado dist\NoBlackZone-Instalador.exe'
}
