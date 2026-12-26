# Builds native/out/smref.dll: the untouched sm C code (external/sm), without its SDL window, for Norforge to run and
# compare against. Fetches the sm source at a fixed commit the first time. Needs Visual Studio's C++ tools.
$ErrorActionPreference = 'Stop'
$commit = '578f90b3cc49557bb70060ad033bb90b8cf8ac50'
$here = $PSScriptRoot
$sm = Join-Path $here '..\external\sm'
$out = Join-Path $here 'out'

if (-not (Test-Path (Join-Path $sm 'src\sm_rtl.c'))) {
    git clone https://github.com/snesrev/sm.git $sm
    if ($LASTEXITCODE) { throw 'Could not fetch sm' }
    git -C $sm checkout -q $commit
    if ($LASTEXITCODE) { throw "Could not check out sm $commit" }
}
$sm = (Resolve-Path $sm).Path
New-Item -ItemType Directory -Force $out | Out-Null

$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { throw 'Visual Studio C++ x64 tools not found' }

# main.c, config.c, opengl.c and glsl_shader.c are the SDL program: smref_api.c takes their place.
$skip = 'main.c', 'config.c', 'opengl.c', 'glsl_shader.c'
$sources = @(Get-ChildItem "$sm\src\*.c" | Where-Object Name -NotIn ($skip + 'sm_rtl.c' + 'spc_player.c')) +
           @(Get-ChildItem "$sm\src\snes\*.c" | Where-Object Name -NE 'ppu.c')

$flags = '/nologo /O2 /Zi /MD /MP /W0 /D_CRT_SECURE_NO_WARNINGS /DNDEBUG /DSYSTEM_VOLUME_MIXER_AVAILABLE=0'
$include = "/I`"$sm`" /I`"$sm\src`" /FI`"$here\quiet.h`""
# ppu.c keeps its code but gives up four names: smref_api.c has functions of those names that record the call, then
# make it. That is how the PPU's traffic is recorded with no change to sm.
$rename = '/Dppu_write=ppu_write_org /Dppu_read=ppu_read_org /Dppu_runLine=ppu_runLine_org /Dppu_handleVblank=ppu_handleVblank_org'
# The same for the sound's traffic and the save file, in sm_rtl.c.
$renameRtl = '/DRtlApuWrite=RtlApuWrite_org /DRtlApuUpload=RtlApuUpload_org /DRtlWriteSram=RtlWriteSram_org'
# One fault of sm's, put right in a copy: a song may ask for an echo filter past the four of sm's table. The sound chip has
# them in its memory, with more behind.
$player = [IO.File]::ReadAllText("$sm\src\spc_player.c")
$wrong = 'const int8_t *ep = kEchoFirParameters + '
if (!$player.Contains($wrong)) { throw 'spc_player.c is not the one known' }
[IO.File]::WriteAllText("$out\spc_player_fixed.c", $player.Replace($wrong, 'const int8_t *ep = (int8_t *)p->ram + 0x1E32 + '))
$rsp = Join-Path $out 'sources.rsp'
$sources | ForEach-Object { "`"$($_.FullName)`"" } | Set-Content $rsp

$bat = Join-Path $out 'build.bat'
@"
@echo off
call "$vs\VC\Auxiliary\Build\vcvars64.bat" >nul || exit /b 1
cd /d "$out"
cl $flags $include $rename /c "$sm\src\snes\ppu.c" /Foppu_org.obj || exit /b 1
cl $flags $include $renameRtl /c "$sm\src\sm_rtl.c" /Fosm_rtl_org.obj || exit /b 1
cl $flags $include /LD /Fe"smref.dll" "$here\smref_api.c" "$here\smref_watch.c" "$here\smref_functions.c" ppu_org.obj sm_rtl_org.obj spc_player_fixed.c @sources.rsp /link /DEBUG /INCREMENTAL:NO || exit /b 1
"@ | Set-Content $bat
cmd /c $bat
if ($LASTEXITCODE) { throw 'The C build failed' }
Write-Host "Built $out\smref.dll"
