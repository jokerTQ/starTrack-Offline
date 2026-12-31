# Creates / refreshes the Desktop shortcut for the offline single-player version:
#   "StarTrack <single-player>" -> scripts\launch_offline.bat
#     (boots AVD startrack64 when needed, then opens com.bilibili.xzgj.offline)
#
# Run with:  powershell -NoProfile -ExecutionPolicy Bypass -File scripts\make_desktop_shortcut.ps1
#
# Keep every string VALUE ASCII-only, i.e. build Chinese from code points. Windows PowerShell 5.1
# loads a .ps1 without a BOM in the system codepage (cp936 here), so literal Chinese bytes in a
# string would be decoded wrong and would corrupt the shortcut name.
#
# The launcher is idempotent: a running startrack64 emulator is reused, the game is brought to
# the foreground, and no PC server is started. Re-running this script just rewrites the same .lnk.

[CmdletBinding()]
param(
    # Repo root override; by default it is derived from this script's own location (scripts\..).
    [string]$RepoRoot,
    # Desktop override, for testing the generator without touching the real Desktop.
    [string]$Desktop
)

$ErrorActionPreference = 'Stop'

if (-not $RepoRoot) { $RepoRoot = Split-Path -Parent $PSScriptRoot }
if (-not $Desktop) {
    $Desktop = [Environment]::GetFolderPath('Desktop')
}

function Get-Cp {
    param([int[]]$CodePoints)
    -join ($CodePoints | ForEach-Object { [char]$_ })
}

# 单机版 = U+5355 U+673A U+7248
$label = 'StarTrack ' + (Get-Cp @(0x5355, 0x673A, 0x7248))
$desc = Get-Cp @(0x4E00, 0x952E, 0x542F, 0x52A8, 0x0020, 0x0041, 0x006E, 0x0064, 0x0072, 0x006F, 0x0069, 0x0064, 0x0020, 0x6A21, 0x62DF, 0x5668, 0x0020, 0x0073, 0x0074, 0x0061, 0x0072, 0x0074, 0x0072, 0x0061, 0x0063, 0x006B, 0x0036, 0x0034, 0xFF0C, 0x5E76, 0x6253, 0x5F00, 0x300A, 0x82F1, 0x96C4, 0x4F20, 0x8BF4, 0xFF1A, 0x661F, 0x4E4B, 0x8F68, 0x8FF9, 0x0020, 0x79BB, 0x7EBF, 0x7248, 0x300B, 0x5355, 0x673A, 0x7248, 0xFF08, 0x0063, 0x006F, 0x006D, 0x002E, 0x0062, 0x0069, 0x006C, 0x0069, 0x0062, 0x0069, 0x006C, 0x0069, 0x002E, 0x0078, 0x007A, 0x0067, 0x006A, 0x002E, 0x006F, 0x0066, 0x0066, 0x006C, 0x0069, 0x006E, 0x0065, 0xFF09, 0xFF1B, 0x65E0, 0x9700, 0x0020, 0x0050, 0x0043, 0x0020, 0x670D, 0x52A1, 0x7AEF, 0xFF0C, 0x0041, 0x0050, 0x004B, 0x0020, 0x81EA, 0x5E26, 0x672C, 0x5730, 0x670D, 0x52A1, 0x3002)

$bat = Join-Path $RepoRoot 'scripts\launch_offline.bat'
if (-not (Test-Path -LiteralPath $bat)) {
    throw "Launcher not found: $bat"
}

$shell = New-Object -ComObject WScript.Shell
$lnkPath = Join-Path $Desktop ($label + '.lnk')
$lnk = $shell.CreateShortcut($lnkPath)
$lnk.TargetPath = $bat
$lnk.WorkingDirectory = $RepoRoot
$lnk.Description = $desc
# 1 = normal window, so startup progress and any error stay readable.
$lnk.WindowStyle = 1
$lnk.Save()

[pscustomobject]@{
    Shortcut = $lnkPath
    Target   = $bat
    Exists   = (Test-Path -LiteralPath $lnkPath)
} | Format-List
