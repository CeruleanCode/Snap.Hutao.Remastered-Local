param([switch]$NoBuild,[switch]$Launch)
$ErrorActionPreference='Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$proj = Join-Path $root 'src\Snap.Hutao.Remastered\Snap.Hutao.Remastered\Snap.Hutao.Remastered.csproj'
if(-not $NoBuild){
  & dotnet build $proj -c Release '-p:Platform=x64' --no-restore
  if($LASTEXITCODE -ne 0){ throw 'Release build failed' }
}
$out = Join-Path $root 'buildings\Snap.Hutao.Remastered\x64\Release\net11.0-windows10.0.26100.0\win-x64'
$exe = Join-Path $out 'Snap.Hutao.Remastered.exe'
if(-not (Test-Path -LiteralPath $exe)){ throw "Missing build output: $exe" }
Write-Output ('Build output ready: ' + $exe)
if($Launch){ Start-Process -FilePath $exe -WorkingDirectory $out }
