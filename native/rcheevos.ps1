# Builds native/out/rcheevos.dll: RetroAchievements' own library, untouched, that Norforge calls for the achievements. Fetches its
# source at a fixed commit the first time. Needs Visual Studio's C++ tools. Without the DLL the game plays, with no achievements.
$ErrorActionPreference = 'Stop'
$commit = '1433173220a7eaede6a9ed7a18e94117be1821e0'   # v12.5.0
$source = Join-Path $PSScriptRoot '..\external\rcheevos'
$out = Join-Path $PSScriptRoot 'out'

if (-not (Test-Path (Join-Path $source 'src\rc_client.c'))) {
    git clone https://github.com/RetroAchievements/rcheevos.git $source
    if ($LASTEXITCODE) { throw 'Could not fetch rcheevos' }
}
if ((git -C $source rev-parse HEAD) -ne $commit) {
    git -C $source checkout -q $commit
    if ($LASTEXITCODE) { throw "Could not check out rcheevos $commit" }
}
$source = (Resolve-Path $source).Path
New-Item -ItemType Directory -Force "$out\rcheevos" | Out-Null

$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { throw 'Visual Studio C++ x64 tools not found' }

# Not the parts for other programs (libretro, RAIntegration), nor those that read discs: only the ROM's MD5 is asked for
$sources = @('rc_client.c', 'rc_compat.c', 'rc_util.c', 'rc_version.c', 'rhash\md5.c' | ForEach-Object { "$source\src\$_" }) +
           @(Get-ChildItem "$source\src\rapi\*.c", "$source\src\rcheevos\*.c" | ForEach-Object FullName)
$sources | ForEach-Object { "`"$_`"" } | Set-Content "$out\rcheevos\sources.rsp"
@"
@echo off
call "$vs\VC\Auxiliary\Build\vcvars64.bat" >nul || exit /b 1
cd /d "$out\rcheevos"
cl /nologo /O2 /MT /MP /W2 /DNDEBUG /DRC_SHARED /D_CRT_SECURE_NO_WARNINGS /I"$source\include" /LD /Fe"..\rcheevos.dll" @sources.rsp /link /INCREMENTAL:NO || exit /b 1
"@ | Set-Content "$out\rcheevos\build.bat"
cmd /c "$out\rcheevos\build.bat"
if ($LASTEXITCODE) { throw 'The C build failed' }
Write-Host "Built $out\rcheevos.dll"
