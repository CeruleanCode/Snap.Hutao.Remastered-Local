param([switch]$NoBuild,[switch]$Launch)
$ErrorActionPreference='Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$proj = Join-Path $root 'src\Snap.Hutao.Remastered\Snap.Hutao.Remastered\Snap.Hutao.Remastered.csproj'
if(-not $NoBuild){
  dotnet build $proj -c Release -p:Platform=x64 --no-restore
  if($LASTEXITCODE -ne 0){ throw 'Release build failed' }
}
$src = Join-Path $root 'src\Snap.Hutao.Remastered\Snap.Hutao.Remastered\bin\x64\Release\net11.0-windows10.0.26100.0\win-x64'
$dst = Join-Path $env:LOCALAPPDATA 'Programs\SnapHutaoRemastered'
New-Item -ItemType Directory -Force -Path $dst | Out-Null
Copy-Item -Path (Join-Path $src '*') -Destination $dst -Recurse -Force
$exe = Join-Path $dst 'Snap.Hutao.Remastered.exe'
Write-Output ('Deployed to ' + $exe)
if($Launch){ Start-Process -FilePath $exe }
