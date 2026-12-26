# Norforge

Super Metroid on the PC from your own ROM, on its way to being a C# engine open to mods, in the way of
[Triforge](https://github.com/Lejiww/Triforge). Fan-made, no link with Nintendo; nothing of the game is in this repository.

## Where it is

| Part | State |
|---|---|
| Game logic | [sm](https://github.com/snesrev/sm)'s C code, unmodified, as a DLL. **To be ported to C#.** |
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

A controller works too. `--mode both` runs the ROM's own code beside the C and reports any difference.

## How it works

    src/Norforge             the window: pace, buttons, sound
    src/Norforge.Reference   calls sm's C; plays what it did to the picture chip on the C# one
    src/Norforge.Game        the game in C#: today Snes/Ppu.cs, then its code as it is ported
    native/                  smref_api.c takes the place of sm's main.c; build.ps1 makes the DLL
    tools/SmDiff             the checks

Each frame, the DLL records every register write and line of the C's PPU. `ReferenceEngine.Replay` plays that list on
`Ppu`, which draws the picture. When the game's code is in C#, it will write to `Ppu` itself.

## Checks

    SmDiff ppu [seed] [frames]                            random pictures, no ROM needed
    SmDiff rom <file> [frames] [both|c|rom] [idle|seed]   the game itself
