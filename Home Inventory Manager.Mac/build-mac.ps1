# Builds the Mac version of Home Inventory Manager on this Windows PC.
#
#     powershell -ExecutionPolicy Bypass -File build-mac.ps1
#
# Result: C:\Publish\Mac\Home-Inventory-Manager-Mac.zip
# Copy the zip to the Mac, unzip it, and in Terminal run:  bash install-on-mac.sh
#
# Both kinds of Mac are built (Apple Silicon = arm64, Intel = x64); the install script picks the right one.
# Each is self-contained, so the Mac doesn't need .NET installed.

$ErrorActionPreference = 'Stop'
$project = $PSScriptRoot
$out     = 'C:\Publish\Mac'
$stage   = Join-Path $out 'Home-Inventory-Manager-Mac'
$appName = 'Home Inventory Manager.app'

if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force $stage | Out-Null

# app icon as PNG (the install script turns it into the Mac .icns). The Windows icon's largest
# image is only 64x64, so it is scaled up to 256x256, the smallest size Mac app icons look right at.
Add-Type -AssemblyName System.Drawing
$iconPng = Join-Path $out 'AppIcon.png'
$small = [System.Drawing.Image]::FromFile((Join-Path $project 'Assets\AppIcon.png'))
$bmp = New-Object System.Drawing.Bitmap 256, 256
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.DrawImage($small, 0, 0, 256, 256)
$g.Dispose(); $small.Dispose()
$bmp.Save($iconPng, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()

foreach ($arch in 'arm64', 'x64') {
    Write-Host "Building for $arch Macs..." -ForegroundColor Cyan
    $publish = Join-Path $out "publish-him-$arch"
    if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }

    dotnet publish (Join-Path $project 'Home Inventory Manager.Mac.csproj') -c Release -r "osx-$arch" --self-contained true -p:UseAppHost=true -o $publish
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed for $arch" }
    if (-not (Test-Path (Join-Path $publish 'libe_sqlite3.dylib'))) { throw "The SQLite library (libe_sqlite3.dylib) is missing for $arch" }

    # Home Inventory Manager.app/Contents/{Info.plist, MacOS/<program files>, Resources/AppIcon.png}
    $app = Join-Path $stage "$arch\$appName"
    $macos = Join-Path $app 'Contents\MacOS'
    $res = Join-Path $app 'Contents\Resources'
    New-Item -ItemType Directory -Force $macos, $res | Out-Null
    Copy-Item (Join-Path $publish '*') $macos -Recurse
    Get-ChildItem $macos -Filter *.pdb | Remove-Item
    Copy-Item (Join-Path $project 'Mac\Info.plist') (Join-Path $app 'Contents\Info.plist')
    Copy-Item $iconPng (Join-Path $res 'AppIcon.png')

    Remove-Item $publish -Recurse -Force
}

# the install script must keep Unix line endings
$script = (Get-Content (Join-Path $project 'Mac\install-on-mac.sh') -Raw) -replace "`r`n", "`n"
[IO.File]::WriteAllText((Join-Path $stage 'install-on-mac.sh'), $script)
Copy-Item (Join-Path $project 'README-Mac.txt') $stage

$zip = Join-Path $out 'Home-Inventory-Manager-Mac.zip'
if (Test-Path $zip) { Remove-Item $zip }
# (zipped by hand so the paths use "/" - Compress-Archive in Windows PowerShell writes "\", which Mac tools can mis-read)
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::Open($zip, 'Create')
try {
    Get-ChildItem $stage -Recurse -File | ForEach-Object {
        $entry = 'Home-Inventory-Manager-Mac/' + $_.FullName.Substring($stage.Length + 1).Replace('\', '/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $_.FullName, $entry, 'Optimal') | Out-Null
    }
} finally { $archive.Dispose() }
Remove-Item $iconPng

Write-Host ""
Write-Host "Done: $zip" -ForegroundColor Green
