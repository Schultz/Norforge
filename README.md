# Norforge

Super Metroid on the PC from your own ROM, on its way to being a C# engine open to mods, in the way of
[Triforge](https://github.com/Lejiww/Triforge). Fan-made, no link with Nintendo; nothing of the game is in this repository.

## Where it is

| Part | State |
|---|---|
| Game's frame, startup, title, save and options menus, intro | C#, written by hand |
| Rest of the game: Ceres, Zebes, Samus, enemies, bosses, ending | C#, translated from [sm](https://github.com/snesrev/sm)'s C code by `tools/Translate`, under sm's names. To be made more readable part by part |
| Console: memory, registers, DMA | C#, written by hand (`SnesConsole`); the same as the C's |
| Picture (PPU) | C#, the same as the C's pixel by pixel |
| Sound | C#: the player and the chip translated from sm's C, the queue by hand; the same as the C's sample by sample |
| Window, buttons | C#, MonoGame |
| Game's data | Made once from your ROM, which is not needed after; mods can replace any of it |
| Mods | C#: an API with events, Samus, rooms, enemies and lights ([how](docs/MODDING.md)) |
| Achievements | 69 of its own in each profile, no account needed; mods can add theirs; F6: the list, in the game. RetroAchievements' too for who has an account there (casual mode), off once a mod or a patch changes the game |
| Launcher | Profiles, mods, options, keys and controller, achievements, backups of the saves; with the mouse, the keyboard or a controller |
| Fans' patches | Several in each profile, in an order, each on or off (.ips, .ups, .bps, or in a .zip): rooms, looks, music, texts, numbers. Of what hacks change in the ROM's program, what many of them share |
| Dynamic lights with shadows | The mod `mods/DynamicLights`; F2: on or off |
| Your controller's buttons on the screen, Xbox or PlayStation | The mod `mods/ButtonPrompts`; F3: the other kind |
| Widescreen | The room goes on beside the game's own 256 columns, up to 21:9; F4: on or off |
| HD | Four times as many pixels, with smooth edges; the turning pictures (title, Ceres) drawn in that size; F5: on or off |

What comes next: [TODO.md](TODO.md).

## Build and play

Needs the .NET 10 SDK or later. The first line is for RetroAchievements, and needs Visual Studio's C++ tools: without it all the rest works.

    pwsh native/rcheevos.ps1
    dotnet build src/Norforge -c Release
    dotnet build mods/DynamicLights -c Release
    dotnet build mods/ButtonPrompts -c Release
    dotnet build src/Norforge.Launcher -c Release
    src/Norforge/bin/Release/net10.0/Launcher/NorforgeLauncher.exe

The launcher asks for the ROM, then plays. Its first profile, "My game", begins with a copy of the saves made before there were
profiles. The game also starts alone, with its own saves: `src/Norforge/bin/Release/net10.0/Norforge.exe "path/to/Super Metroid.smc"`.

The ROM is Super Metroid (Japan, USA), SHA-1 `da957f0d63d14cb441d215462904c4fa8519c613`; it can also be dropped on either window.
It is needed the first time only: Norforge makes `supermetroid_assets.dat` from it, in under a second, and then starts from that
file. A later version that needs other data makes it again by itself if the ROM is still where it was, or else asks for it.

The data and the saves are in `%LOCALAPPDATA%\Norforge` (`--data folder`: elsewhere); a profile's saves and options in its `Profiles`
folder, the mods you add in `Mods`, and what you delete in `Launcher\deleted`; the RetroAchievements account (never the password) is in `Achievements`. The data is Nintendo's, for you alone: do not
share the file. `Norforge --export folder` writes it as pictures, WAV and JSON.

**Patches.** On the launcher's Mods page (or dropped on its window), a fan's patch goes on your own copy of the game, for one profile: the patches
and the data made with them are in the profile's `Patch` folder. With several, each is on or off, and they go on in their order: where two change the
same, the later one is played, and the launcher says where. Norforge plays what they change in the data: rooms, pictures, colors, music, texts, enemies' and
Samus's numbers. The program is Norforge's own, so new code of a hack does nothing here, but for what many hacks share: some 320 numbers in the
program (times, speeds, damage), and small changes such as fast doors, no Ceres, a shinespark that costs no energy, or a map that is saved whole
(`Game/SharedCode.cs`). The launcher says how many rooms need more, and some large hacks cannot be finished. A patch must be made for the ROM
above, or for a game with the patches before it, and make one of 4 MB at most. RetroAchievements is off with one.

| Keys, unless changed in the launcher | |
|---|---|
| Arrows, Z, X, A, S | D-pad, B, A, Y, X |
| C, V | L, R |
| Enter, right Shift | Start, Select |
| Tab (held) | Fast forward |
| F2 | Dynamic lights on or off |
| F3 | Xbox or PlayStation buttons |
| F4 | Widescreen on or off |
| F5 | HD on or off |
| F6 | The list of achievements; the game waits |
| F8 | A report of a problem, to a file |
| F11 | Full screen: a window over the whole screen, so that an HDR screen stays as bright |
| F12 | A screenshot, to a file |

In the launcher's options, **Picture quality** sets HD and the lights at once: Fast (neither), Balanced (the lights), Beautiful (both). On the computer it
was made on, a frame of a wide 1080p picture took about 2.5, 3.5 and 8.4 ms, of the 16.7 there are.

A controller works too. `--no-mods` starts the game without mods, `--size 1920x1080` in a window of that size.

In widescreen nothing is shown past the ends of a room, nor of a part of it that the game keeps hidden: it is black there, as beside
rooms of one screen, the menus and the title. Enemies move and shots go on as far as is seen; `"wideGame": false` in `settings.json`, beside the
saves, keeps that to the console's screen. With widescreen or HD on, sprites no longer blink when there are many. With both off (F4,
F5) and `--no-mods`, the game and its picture are the console's.

At the ship, the save is in the file as soon as the player said yes: the original writes it only when "Save completed." closes, some six seconds later.

## Reports and screenshots

F8 writes a report in the profile's `Reports` folder: a .zip with the picture, the buttons of every frame since the game started, the save it began with,
the mods, their log, and what computer it is. A game that stops on an error writes one too, without the picture. Nothing is sent, and there is nothing of the ROM, of an account,
nor the name of the player's folder in it. Then

    Norforge --run <report.zip> --shot picture.png --size 1280x720

plays it again to the same moment, and says if it ended the same (a mod that changes the game must be there too). A long game takes minutes: about a thousand frames a second.
Screenshots (F12) are in `Screenshots`, without the black beside the picture.

## A package for players

    pwsh tools/package.ps1

makes `package/Norforge-<version>-win-x64.zip` and its `SHA256SUMS.txt`: the game, the launcher, the mods and .NET itself, so that
nothing has to be installed. It needs `native/out/rcheevos.dll` (above), and fails if anything made from the ROM, a player's file or a
folder of this computer's user is in the .zip (`tools/package-check.ps1`). It sends nothing anywhere.

`Release.props` has the version, for the game and the launcher, and `UpdateAddress`, where the launcher looks for a newer one: a folder on
the web with these two files. It is the last release on GitHub; where it is empty, the launcher asks the network nothing. The launcher looks
when it starts and says if there is a newer version; when the player chooses to, it downloads it, checks its SHA-256, starts it once to see that it
runs, and changes the program's files one for the other. If any of it fails, the version before stays as it was. Only what `files.txt` names is replaced:
profiles, saves, the game's data and added mods are not touched. A copy built from the source never looks.
To try it: `NorforgeLauncher --updates http://127.0.0.1:<port>/`, from an unpacked package.

## How it works

    src/Norforge             the window: pace, buttons, sound
    src/Norforge.Launcher    the launcher: ui/ is its page, Shell/Bridge.cs answers it, Model/ does the work; it starts the game with
                             --data and --profile, and asks it for the mods with --list-mods
    src/Norforge.Game        the game in C#: Snes/ has the picture chip and the DMA, Game/ the game's code and SnesConsole,
                             Assets/ makes the game's data from the ROM and reads it
    src/Norforge.Api         what mods are written against: events, objects, lights; and the loader
    mods/                    the mods, each built into the game's Mods folder
    src/Norforge.Achievements  Norforge's achievements (Own/), and RetroAchievements' library (rcheevos) called from C# with the account there (Retro/); for the game and the launcher
    src/Norforge.Reference   for the checks only: calls sm's C, and plays what it did to the picture chip on the C# one
    native/                  smref_api.c takes the place of sm's main.c; build.ps1 makes the DLL
    tools/SmDiff             the checks
    tools/TasCheck           plays a recorded run of the whole game in Norforge, and compares it with what an emulator had
    tools/PlayMcp            an MCP server: an AI plays the game and sees it (below)
    tools/SmTrace            lists the C functions that a part of the game really runs
    tools/Translate          makes Game/Banks/, Structs.cs and Constants.cs from sm's C; needs Python with pycparser
    tools/Names              makes Game/Names.cs (variables, registers, addresses) from sm's headers

`SnesConsole.RunFrame` is a frame: the game's (`GameLoop.RunOneFrame`), then the picture line by line on `Ppu`. The game's code
works on the console's memory (`Ram`) and registers (`IMachine`), as the original did. `GameCode`,
in `Game/Banks/`, is made by `tools/Translate/translate.py` from sm's source: do not edit these files, but the tool's
`config.json` (patches, and functions written by hand instead), or replace a function by one of your own.

## An AI that plays: the MCP server

`tools/PlayMcp` lets a program that speaks [MCP](https://modelcontextprotocol.io), such as Claude Code, play Norforge: it holds buttons for so many
frames, and gets the picture and what is known of Samus, the room and its enemies. The game waits between two calls. It can keep a moment and
go back to it, start at any save station, give items, read the memory, listen to how loud it is, and write a run (`save_run`) that does the same each
time: good to show a fault. It plays the players' reports too (`play_run`). It has no window, and only reads the game's data that the launcher made: the player's saves are not touched, and nothing is sent anywhere,
but the program that plays gets the pictures.

    dotnet build tools/PlayMcp -c Release
    claude mcp add norforge -- "<this folder>/tools/PlayMcp/bin/Release/net10.0/PlayMcp.exe"

The files it writes go to `norforge-play` in the system's temporary folder (`--write folder`: elsewhere). The game itself draws the end of a run as players see it, with
the mods' lights and HD; it earns no achievements:

    Norforge --run <file.run> --shot picture.png --size 1280x720

## Checks

    LauncherCheck <Norforge.exe> <rom>      all that the launcher's page can ask, and its updates from a server of its own, in a folder of its own, without a window
    PlayMcp [supermetroid_assets.dat] --check   the MCP server's tools; that going back and playing a run again lead to the same
    PatchCheck <supermetroid_assets.dat>    patches of each kind, made there, and what is told of them; `look <patch>...`: what one changes;
                                            `programs`: the small programs that hacks share, each played; `stack <patch>...`: several together;
                                            `begins <patch>`: a new game; `rooms [patch]`: the title, the demos, and each room entered and walked in
    AchievementsCheck                       Norforge's achievements, and RetroAchievements against a server of its own: they are asked nothing
    AchievementsCheck serve <port>          that server alone, for the game or the launcher with --achievements-host http://127.0.0.1:<port>

`TasCheck` compares it with the original itself, over a whole game: [Sniq's 100 % run](https://tasvideos.org/6381S), 222788 frames
to the ship and then the credits, is the same in Norforge after each of its 159644 turns of the game's loop (position, speed, pose, energy, ammunition, items,
chance, camera and more). So is [Sniq's any % run](https://tasvideos.org/3653M), by another route: 129712 frames, 115927 turns.
The movie is played once in the emulator [lsnes](https://tasvideos.org/Lsnes) (rr2, bsnes core; about ten minutes,
without sound), with a script that notes what the game has read and has in memory; then Norforge gets the same buttons, in two and a half minutes:

    TasCheck record <folder> <movie.lsmv>                 makes the script, and says how to start lsnes with it
    TasCheck <folder> <supermetroid_assets.dat> [from] [to] [memory]   from one room to another: several can run at once

Where the console was late (loading, doors, messages) Norforge is not: there the two are put in step again, and after a door what
chance did in the meantime (the enemies, the random number) is taken from the console. What is not compared: picture and sound. (The pictures were once, every 120th turn of both runs, 2298 of them: 1456 the same, and in those looked at of the others
only waves, fog and fades at another moment.)

The others compare the game with the C:

They need Visual Studio's C++ tools: they compare with sm's C, of which `native/build.ps1` makes a DLL. sm's source is as it is,
but for five faults that `native/build.ps1` puts right in copies.

    pwsh native/build.ps1
    dotnet build Norforge.slnx -c Release

    SmDiff ppu [seed] [frames]                            random pictures, no ROM needed
    SmDiff rom <file> [frames] [mode] [idle|seed] [first frame with buttons] [save] [menus|intro|play|bosses] [calls|alone [mods] [wide|widegame]]

`save` starts with made-up saves; `menus` stays in the title and the menus, one button at a time, and lists the steps it went
through; `intro` plays the intro to its end again and again, in both languages; `play` goes through
any of the game's rooms with random equipment and buttons, `bosses` through those of the bosses. `SMDIFF_SECONDS` ends a run by the clock. With `calls` after one of
these two, each function is also called alone, in the C and in C#, from random states (`SMDIFF_ONLY`: just one); a few
differences and crashes of the C come from values that the game never has. Modes: `csharpandc` plays each frame in the C, then again from the same state in C#, and
stops at the first difference; `c` with `alone` plays the C# console beside the C, each its own game with the same buttons, and
compares memory, saves, picture and sound (`mods`: with the mods running in it; `wide`: in widescreen, whose middle must be the C's picture; `widegame`: with enemies and shots going on as far as is seen, where
nothing is compared; `SMDIFF_WIDTH` is the width, `SMDIFF_PICTURES=folder,n` keeps every nth picture); `csharp` and `c` play one alone, and their digests must be the same; `both` compares the C
with the ROM's own code; `rom` plays that alone.
