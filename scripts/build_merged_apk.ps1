# 把离线服务端运行时（.NET for Android 宿主）合并进重打包的游戏客户端 APK，产出「单包单图标」离线版。
#
# 输入：
#   work\client\client.apk                重打包的客户端（默认连 127.0.0.1:8090 并在启动时拉起同包 :offline 服务）
#   src\offline\...\publish\...-Signed.apk  .NET 宿主 APK（只取 lib/ assemblies/ classes.dex + AndroidManifest.xml 模板）
#   work\patchroot-lite\assets            精简 patchroot（343 文件 / 356 MB）
# 输出：dist\StarTrack-Offline-1.3.1.apk（包名改成 com.bilibili.xzgj.offline（-PackageName 可改），可与联机版 com.bilibili.xzgj 同时安装；
#       应用名「英雄传说：星之轨迹 离线版」；离线版专用 keystore startrack-offline.keystore 签名，与联机版不同签名）
#
# 用法： pwsh -ExecutionPolicy Bypass -File scripts\build_merged_apk.ps1
param(
    [string]$AndroidSdk = "E:\android-sdk",
    [string]$JavaHome = "D:\devTools\jdk-21",
    [string]$Python = "python",
    [string]$ClientApk = "",
    [string]$HostApk = "",
    [string]$PatchRootDir = "",
    [string]$OutApk = "",
    [string]$Version = "1.3.1",
    [string]$Keystore = "",
    [string]$PackageName = "com.bilibili.xzgj.offline",
    [int]$VersionCode = 0
)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
# 第二层增量更新要求 versionCode 每次发版递增（基线官方 322）；版本号记在 scripts\offline-version.txt
if ($VersionCode -le 0) {
    $vf = Join-Path $repo "scripts\offline-version.txt"
    if (Test-Path $vf) { $VersionCode = [int](Get-Content $vf -Raw).Trim() }
}
if (-not $ClientApk)    { $ClientApk = Join-Path $repo "work\client\client.apk" }
if (-not $HostApk)      { $HostApk = Join-Path $repo "src\offline\StarTrack.OfflineHost\bin\Release\net8.0-android\publish\com.startrack.offline.server-Signed.apk" }
if (-not $PatchRootDir) { $PatchRootDir = Join-Path $repo "work\patchroot-lite\assets" }
if (-not $OutApk)       { $OutApk = Join-Path $repo "dist\StarTrack-Offline-$Version.apk" }
if (-not $Keystore)     { $Keystore = Join-Path $repo "src\client\keys\startrack-offline.keystore" }

$buildTools = Join-Path $AndroidSdk "build-tools\34.0.0"
$zipalign = Join-Path $buildTools "zipalign.exe"
$apksigner = Join-Path $buildTools "apksigner.bat"
$mergeDir = Join-Path $repo "work\merged"
$unsigned = Join-Path $mergeDir "merged-unsigned.apk"
$aligned = Join-Path $mergeDir "merged-aligned.apk"
$env:JAVA_HOME = $JavaHome
$env:PATH = (Join-Path $JavaHome "bin") + ";" + $env:PATH

foreach ($p in @($ClientApk, $HostApk)) { if (-not (Test-Path $p)) { throw "missing: $p" } }
if (-not (Test-Path $PatchRootDir)) { throw "missing patchroot: $PatchRootDir" }
New-Item -ItemType Directory -Force -Path $mergeDir, (Split-Path $OutApk) | Out-Null

Write-Host "[1/4] merge client + host runtime + patchroot (versionCode=$VersionCode)"
$mergeArgs = @((Join-Path $repo "scripts\merge_into_client_apk.py"), "--client-apk", $ClientApk, "--host-apk", $HostApk, "--patchroot", $PatchRootDir, "--out", $unsigned, "--package", $PackageName)
if ($VersionCode -gt 0) { $mergeArgs += @("--version-code", "$VersionCode") }
if ($Version) { $mergeArgs += @("--version-name", "$Version") }
& $Python @mergeArgs
if ($LASTEXITCODE -ne 0) { throw "merge_into_client_apk.py failed: $LASTEXITCODE" }

Write-Host "[2/4] zipalign"
if (Test-Path $aligned) { Remove-Item $aligned -Force }
& $zipalign -p -f 4 $unsigned $aligned
if ($LASTEXITCODE -ne 0) { throw "zipalign failed: $LASTEXITCODE" }

Write-Host "[3/4] apksigner"
if (Test-Path $OutApk) { Remove-Item $OutApk -Force }
& $apksigner sign --ks $Keystore --ks-pass pass:startrack-offline --key-pass pass:startrack-offline --ks-key-alias startrack-offline --out $OutApk $aligned
if ($LASTEXITCODE -ne 0) { throw "apksigner failed: $LASTEXITCODE" }
Remove-Item $unsigned, $aligned -Force -ErrorAction SilentlyContinue

Write-Host "[4/4] verify"
& $apksigner verify $OutApk
if ($LASTEXITCODE -ne 0) { throw "apksigner verify failed" }
$aapt = Join-Path $buildTools "aapt2.exe"
$badging = & $aapt dump badging $OutApk 2>&1
$badging | Select-String -Pattern '^package:|^application-label:|^launchable-activity:|^native-code:' | ForEach-Object { $_.Line }

$fi = Get-Item $OutApk
Write-Host ("[done] {0}  ({1:N1} MB)  sha256={2}" -f $fi.FullName, ($fi.Length / 1MB), (Get-FileHash $OutApk -Algorithm SHA256).Hash)