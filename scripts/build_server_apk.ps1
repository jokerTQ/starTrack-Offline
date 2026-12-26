# 构建「离线单机版」的 .NET for Android 宿主（net8.0-android）——**仅作合并模板，不是交付物**。
#
# 正式交付物只由 scripts\build_merged_apk.ps1 产出：把本脚本 publish 出来的宿主 APK 合并进客户端
#   → 单 App 包名 com.bilibili.xzgj.offline，离线专用 keystore 签名（可覆盖旧版、旧存档续用）。
# 本脚本输出：src\offline\StarTrack.OfflineHost\bin\Release\net8.0-android\publish\com.startrack.offline.server-Signed.apk
#   里面只有 lib/ assemblies/ classes2.dex / AndroidManifest.xml 模板 / assets/data overlay 会被合并脚本取用。
#   千万不要把这里的宿主 APK 当成品发：它是隐藏外壳（包名 com.startrack.offline.server、.NET Android
#   debug keystore 签名、首次运行再装内嵌 client.apk），与旧版包名/签名都不同，装不上覆盖、存档隔离。
#   -TemplateOnly 时不会往 dist\ 复制（默认只有显式 -ToDist 才复制）。
#
# 用法： pwsh -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1 [-TemplateOnly] [-SkipPatchrootCopy]
#   -PatchRootDir 可指定替代的 patchroot 资源目录。
param(
    [string]$StarTrackRoot = "E:\workbuddyWorkspace_master\starTrack",
    [string]$AndroidSdk = "E:\android-sdk",
    [string]$JavaHome = "D:\devTools\jdk-21",
    [string]$Dotnet = "D:\dotnet\dotnet.exe",
    [switch]$TemplateOnly,
    [switch]$SkipPatchrootCopy,
    [switch]$SkipClientBuild,
    [string]$PatchRootDir = ""
)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$proj = Join-Path $repo "src\offline\StarTrack.OfflineHost\StarTrack.OfflineHost.csproj"

# 0. 服务端只读 overlay（战板名册 story/tower/training、社交名册种子）：
#    打进 assets/data，首启由 OfflineServerRuntime 释放到 FilesDir/data。
#    掉落/塔楼层/副本/raid 关卡编排走 OfflineCore 内嵌默认，无需外部文件。
$dataDst = Join-Path $repo "work\data"
New-Item -ItemType Directory -Force -Path $dataDst | Out-Null
foreach ($f in @("battle-rosters.json", "social.json")) {
    $src = Join-Path $StarTrackRoot "work\$f"
    if (Test-Path $src) { Copy-Item $src (Join-Path $dataDst $f) -Force }
    else { Write-Host "  [warn] 缺少 overlay 源：$src" }
}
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
$liteDst = Join-Path $repo "work\patchroot-lite\assets"
if ($PatchRootDir -ne "") {
    if (-not (Test-Path (Join-Path $PatchRootDir "holder\holderVersion.txt"))) { throw "指定的 -PatchRootDir 不完整：$PatchRootDir" }
    $patchrootDst = (Resolve-Path $PatchRootDir).Path
    Write-Host "[1/4] 使用指定 patchroot：$patchrootDst"
} elseif (Test-Path (Join-Path $liteDst "holder\holderVersion.txt")) {
    $patchrootDst = $liteDst
    Write-Host "[1/4] 使用精简 patchroot：work\patchroot-lite\assets（约 356MB；完整树用 -PatchRootDir work\patchroot\assets）"
} elseif (-not (Test-Path (Join-Path $patchrootDst "holder\holderVersion.txt"))) {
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

# 3. 发布服务端宿主 APK（合并模板；不内嵌 client.apk，不带整棵 patchroot——合并脚本会从 work\patchroot-lite 取）
Write-Host "[3/4] dotnet publish StarTrack.OfflineHost (net8.0-android, Release, template only)"
$sw = [System.Diagnostics.Stopwatch]::StartNew()
& $Dotnet publish $proj -c Release -f net8.0-android --nologo -v:q "-p:AndroidSdkDirectory=$AndroidSdk" "-p:EmbedClientApk=false" "-p:EmbeddedPatchRoot=$repo\work\no-patchroot-for-template"
if ($LASTEXITCODE -ne 0) { throw "dotnet publish 失败（exit $LASTEXITCODE）" }
$sw.Stop()
Write-Host ("      publish 用时 {0:N0}s" -f $sw.Elapsed.TotalSeconds)
if (-not (Test-Path $builtApk)) { throw "发布产物不存在：$builtApk" }
$fi = Get-Item $builtApk
Write-Host ("[4/4] [template] {0}  ({1:N0} MB)  sha256={2}" -f $fi.FullName, ($fi.Length / 1MB), (Get-FileHash $builtApk -Algorithm SHA256).Hash)
Write-Host "下一步：pwsh -File scripts\build_merged_apk.ps1  # 合并进客户端 → dist\StarTrack-Offline-1.2.8.apk"

Write-Host "核对模板条目："
& python -c @"
import zipfile
z = zipfile.ZipFile(r'$builtApk')
names = z.namelist()
d = [n for n in names if n.startswith('assets/data/') and not n.endswith('/')]
print('  total entries:', len(names))
print('  assets/data overlay:', d)
print('  has AndroidManifest.xml / classes.dex:', 'AndroidManifest.xml' in names, any(n.endswith('.dex') for n in names))
"@