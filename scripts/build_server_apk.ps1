# 构建「离线单机版」APK（Android 宿主 net8.0-android + 内嵌 patchroot 资源树）
#
# 两种形态：
#   默认（分体包，推荐/已验证）：
#     dist\StarTrack-Offline-Server-1.2.8.apk   服务端宿主 + 内嵌 1.4GB patchroot（约 1.46GB，首启释放到应用 files 目录）
#     dist\StarTrack-Offline-Client-1.2.8.apk   重打过的客户端（1.06GB，默认连 127.0.0.1:8090，启动时自动拉起服务端 Service）
#   单文件整合包（-SingleFile，约 2.46GB，仅 64 位设备实验性，未验证）：
#     dist\StarTrack-Offline-1.2.8.apk          上面两个合体（assets/client.apk 内嵌）
#     ⚠️ Android 上 >2GB 的 APK 在 32 位系统（含本仓库的 Android 9 x86 模拟器）读不了：
#        ziparchive: failed to read at offset 2577920035 → INSTALL_PARSE_FAILED_NOT_APK。
#
# 前置：work\patchroot\assets（本脚本会从 starTrack 项目 work\patchroot\assets 复制，约 1.3GB / 3774 文件）
#       work\client\client.apk（不存在时自动调用 scripts\build_client_apk.ps1）
#
# 用法： powershell -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1 [-SingleFile] [-SkipPatchrootCopy] [-SkipClientBuild]
param(
    [string]$StarTrackRoot = "E:\workbuddyWorkspace_master\starTrack",
    [string]$AndroidSdk = "E:\android-sdk",
    [string]$JavaHome = "D:\devTools\jdk-21",
    [string]$Dotnet = "D:\dotnet\dotnet.exe",
    [switch]$SingleFile,
    [switch]$SkipPatchrootCopy,
    [switch]$SkipClientBuild
)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$proj = Join-Path $repo "src\offline\StarTrack.OfflineHost\StarTrack.OfflineHost.csproj"
$patchrootDst = Join-Path $repo "work\patchroot\assets"
$clientApk = Join-Path $repo "work\client\client.apk"
$publishDir = Join-Path $repo "src\offline\StarTrack.OfflineHost\bin\Release\net8.0-android\publish"
$builtApk = Join-Path $publishDir "com.startrack.offline.server-Signed.apk"
$distDir = Join-Path $repo "dist"

$env:ANDROID_HOME = $AndroidSdk
$env:ANDROID_SDK_ROOT = $AndroidSdk
$env:JAVA_HOME = $JavaHome
$env:PATH = (Join-Path $JavaHome "bin") + ";" + $env:PATH
New-Item -ItemType Directory -Force -Path $distDir | Out-Null

# 1. patchroot 资源
if (-not (Test-Path (Join-Path $patchrootDst "holder\holderVersion.txt"))) {
    if ($SkipPatchrootCopy) { throw "work\patchroot\assets 不完整，且指定了 -SkipPatchrootCopy" }
    $src = Join-Path $StarTrackRoot "work\patchroot\assets"
    if (-not (Test-Path $src)) { throw "找不到 patchroot 源：$src" }
    Write-Host "[1/4] 复制 patchroot 资源（约 1.3GB）..."
    robocopy $src $patchrootDst /E /NFL /NDL /NJH /NJS /NP /MT:8 | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy 失败（exit $LASTEXITCODE）" }
} else {
    Write-Host "[1/4] work\patchroot\assets 已就绪"
}

# 2. 客户端 APK
if (-not (Test-Path $clientApk)) {
    if ($SkipClientBuild) { throw "缺少 work\client\client.apk，且指定了 -SkipClientBuild" }
    Write-Host "[2/4] 先构建客户端 APK"
    & (Join-Path $PSScriptRoot "build_client_apk.ps1") -StarTrackRoot $StarTrackRoot -AndroidSdk $AndroidSdk -JavaHome $JavaHome -Dotnet $Dotnet
    if ($LASTEXITCODE -ne 0) { throw "客户端 APK 构建失败" }
} else {
    Write-Host ("[2/4] 客户端 APK 已存在：{0:N1} MB" -f ((Get-Item $clientApk).Length / 1MB))
}

# 3. 发布服务端宿主 APK
$embed = if ($SingleFile) { "true" } else { "false" }
Write-Host "[3/4] dotnet publish StarTrack.OfflineHost (net8.0-android, Release, EmbedClientApk=$embed)"
$sw = [System.Diagnostics.Stopwatch]::StartNew()
& $Dotnet publish $proj -c Release -f net8.0-android --nologo -v:q "-p:AndroidSdkDirectory=$AndroidSdk" "-p:EmbedClientApk=$embed"
if ($LASTEXITCODE -ne 0) { throw "dotnet publish 失败（exit $LASTEXITCODE）" }
$sw.Stop()
Write-Host ("      publish 用时 {0:N0}s" -f $sw.Elapsed.TotalSeconds)
if (-not (Test-Path $builtApk)) { throw "发布产物不存在：$builtApk" }

# 4. 复制到 dist/ 并核对内嵌条目
if ($SingleFile) {
    $distApk = Join-Path $distDir "StarTrack-Offline-1.2.8.apk"
    Copy-Item $builtApk $distApk -Force
} else {
    $distApk = Join-Path $distDir "StarTrack-Offline-Server-1.2.8.apk"
    Copy-Item $builtApk $distApk -Force
    $distClient = Join-Path $distDir "StarTrack-Offline-Client-1.2.8.apk"
    Copy-Item $clientApk $distClient -Force
    Write-Host ("[out]  {0}  ({1:N0} MB)" -f $distClient, ((Get-Item $distClient).Length / 1MB))
}
$fi = Get-Item $distApk
Write-Host ("[4/4] [done] {0}  ({1:N0} MB)  sha256={2}" -f $fi.FullName, ($fi.Length / 1MB), (Get-FileHash $distApk -Algorithm SHA256).Hash)

Write-Host "核对内嵌条目："
& python -c @"
import zipfile
z = zipfile.ZipFile(r'$distApk')
names = z.namelist()
pr = [n for n in names if n.startswith('assets/patchroot/')]
print('  total entries:', len(names))
print('  assets/patchroot entries:', len(pr), ' (sampled):', pr[:2])
print('  has assets/client.apk:', 'assets/client.apk' in names, [i.file_size for i in z.infolist() if i.filename == 'assets/client.apk'])
print('  has AndroidManifest.xml / classes.dex:', 'AndroidManifest.xml' in names, any(n.endswith('.dex') for n in names))
"@