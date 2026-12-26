# 胡桃工具箱（本地离线版）免安装包安装脚本
# 将本目录的程序文件复制到 %LOCALAPPDATA%\Programs\SnapHutaoRemastered，
# 创建开始菜单/桌面快捷方式，并注册 hutao:// 协议（写入 HKCU）。
param([switch]$NoLaunch)

$ErrorActionPreference = 'Stop'
$source = $PSScriptRoot
$exeName = 'Snap.Hutao.Remastered.exe'
$dest = Join-Path $env:LOCALAPPDATA 'Programs\SnapHutaoRemastered'
$sourceFull = [System.IO.Path]::GetFullPath($source).TrimEnd('\')
$destFull = [System.IO.Path]::GetFullPath($dest).TrimEnd('\')

if ($sourceFull -ieq $destFull) {
    throw '当前目录就是安装目录，请先把压缩包解压到其他目录再运行安装脚本。'
}
if (-not (Test-Path -LiteralPath (Join-Path $source $exeName))) {
    throw "当前目录缺少 $exeName，请在解压后的完整目录中运行安装脚本。"
}

# 关闭从目标安装目录运行的旧实例，避免文件占用
Get-Process -Name 'Snap.Hutao.Remastered' -ErrorAction SilentlyContinue | Where-Object {
    try { $_.Path -and $_.Path.StartsWith($destFull + '\', [System.StringComparison]::OrdinalIgnoreCase) } catch { $false }
} | ForEach-Object {
    Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 300
}

New-Item -ItemType Directory -Force -Path $dest | Out-Null
Copy-Item -Path (Join-Path $source '*') -Destination $dest -Recurse -Force

$exe = Join-Path $dest $exeName
$icon = Join-Path $dest 'Assets\Logo.ico'
if (-not (Test-Path -LiteralPath $icon)) { $icon = $exe }

$shell = New-Object -ComObject WScript.Shell
function New-AppShortcut([string]$linkPath) {
    $dir = Split-Path -Parent $linkPath
    if (-not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    $lnk = $shell.CreateShortcut($linkPath)
    $lnk.TargetPath = $exe
    $lnk.WorkingDirectory = $dest
    $lnk.IconLocation = "$icon,0"
    $lnk.Description = '胡桃工具箱（本地离线版）'
    $lnk.Save()
}

New-AppShortcut (Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\胡桃工具箱.lnk')
$desktop = [Environment]::GetFolderPath('Desktop')
if ($desktop) { New-AppShortcut (Join-Path $desktop '胡桃工具箱.lnk') }

# 注册 hutao:// 协议（与程序启动时 RuntimeEnvironment.TryRegisterProtocol 写入的内容一致）
$proto = 'HKCU:\Software\Classes\hutao'
New-Item -Path "$proto\shell\open\command" -Force | Out-Null
Set-ItemProperty -Path $proto -Name '(default)' -Value 'URL:hutao'
Set-ItemProperty -Path $proto -Name 'URL Protocol' -Value ''
Set-ItemProperty -Path "$proto\shell\open\command" -Name '(default)' -Value ('"' + $exe + '" "%1"')

Write-Host "已安装到: $dest"
if (-not $NoLaunch) {
    Start-Process -FilePath $exe -WorkingDirectory $dest
}
