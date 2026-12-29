# Makes what a player downloads: package/Norforge-<version>-win-x64.zip, its SHA256SUMS.txt, and the same unpacked in package/Norforge.
# .NET is in it: nothing to install. The version is in Release.props. Nothing is sent anywhere.
# It fails if anything of the game's, of a player's or of this computer's is in the .zip.
#   pwsh tools/package.ps1 [-Out folder]
param([string]$Out)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$Out = if ($Out) { [IO.Path]::GetFullPath($Out, $PWD.Path) } else { Join-Path $root 'package' }
$app = Join-Path $Out 'Norforge'
$build = Join-Path $Out 'build'

$release = ([xml](Get-Content -Raw (Join-Path $root 'Release.props'))).Project.PropertyGroup
$version = "$($release.Version)"
$address = "$($release.UpdateAddress)".Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "The version in Release.props has to be three numbers: '$version'" }
if ($address -and $address -notmatch '^https://.+/$') { throw "UpdateAddress in Release.props has to be an https address with a / at its end: '$address'" }
if (-not (Test-Path (Join-Path $root 'native/out/rcheevos.dll'))) { throw 'native/out/rcheevos.dll is not there: run native/rcheevos.ps1 first' }

# Only what an earlier one made
foreach ($old in $app, $build) { if (Test-Path $old) { Remove-Item -Recurse -Force $old } }
New-Item -ItemType Directory -Force $app | Out-Null

# ---- The programs. Built apart (--artifacts-path): a copy that is played meanwhile is left alone
function Publish-Part([string]$project, [string]$to, [string[]]$more) {
    dotnet publish (Join-Path $root $project) -c Release -o (Join-Path $app $to) --artifacts-path $build -v q -nologo -p:DebugType=none @more
    if ($LASTEXITCODE) { throw "$project could not be built" }
}
$whole = '-r', 'win-x64', '--self-contained', 'true'
Publish-Part 'src/Norforge' '.' $whole
Publish-Part 'src/Norforge.Launcher' 'Launcher' $whole
foreach ($mod in Get-ChildItem (Join-Path $root 'mods') -Directory) { Publish-Part "mods/$($mod.Name)" "Mods/$($mod.Name)" @() }

# ---- What there is to read
Copy-Item (Join-Path $root 'docs/release/README.txt') $app
Copy-Item (Join-Path $root 'LICENSE') (Join-Path $app 'LICENSE.txt')
Copy-Item (Join-Path $root 'THIRD-PARTY-NOTICES.txt') $app
$licenses = Join-Path $app 'Licenses'
Copy-Item -Recurse (Join-Path $root 'docs/licenses') $licenses
# Those that the packages have themselves, of the versions that are used
$assets = Get-Content -Raw (Join-Path $build 'obj/Norforge/project.assets.json') | ConvertFrom-Json -AsHashtable
$dotnet = (Get-Content -Raw (Join-Path $app 'Norforge.runtimeconfig.json') | ConvertFrom-Json).runtimeOptions.includedFrameworks[0].version
function Copy-License([string]$package, [string]$file, [string]$to) {
    $found = $assets.packageFolders.Keys | ForEach-Object { Join-Path $_ $package.ToLowerInvariant() $file } | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $found) { throw "The license of $package was not found" }
    Copy-Item $found (Join-Path $licenses $to)
}
function Get-Used([string]$name) { $assets.libraries.Keys | Where-Object { $_ -like "$name/*" } | Select-Object -First 1 }
Copy-License "Microsoft.NETCore.App.Runtime.win-x64/$dotnet" 'LICENSE.TXT' 'NET.txt'
Copy-License "Microsoft.NETCore.App.Runtime.win-x64/$dotnet" 'THIRD-PARTY-NOTICES.TXT' 'NET-third-party.txt'
Copy-License (Get-Used 'MonoGame.Library.SDL') 'LICENSE.txt' 'SDL.txt'
Copy-License (Get-Used 'MonoGame.Library.OpenAL') 'LICENSE' 'OpenAL-Soft-parts.txt'
Copy-License (Get-Used 'NVorbis') 'LICENSE' 'NVorbis.txt'

# ---- Every file that comes with this version, for the launcher's updates (src/Norforge.Launcher/Model/Updates.cs)
$names = @(Get-ChildItem $app -Recurse -File | ForEach-Object { [IO.Path]::GetRelativePath($app, $_.FullName).Replace('\', '/') }) + 'files.txt' | Sort-Object
[IO.File]::WriteAllText((Join-Path $app 'files.txt'), ($names -join "`n") + "`n")

$name = "Norforge-$version-win-x64.zip"
$zip = Join-Path $Out $name
$sums = Join-Path $Out 'SHA256SUMS.txt'
foreach ($old in $zip, $sums) { if (Test-Path $old) { Remove-Item $old } }
[IO.Compression.ZipFile]::CreateFromDirectory($app, $zip, 'SmallestSize', $true)

# ---- The check, of the .zip itself: only kinds of files that Norforge has, and nothing in them that must not leave this computer
& (Join-Path $PSScriptRoot 'package-check.ps1') $zip -Private $root
if (-not $?) { Remove-Item $zip; throw 'The package is refused' }

[IO.File]::WriteAllText($sums, "$((Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant())  $name`n")
Remove-Item -Recurse -Force $build
$size = (Get-ChildItem $app -Recurse -File | Measure-Object Length -Sum).Sum
Write-Host ("{0}: {1:N1} MB, {2} files, {3:N1} MB unpacked. Updates: {4}" -f $zip, ((Get-Item $zip).Length / 1MB), $names.Count, ($size / 1MB), ($address ? "from $address" : 'no address, never looked for'))
