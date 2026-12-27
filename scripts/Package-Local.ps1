# 胡桃工具箱（本地离线版）打包脚本
# 生成 Inno Setup 安装程序、免安装 ZIP 与 SHA256SUMS.txt，输出到 artifacts\release，并复制一份到仓库根目录的 dist。
param(
    [string]$Version,
    [switch]$SkipBuild,
    [switch]$NoInstaller,
    [switch]$NoPortable
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location -LiteralPath $root
$appDir = Join-Path $root 'src\Snap.Hutao.Remastered\Snap.Hutao.Remastered'
$proj = Join-Path $appDir 'Snap.Hutao.Remastered.csproj'

if (-not $Version) {
    [xml]$manifest = Get-Content -LiteralPath (Join-Path $appDir 'Package.appxmanifest') -Raw -Encoding UTF8
    $Version = $manifest.Package.Identity.Version
}
if ($Version -notmatch '^\d+\.\d+\.\d+\.\d+$') { throw "版本号无效: $Version（需要四段版本号，如 2.1.0.0）" }
Write-Host "打包版本: $Version"

if (-not $SkipBuild) {
    & dotnet build $proj -c Release '-p:Platform=x64' --no-restore
    if ($LASTEXITCODE -ne 0) { throw "Release 构建失败（退出码 $LASTEXITCODE）" }
}

$bin = Join-Path $root 'buildings\Snap.Hutao.Remastered\x64\Release\net11.0-windows10.0.26100.0\win-x64'
$exe = Join-Path $bin 'Snap.Hutao.Remastered.exe'
if (-not (Test-Path -LiteralPath $exe)) { throw "找不到构建输出: $exe" }

$artifacts = Join-Path $root 'artifacts\release'
$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $artifacts, $dist | Out-Null
$produced = @()

if (-not $NoPortable) {
    $stage = Join-Path $artifacts "Snap.Hutao.Remastered-$Version-win-x64"
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $stage | Out-Null
    Copy-Item -Path (Join-Path $bin '*') -Destination $stage -Recurse -Force
    Copy-Item -Path (Join-Path $root 'Installer\local\*') -Destination $stage -Force
    $zip = Join-Path $artifacts "Snap.Hutao.Remastered-$Version-win-x64-portable.zip"
    if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)
    Write-Host "免安装包: $zip"
    $produced += $zip
}

if (-not $NoInstaller) {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
        'C:\Program Files (x86)\Inno Setup 6\ISCC.exe',
        'C:\Program Files\Inno Setup 6\ISCC.exe',
        'C:\Program Files (x86)\Inno Setup 7\ISCC.exe',
        'C:\Program Files\Inno Setup 7\ISCC.exe'
    )
    $iscc = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (-not $iscc) {
        $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($cmd) { $iscc = $cmd.Source }
    }
    if (-not $iscc) { throw '未找到 Inno Setup 编译器 ISCC.exe（需要 Inno Setup 6 或 7）。可用 -NoInstaller 只生成免安装包。' }
    Write-Host "Inno Setup: $iscc"

    $publish = Join-Path $root 'Installer\Publish'
    if (Test-Path -LiteralPath $publish) { Remove-Item -LiteralPath $publish -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $publish | Out-Null
    Copy-Item -Path (Join-Path $bin '*') -Destination $publish -Recurse -Force
    try {
        & $iscc "/dMyAppVersion=$Version" (Join-Path $root 'Installer\installer.iss')
        if ($LASTEXITCODE -ne 0) { throw "ISCC 编译失败（退出码 $LASTEXITCODE）" }
    } finally {
        if (Test-Path -LiteralPath $publish) { Remove-Item -LiteralPath $publish -Recurse -Force }
    }

    $setup = Join-Path $root "publish\Snap.Hutao.Remastered-$Version-Setup.exe"
    if (-not (Test-Path -LiteralPath $setup)) { throw "未找到安装程序输出: $setup" }
    $setupOut = Join-Path $artifacts "Snap.Hutao.Remastered-$Version-Setup.exe"
    Copy-Item -LiteralPath $setup -Destination $setupOut -Force
    Write-Host "安装程序: $setupOut"
    $produced += $setupOut
}

$lines = @()
foreach ($f in $produced) {
    $hash = (Get-FileHash -LiteralPath $f -Algorithm SHA256).Hash.ToLowerInvariant()
    $lines += "$hash  $(Split-Path -Leaf $f)"
}
$hashFile = Join-Path $artifacts 'SHA256SUMS.txt'
[System.IO.File]::WriteAllLines($hashFile, [string[]]$lines, (New-Object System.Text.UTF8Encoding($false)))
Write-Host "校验和: $hashFile"

foreach ($f in $produced) {
    Copy-Item -LiteralPath $f -Destination $dist -Force
}
Copy-Item -LiteralPath $hashFile -Destination $dist -Force
Write-Host "安装包已复制到: $dist"
