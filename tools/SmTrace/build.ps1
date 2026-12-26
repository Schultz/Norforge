# Builds tools/SmTrace/out/smtrace.exe. Run native/build.ps1 once before: it fetches sm.
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$sm = (Resolve-Path "$here\..\..\external\sm").Path
$out = Join-Path $here 'out'
New-Item -ItemType Directory -Force $out | Out-Null
$vs = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
$skip = 'sm_rtl.c', 'main.c', 'config.c', 'opengl.c', 'glsl_shader.c'
$flags = "/nologo /Od /Ob0 /Zi /MD /MP /W0 /D_CRT_SECURE_NO_WARNINGS /DNDEBUG /DSYSTEM_VOLUME_MIXER_AVAILABLE=0 /I`"$sm`" /I`"$sm\src`""
Get-ChildItem "$sm\src\*.c" | Where-Object Name -NotIn $skip | ForEach-Object { "`"$($_.FullName)`"" } | Set-Content "$out\game.rsp"
Get-ChildItem "$sm\src\snes\*.c" | Where-Object Name -NE 'ppu.c' | ForEach-Object { "`"$($_.FullName)`"" } | Set-Content "$out\snes.rsp"
@"
@echo off
call "$vs\VC\Auxiliary\Build\vcvars64.bat" >nul 2>nul || exit /b 1
cd /d "$out"
ml64 /nologo /c "$here\penter.asm" || exit /b 1
cl $flags /Dppu_write=ppu_write_org /Dppu_read=ppu_read_org /Dppu_runLine=ppu_runLine_org /Dppu_handleVblank=ppu_handleVblank_org /c "$sm\src\snes\ppu.c" /Foppu_org.obj || exit /b 1
cl $flags /Gh /DRtlApuWrite=RtlApuWrite_org /DRtlApuUpload=RtlApuUpload_org /DRtlWriteSram=RtlWriteSram_org /c "$sm\src\sm_rtl.c" /Fosm_rtl_org.obj || exit /b 1
cl $flags /Gh /c @game.rsp || exit /b 1
cl $flags /c @snes.rsp || exit /b 1
cl $flags "$here\smtrace.c" "$here\symbols.c" /Fe"smtrace.exe" /link /DEBUG *.obj dbghelp.lib || exit /b 1
"@ | Set-Content "$out\build.bat"
Remove-Item "$out\*.obj" -ErrorAction Ignore
cmd /c "$out\build.bat"
if ($LASTEXITCODE) { throw 'The build failed' }
