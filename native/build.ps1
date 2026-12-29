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
$sources = @(Get-ChildItem "$sm\src\*.c" | Where-Object Name -NotIn ($skip + 'sm_rtl.c' + 'spc_player.c' + 'sm_93.c' + 'sm_a6.c' + 'sm_85.c' + 'sm_a9.c' + 'sm_a0.c')) +
           @(Get-ChildItem "$sm\src\snes\*.c" | Where-Object Name -NE 'ppu.c')

$flags = '/nologo /O2 /Zi /MD /MP /W0 /D_CRT_SECURE_NO_WARNINGS /DNDEBUG /DSYSTEM_VOLUME_MIXER_AVAILABLE=0'
$include = "/I`"$sm`" /I`"$sm\src`" /FI`"$here\quiet.h`""
# ppu.c keeps its code but gives up four names: smref_api.c has functions of those names that record the call, then
# make it. That is how the PPU's traffic is recorded with no change to sm.
$rename = '/Dppu_write=ppu_write_org /Dppu_read=ppu_read_org /Dppu_runLine=ppu_runLine_org /Dppu_handleVblank=ppu_handleVblank_org'
# The same for the sound's traffic and the save file, in sm_rtl.c.
$renameRtl = '/DRtlApuWrite=RtlApuWrite_org /DRtlApuUpload=RtlApuUpload_org /DRtlWriteSram=RtlWriteSram_org'
# Five faults of sm's, put right in copies, as in the C# (tools/Translate/config.json)
function Repair($name, $changes) {
    $text = [IO.File]::ReadAllText("$sm\src\$name.c").Replace("`r`n", "`n")
    foreach ($wrong in $changes.Keys) {
        if (!$text.Contains($wrong)) { throw "$name.c is not the one known" }
        $text = $text.Replace($wrong, $changes[$wrong])
    }
    [IO.File]::WriteAllText("$out\${name}_fixed.c", $text)
}
# A song may ask for an echo filter past the four of sm's table. The sound chip has them in its memory, with more behind.
Repair 'spc_player' @{ 'const int8_t *ep = kEchoFirParameters + ' = 'const int8_t *ep = (int8_t *)p->ram + 0x1E32 + ' }
# Shots and explosions on Ceres's turning screen: where they are was worked out, then not used.
Repair 'sm_93' @{
    "      v3 = pt.y;`n" = "      r18 = v3 = pt.y;`n"
    "    CalcExplosion_Mode7(v0);`n    v2 = r18;`n" = "    Point16U pt = CalcExplosion_Mode7(v0);`n    r20 = pt.x;`n    v2 = r18 = pt.y;`n"
}
# Above a room's top the game looks at block FFFF, past the end of its memory: zeros there and before it, as in SnesConsole.
Repair 'sm_rtl' @{
    "uint8 g_ram[0x20000];`n" = "#pragma bss_seg(`".ram`$a`")`nuint8 g_ram_before[0x20000];`n#pragma bss_seg(`".ram`$b`")`nuint8 g_ram[0x20000];`n#pragma bss_seg(`".ram`$c`")`nuint8 g_ram_after[0x20000];`n#pragma bss_seg()`n"
}
# Ridley's and the baby Metroid's speed: smref_speed.c has the original's, which adds the carry too.
Repair 'sm_a6' @{
    'void Ridley_Func_104(uint16 k, uint16 j, uint16 a, uint16 r18, uint16 r20) {' = 'void sm_Ridley_Func_104(uint16 k, uint16 j, uint16 a, uint16 r18, uint16 r20) {'
    'void Ridley_Func_105(uint16 k, uint16 r18, uint16 r24, uint16 r26) {' = 'void sm_Ridley_Func_105(uint16 k, uint16 r18, uint16 r24, uint16 r26) {'
    'void Ridley_Func_106(uint16 k, uint16 j, uint16 r18, uint16 r20) {' = 'void sm_Ridley_Func_106(uint16 k, uint16 j, uint16 r18, uint16 r20) {'
    'void Ridley_Func_107(uint16 k, uint16 r18, uint16 r24) {' = 'void sm_Ridley_Func_107(uint16 k, uint16 r18, uint16 r24) {'
}
Repair 'sm_a9' @{
    'void Shitroid_GraduallyAccelerateTowardsPt(uint16 k, uint16 j, uint16 r18, uint16 r20, uint16 r26) {' = 'void sm_Shitroid_GraduallyAccelerateTowardsPt(uint16 k, uint16 j, uint16 r18, uint16 r20, uint16 r26) {'
    'void Shitroid_GraduallyAccelerateHoriz(uint16 k, uint16 r18, uint16 r24, uint16 r26) {' = 'void sm_Shitroid_GraduallyAccelerateHoriz(uint16 k, uint16 r18, uint16 r24, uint16 r26) {'
}
# How high a power bomb reaches enemies: LSR, then ADC with the bit shifted out.
Repair 'sm_a0' @{ '  uint16 ry = (rx + (rx >> 1)) >> 1;' = '  uint16 ry = (rx + (rx >> 1) + (rx & 1)) >> 1;' }
# After a message the original runs the screen's effects once more: an exploding power bomb, lava.
Repair 'sm_85' @{
    "  WriteReg(CGDATA, HIBYTE(palette_buffer[26]));`n}" = "  WriteReg(CGDATA, HIBYTE(palette_buffer[26]));`n  HdmaObjectHandler();`n  HandleSoundEffects();`n}"
}
$rsp = Join-Path $out 'sources.rsp'
$sources | ForEach-Object { "`"$($_.FullName)`"" } | Set-Content $rsp

$bat = Join-Path $out 'build.bat'
@"
@echo off
call "$vs\VC\Auxiliary\Build\vcvars64.bat" >nul || exit /b 1
cd /d "$out"
cl $flags $include $rename /c "$sm\src\snes\ppu.c" /Foppu_org.obj || exit /b 1
cl $flags $include $renameRtl /c sm_rtl_fixed.c /Fosm_rtl_org.obj || exit /b 1
cl $flags $include /LD /Fe"smref.dll" "$here\smref_api.c" "$here\smref_watch.c" "$here\smref_functions.c" ppu_org.obj sm_rtl_org.obj spc_player_fixed.c sm_93_fixed.c sm_a0_fixed.c sm_a6_fixed.c sm_a9_fixed.c sm_85_fixed.c "$here\smref_speed.c" @sources.rsp /link /DEBUG /INCREMENTAL:NO || exit /b 1
"@ | Set-Content $bat
cmd /c $bat
if ($LASTEXITCODE) { throw 'The C build failed' }
Write-Host "Built $out\smref.dll"
