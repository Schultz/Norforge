# Norforge

Super Metroid on the PC from your own ROM, on its way to being a C# engine open to mods, in the way of
[Triforge](https://github.com/Lejiww/Triforge). Fan-made, no link with Nintendo; nothing of the game is in this repository.

## Where it is

| Part | State |
|---|---|
| Game's frame, startup, title, save and options menus, intro | C#, the same as the C's: memory, saves, and all that goes to the picture and sound chips. Samus in the intro's scenes is still the C's |
| Rest of the game | [sm](https://github.com/snesrev/sm)'s C code, unmodified, as a DLL. **Being ported to C#.** |
| Picture (PPU) | C#, the same as the C's pixel by pixel |
| Sound | sm's C |
| Window, buttons | C#, MonoGame |
| Mods, widescreen, HD | Not started |

## Build and play

Needs the .NET 10 SDK or later, and Visual Studio's C++ tools.

    pwsh native/build.ps1
    dotnet build Norforge.slnx -c Release
    src/Norforge/bin/Release/net10.0/Norforge.exe "path/to/Super Metroid.smc"

The ROM is Super Metroid (Japan, USA), SHA-1 `da957f0d63d14cb441d215462904c4fa8519c613`. Its place is remembered, or drop
it on the window. Saves are in `%LOCALAPPDATA%\Norforge\saves`.

| Keys | |
|---|---|
| Arrows, Z, X, A, S | D-pad, B, A, Y, X |
| C, V | L, R |
| Enter, right Shift | Start, Select |
| Tab (held) | Fast forward |
| F1 | sm's own picture, to compare |
| F11 | Full screen |

A controller works too. `--mode c` plays sm's C alone, `--mode both` the ROM's own code beside it.

## How it works

    src/Norforge             the window: pace, buttons, sound
    src/Norforge.Reference   calls sm's C; plays what it did to the picture chip on the C# one
    src/Norforge.Game        the game in C#: Snes/Ppu.cs, and in Game/ its code as it is ported
    native/                  smref_api.c takes the place of sm's main.c; build.ps1 makes the DLL
    tools/SmDiff             the checks
    tools/SmTrace            lists the C functions that a part of the game really runs: what to port next
    tools/Names              makes Game/Names.cs (variables, registers, addresses) from sm's headers

Each frame, the DLL records every register write and line of the C's PPU. `ReferenceEngine.Replay` plays that list on
`Ppu`, which draws the picture. When all of the game's code is in C#, it will write to `Ppu` itself.

The C# game code works on the C's memory (`Ram`), so the two can take turns within a frame. `GameLoop.RunOneFrame` is the
frame; what is not ported is called in the C through `IUnported`, which shrinks as the port goes on. To port a part:
list its functions with SmTrace, write them, take their calls out of `IUnported`, and run `SmDiff ... csharpandc`.

## Checks

    SmDiff ppu [seed] [frames]                            random pictures, no ROM needed
    SmDiff rom <file> [frames] [mode] [idle|seed] [first frame with buttons] [save] [menus|intro]

`save` starts with made-up saves; `menus` stays in the title and the menus, one button at a time, and lists the steps it went
through; `intro` plays the intro to its end again and again, in both languages. Modes: `csharpandc` plays each frame in the C, then again from the same state in C#, and
stops at the first difference; `csharp` and `c` play one alone, and their digests must be the same; `both` compares the C
with the ROM's own code; `rom` plays that alone.
