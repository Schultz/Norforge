# Whether a package holds only what it may: no ROM nor anything made from one, no saves, profiles or movies, nothing that names this
# computer's user or folders. Lists what is wrong. For tools/package.ps1; also alone:
#   pwsh tools/package-check.ps1 <file.zip> [-Private texts that no file may have]
param([Parameter(Mandatory)][string]$Zip, [string[]]$Private = @())
$ErrorActionPreference = 'Stop'
$latin = [Text.Encoding]::Latin1
# What is not one of these is refused, known or not: .sfc, .smc, .srm, .sav, .dat, .lsmv...
$kinds = '.dll', '.exe', '.json', '.txt', '.png', '.ttf', '.ico', '.xml'
$json = '\.(deps|runtimeconfig)\.json$'
$players = '(^|/)(saves|Profiles|ModSettings|Achievements|deleted|webview|\.update)/|(^|/)(rom|played)\.txt$|_assets|cover\.png$'
$needed = 'Norforge.exe', 'rcheevos.dll', 'files.txt', 'README.txt', 'LICENSE.txt', 'THIRD-PARTY-NOTICES.txt', 'Licenses/NET.txt',
    'Launcher/NorforgeLauncher.exe', 'Launcher/rcheevos.dll', 'Mods/DynamicLights/DynamicLights.dll', 'Mods/ButtonPrompts/ButtonPrompts.dll'
$Private += "Users\$([Environment]::UserName)\", "Users/$([Environment]::UserName)/"

$wrong = [Collections.Generic.List[string]]::new()
$all = [IO.Compression.ZipFile]::OpenRead((Resolve-Path $Zip).Path)
try {
    $names = $all.Entries.FullName
    foreach ($name in $needed) { if ("Norforge/$name" -cnotin $names) { $wrong.Add("$name is missing") } }
    foreach ($entry in $all.Entries) {
        $name = $entry.FullName
        if ($name -notmatch '^Norforge/' -or $name -match '(^|/)\.\.(/|$)|\\|:') { $wrong.Add("$name`: not in the Norforge folder"); continue }
        $kind = [IO.Path]::GetExtension($name).ToLowerInvariant()
        if ($kind -notin $kinds) { $wrong.Add("$name`: a kind of file that Norforge does not have") }
        if ($kind -eq '.json' -and $name -notmatch $json) { $wrong.Add("$name`: a player's settings?") }
        if ($name -match $players) { $wrong.Add("$name`: a player's file, or made from the ROM") }

        $data = [IO.MemoryStream]::new()
        $from = $entry.Open()
        $from.CopyTo($data)
        $from.Dispose()
        $text = $latin.GetString($data.ToArray())
        # A ROM's title at its place, with or without a copier's 512 bytes
        foreach ($at in 0x7FC0, 0x81C0) { if ($text.Length -gt $at + 13 -and $text.Substring($at, 13) -eq 'Super Metroid') { $wrong.Add("$name`: a ROM") } }
        if ($text.StartsWith("PK`u{3}`u{4}")) { $wrong.Add("$name`: an archive, as the game's data is") }
        # In .NET's libraries a text has a zero after each letter
        $plain = $text.Replace("`0", '')
        foreach ($word in $Private) {
            if ($text.Contains($word, 'OrdinalIgnoreCase') -or $plain.Contains($word, 'OrdinalIgnoreCase')) { $wrong.Add("$name`: names a folder of this computer") ; break }
        }
    }
}
finally { $all.Dispose() }
if ($wrong.Count) {
    Write-Host "$Zip is refused:"
    $wrong | ForEach-Object { Write-Host "  $_" }
    exit 1
}
Write-Host "$($names.Count) files, nothing that must not be there"
