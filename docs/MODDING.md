# Mods

A mod is a C# class library written against `Norforge.Api`. `mods/DynamicLights` is one: the dark rooms and all their
lights are made with what is below, nothing more.

## A first mod

Make a folder `mods/Regeneration` with two files, and build it: it goes straight into the game's `Mods` folder.

`Regeneration.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <Import Project="..\Mod.props" />
</Project>
```

`RegenerationMod.cs`

```csharp
using Norforge.Api;

public sealed class RegenerationMod : Mod
{
    public override string Id => "Regeneration";
    public override string Name => "Regeneration";
    public override Version Version => new(1, 0, 0);
    public override string Author => "Me";
    public override string Description => "Samus heals slowly when nothing has hurt her for a while.";

    public override void Load(ModContext ctx)
    {
        int wait = ctx.Settings.Get("secondsBeforeHealing", 3) * 60;
        int quiet = 0;
        Game.Events.SamusHurt.Subscribe(e => { quiet = 0; ctx.Log($"Hurt: {e.Amount}"); });
        Game.Events.Frame.Subscribe(e =>
        {
            if (Game.Step == GameStep.Playing && ++quiet > wait && e.Number % 10 == 0)
                Game.Samus.Health++;
        });
        ctx.AddKey("F3", "full of missiles", () => Game.Samus.Missiles = Game.Samus.MaxMissiles);
    }
}
```

    dotnet build mods/Regeneration -c Release

## What there is

| | |
|---|---|
| `Game.Events` | `FrameStarting` (the buttons can be changed), `Frame`, `Lighting`, `StepChanged`, `RoomEntered`, `SamusHurt`, `SamusHealed`, `ItemCollected`, `BeamCollected`, `ShotFired`, `EnemyHurt`, `EnemyKilled` |
| `Game.Samus` | place, energy, ammunition, items, beams, charge, aim, grapple, power bomb |
| `Game.Room` | number, area, size, blocks, doors, lava, acid, water, rain, fog |
| `Game.Enemies`, `Game.Shots`, `Game.EnemyShots` | what is in the room; `Enemy.Kind.Name` is "Fireflea", "Metroid"... |
| `Game.Camera`, `Game.ScreenWidth` | the room's place at the screen's top left corner; how wide the screen is: 256, more in widescreen (always 224 high). Do not count on 256 |
| `Game.Lights`, `Game.Assets` | see below |
| `Game.Memory` | the console's memory by address, for what has no name here |
| `ModContext` | `Log` (in `mods.log`), `Settings` (a JSON file the player can edit), `AddKey`, `Folder` |

Places are in pixels from the room's top left corner. What a mod writes stays: Samus's energy set in `Frame` is what the
next frame begins with, and what a save keeps.

## Lights

They start again from nothing each frame: set them in `Game.Events.Lighting`, which is raised only when the picture shows a
room.

```csharp
Game.Events.Lighting.Subscribe(lights =>
{
    lights.SetAmbient(new LightColor(0.3f, 0.3f, 0.4f));   // or Walls, Background and Sprites apart
    lights.Add(new Light(Game.Samus.X, Game.Samus.Y, 80, LightColor.FromHex("#FFE0A0")));
    if (Game.Samus.Aim is { } aim)   // a beam, seen in the air
        lights.Add(new Light(aim.X, aim.Y, 200, LightColor.White) { Direction = aim.Direction, Spread = 40, Haze = 0.2f });
});
```

The room's walls stop a light unless `Shadows` is false. The energy, the map and messages are never darkened. Several mods can
add lights; the ambient is that of the last one that sets it.

## The game's data

`Game.Assets` has the levels, tile sets, palettes, backgrounds, scenes and sounds by name, unpacked. What a mod puts in the place
of one is what the game loads next:

```csharp
byte[] palette = Game.Assets.Get("tilesets/00/palette");   // 128 colors of two bytes: 5 bits each of red, green, blue
Game.Assets.Replace("tilesets/00/palette", changed);
```

`Norforge --export folder` writes everything to look at: a picture of each room and tile set, the sound samples as WAV,
`rooms.json` (each room's states, doors, tile set, level and enemies), and under `raw/` the assets as `Get` gives them. The tables
that the game reads by address (rooms, enemies, animations, sprites' tiles) are in whole banks, `banks/80` to `banks/DF`: these
keep their size, and only a change made in `Load` counts.

What is exported is Nintendo's: do not put it in a mod that you share. Read it and change it in `Load` instead.

## How they are loaded

From `Mods` beside `Norforge.exe`, and `Mods` in the player's folder (`%LOCALAPPDATA%\Norforge`): each in a folder of its own, with
a library of the same name. `Dependencies` puts a mod after those it needs. A mod that cannot load is left out, and a handler that
fails is no longer called: `mods.log` says why. `--no-mods` starts without any.

A mod is a program like any other, with all of the player's rights on the computer: only install those you trust.

A mod built for API 1.0 runs with any 1.x. The game's own code under the API (`Norforge.Game`) promises nothing: it changes.

`SmDiff rom <file> 100000 c 1 play alone mods` plays with the built mods beside sm's C and stops at the first difference: for a
mod like DynamicLights, which must change nothing in the game.

## Giving it to others

A `.zip` of the mod's folder (`Mods/Regeneration/`, with `Regeneration.dll` and its other files). In the launcher: Mods, then Add a
mod, or the `.zip` dropped on its window. There is one mod in a `.zip`, and its folder takes the name of its `.dll`. The constructor
of a mod also runs when the launcher lists the mods, even for one that is off: do nothing there, everything in `Load`.
