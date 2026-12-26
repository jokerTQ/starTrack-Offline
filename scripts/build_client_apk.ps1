# 构建「离线单机版」客户端 APK（基于官方 1.2.8 原包重打包）
#
# 做的事：
#   1. 从官方 APK 的 assets/bin/Data/Managed/*.dll 解出编译引用到 extract/official/（已存在则跳过）
#   2. dotnet build 本仓库 src/client/Assembly-CSharp（已改：默认连 127.0.0.1:8090 + 启动时拉起离线服务端 Service）
#   3. 7z 把新 Assembly-CSharp.dll 塞回官方 APK
#   4. patch_manifest_sdk.py 升 targetSdk 28 + usesCleartextTraffic=true，7z 塞回 AndroidManifest.xml
#   5. zipalign + apksigner（离线版专用 keystore startrack-offline.keystore，storepass/keypass=startrack-offline，alias=startrack-offline；与联机版 startrack.keystore 不同签名）
# 产物：work/client/client.apk（随后由 build_server_apk.ps1 作为 assets/client.apk 内嵌进服务端 APK）
#
# 用法： powershell -ExecutionPolicy Bypass -File scripts\build_client_apk.ps1
param(
    [string]$StarTrackRoot = "E:\workbuddyWorkspace_master\starTrack",
    [string]$AndroidSdk = "E:\android-sdk",
    [string]$JavaHome = "D:\devTools\jdk-21",
    [string]$Dotnet = "D:\dotnet\dotnet.exe",
    [string]$SevenZip = "C:\Program Files\7-Zip\7z.exe",
    [string]$Python = "python"
)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$officialApk = Join-Path $StarTrackRoot "raw\yxcsxzgj_1.2.8_20200423.apk"
$refsDir = Join-Path $repo "extract\official"
$clientProj = Join-Path $repo "src\client\Assembly-CSharp\Assembly-CSharp.csproj"
$workDir = Join-Path $repo "work\client"
$stageDir = Join-Path $workDir "stage"
$keystore = Join-Path $repo "src\client\keys\startrack-offline.keystore"
$manifestPatch = Join-Path $repo "scripts\patch_manifest_sdk.py"

$buildTools = Join-Path $AndroidSdk "build-tools\34.0.0"
$zipalign = Join-Path $buildTools "zipalign.exe"
$aapt2 = Join-Path $buildTools "aapt2.exe"
$apksigner = Join-Path $buildTools "apksigner.bat"
if (-not (Test-Path $apksigner)) { $apksigner = Join-Path $buildTools "apksigner.jar" }
$env:JAVA_HOME = $JavaHome
$env:PATH = (Join-Path $JavaHome "bin") + ";" + $env:PATH

function Invoke-Native {
    param([string]$Exe, [string[]]$Arguments, [string]$What)
    & $Exe @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$What 失败（exit $LASTEXITCODE）：$Exe $($Arguments -join ' ')" }
}

if (-not (Test-Path $officialApk)) { throw "找不到官方客户端 APK：$officialApk" }
if (-not (Test-Path $keystore)) { throw "找不到 keystore：$keystore" }
New-Item -ItemType Directory -Force -Path $workDir, $stageDir, $refsDir | Out-Null

# 1. 解出编译引用 DLL
if (-not (Test-Path (Join-Path $refsDir "UnityEngine.dll"))) {
    Write-Host "[1/5] 从官方 APK 解出 assets/bin/Data/Managed/*.dll -> extract\official"
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [System.IO.Compression.ZipFile]::OpenRead($officialApk)
    try {
        $n = 0
        foreach ($e in $zip.Entries) {
            if ($e.FullName -like "assets/bin/Data/Managed/*.dll" -and $e.FullName.IndexOf('/', "assets/bin/Data/Managed/".Length) -lt 0 -and $e.Length -gt 0) {
                $outFile = Join-Path $refsDir ([System.IO.Path]::GetFileName($e.FullName))
                [System.IO.Compression.ZipFileExtensions]::ExtractToFile($e, $outFile, $true)
                $n++
            }
        }
        Write-Host "      解出 $n 个 DLL"
    } finally { $zip.Dispose() }
} else {
    Write-Host "[1/5] extract\official 已存在，跳过解包"
}

# 2. 编译 Assembly-CSharp.dll
Write-Host "[2/5] dotnet build Assembly-CSharp (net35)"
Invoke-Native -Exe $Dotnet -Arguments @("build", $clientProj, "-c", "Release", "--nologo", "-v:q") -What "客户端编译"
$builtDll = Join-Path $repo "src\client\Assembly-CSharp\bin\Release\net35\Assembly-CSharp.dll"
if (-not (Test-Path $builtDll)) { throw "编译产物不存在：$builtDll" }

# 3. 替换 APK 里的 Assembly-CSharp.dll
Write-Host "[3/5] 替换 Assembly-CSharp.dll 并改 AndroidManifest"
$baseApk = Join-Path $workDir "base.apk"
$alignedApk = Join-Path $workDir "aligned.apk"
$clientApk = Join-Path $workDir "client.apk"
Copy-Item $officialApk $baseApk -Force
$managedDir = Join-Path $stageDir "assets\bin\Data\Managed"
New-Item -ItemType Directory -Force -Path $managedDir | Out-Null
Copy-Item $builtDll (Join-Path $managedDir "Assembly-CSharp.dll") -Force
Push-Location $stageDir
try {
    Invoke-Native -Exe $SevenZip -Arguments @("u", "-tzip", $baseApk, "assets\bin\Data\Managed\Assembly-CSharp.dll", "-mx0") -What "7z 替换 DLL"
    # 4. Manifest：targetSdk 28 + usesCleartextTraffic
    Invoke-Native -Exe $Python -Arguments @($manifestPatch, $baseApk, (Join-Path $stageDir "AndroidManifest.xml")) -What "清单补丁"
    Invoke-Native -Exe $SevenZip -Arguments @("u", "-tzip", $baseApk, "AndroidManifest.xml", "-mx0") -What "7z 替换 Manifest"
} finally { Pop-Location }

# 5. zipalign + 签名
Write-Host "[4/5] zipalign"
if (Test-Path $alignedApk) { Remove-Item $alignedApk -Force }
Invoke-Native -Exe $zipalign -Arguments @("-p", "-f", "4", $baseApk, $alignedApk) -What "zipalign"
Write-Host "[5/5] apksigner 签名"
if (Test-Path $clientApk) { Remove-Item $clientApk -Force }
if ($apksigner -like "*.bat") {
    Invoke-Native -Exe $apksigner -Arguments @("sign", "--ks", $keystore, "--ks-pass", "pass:startrack-offline", "--key-pass", "pass:startrack-offline", "--ks-key-alias", "startrack-offline", "--out", $clientApk, $alignedApk) -What "apksigner"
} else {
    Invoke-Native -Exe (Join-Path $JavaHome "bin\java.exe") -Arguments @("-jar", $apksigner, "sign", "--ks", $keystore, "--ks-pass", "pass:startrack-offline", "--key-pass", "pass:startrack-offline", "--ks-key-alias", "startrack-offline", "--out", $clientApk, $alignedApk) -What "apksigner"
}

# 清理中间大文件（base/aligned 各 1GB，只留最终 client.apk）
Remove-Item $baseApk, $alignedApk -Force -ErrorAction SilentlyContinue
$fi = Get-Item $clientApk
Write-Host ("[done] {0}  ({1:N1} MB)  sha256={2}" -f $fi.FullName, ($fi.Length / 1MB), (Get-FileHash $clientApk -Algorithm SHA256).Hash)