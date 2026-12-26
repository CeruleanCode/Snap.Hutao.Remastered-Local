# 胡桃工具箱（本地离线版）卸载脚本
# 移除免安装包安装的程序文件、快捷方式与 hutao:// 协议注册；
# 用户数据目录 %LOCALAPPDATA%\SnapHutaoRemastered 默认保留，可用 -PurgeData 一并删除。
param([switch]$PurgeData)

$ErrorActionPreference = 'Stop'
$dest = Join-Path $env:LOCALAPPDATA 'Programs\SnapHutaoRemastered'
$destFull = [System.IO.Path]::GetFullPath($dest).TrimEnd('\')

Get-Process -Name 'Snap.Hutao.Remastered' -ErrorAction SilentlyContinue | Where-Object {
    try { $_.Path -and $_.Path.StartsWith($destFull + '\', [System.StringComparison]::OrdinalIgnoreCase) } catch { $false }
} | ForEach-Object {
    Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
}
Start-Sleep -Milliseconds 500

$links = @(
    (Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\胡桃工具箱.lnk')
)
$desktop = [Environment]::GetFolderPath('Desktop')
if ($desktop) { $links += (Join-Path $desktop '胡桃工具箱.lnk') }
foreach ($link in $links) {
    if (Test-Path -LiteralPath $link) { Remove-Item -LiteralPath $link -Force }
}

$proto = 'HKCU:\Software\Classes\hutao'
if (Test-Path $proto) {
    $command = (Get-ItemProperty -Path "$proto\shell\open\command" -ErrorAction SilentlyContinue).'(default)'
    if ($command -and $command.ToLowerInvariant().Contains($destFull.ToLowerInvariant())) {
        Remove-Item -Path $proto -Recurse -Force
    }
}

if (Test-Path -LiteralPath $dest) {
    Remove-Item -LiteralPath $dest -Recurse -Force
    Write-Host "已移除程序目录: $dest"
} else {
    Write-Host "未找到程序目录: $dest"
}

if ($PurgeData) {
    $data = Join-Path $env:LOCALAPPDATA 'SnapHutaoRemastered'
    if (Test-Path -LiteralPath $data) {
        Remove-Item -LiteralPath $data -Recurse -Force
        Write-Host "已移除用户数据: $data"
    }
}

Write-Host '卸载完成。'
