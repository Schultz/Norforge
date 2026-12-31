# To do

In the order they are planned. What is done is in the README's table.

## 1. Launcher

- [x] ROM once, profiles (saves, options, mods of their own), mods (add, remove, on or off), options, backups, Play
- [x] Keys and controller buttons to choose
- [x] A mod's choices on its card (`Mod.Options`); others in `ModSettings/` by hand
- [x] The controller moves in the launcher (`ui/pad.js`), with a keyboard on the screen for names. To try with a real one
- [x] An icon, for the launcher and the game (`tools/Icon/icon.py`)
- [x] A package to download (`tools/package.ps1`, a .zip), and updates by the launcher (`Model/Updates.cs`)
- [x] Where the releases will be: GitHub, `UpdateAddress` in `Release.props`
- [ ] The first release there: until then the launcher looks and finds none
- [ ] A catalogue of mods to browse, once there are mods to put in it

## 2. Achievements

### Norforge's own

For everyone, with no account, in each profile (`achievements.json`). `GameSet.cs` has them all, in words of our own: not RetroAchievements'.

- [x] The story, bosses (also with no energy lost), items, collections, skills, challenges, secrets; those that a save had already done are given at once
- [x] In the launcher: the list by profile, before it was ever played too
- [x] For mods: achievements of their own (`Mod.Achievements`)
- [x] In the game: the list, over the game (F6, or a button chosen in Controls)
- [x] Never turned off by what mods change: only RetroAchievements is

### RetroAchievements, for who has an account

The player's own RetroAchievements account and the official Super Metroid set. Their rules for
[decompilations](https://docs.retroachievements.org/general/recomps-and-decomps), read on 2026-12-27: allowed in **casual mode
only**, no hardcore and no leaderboards; the original game's set, not one of our own; no approval needed; the logic must be their
library's ([rcheevos](https://github.com/RetroAchievements/rcheevos), MIT), never written again.

Built into Norforge, not a mod: it must know which mods run, keep the player's token away from them, and sign in from the launcher.
Mods are told when one is earned. Off until the player signs in.

- [x] Build rcheevos as a native library, called from C# (`rc_client`), hardcore turned off as soon as it is made
- [x] Its `read_memory` on the console's memory: Norforge keeps the SNES's own layout, so no table of addresses is needed. To
      check against rcheevos' `consoleinfo.c`: work memory first, then the save memory
- [x] The ROM's RetroAchievements hash kept when the data is made (data version 3): the game is found by it, never by a fixed number
- [x] Requests over HTTPS from C#, always as `Norforge/<version> (<system>)`
- [x] Signing in, in the launcher: the password is used once and never kept, only the name and the token, protected by the system
- [x] In the game: a notice when one is earned, the progress, and what could not be sent is sent later, while the game is open
- [x] For mods: an event when one is earned (`Game.Events`)
- [x] In the launcher: an Achievements page (earned, to earn, pictures)
- [x] Mods that change the game: what they call in the API turns RetroAchievements off until the game is started again. Their rules
      say nothing of mods: ask them
- [ ] Try it with a real account: so far only with a server of the checks' own
- [ ] What was earned with no connection is lost if the game is closed before it is back: keep it, if their rules allow
- [ ] Ask RAdmin to add Norforge to the clients they know, or players see an "Unknown Emulator" warning
- [ ] Before it is given to others: a run of the whole game by hand, start to end (the 100 % TAS goes through). An achievement earned by a fault of the port cannot be taken back

## 3. The game

- [x] The whole game played by itself, to 100 % (`tools/TasCheck`): the same as the original from power-on to the credits. It found
      three faults that came from sm's C, put right: the speed of Ridley and the baby Metroid, how high a power bomb reaches enemies, and the
      screen's effects after a message
- [x] Another way to play: any %, the same as the original too
- [x] Looked at with `tools/PlayMcp`: saving, loading, dying, map and pause; both runs in widescreen, a picture of each room; bosses, X-ray and power bombs there. Put right: the X-ray and
      Kraid were cut at the console's screen, and the lamp shone beside the X-ray
- [ ] Play it from start to end by hand, with a real controller and ears: what no check can judge
- [ ] Low % and other routes: other TASes
- [x] At the ship the save was written when "Save completed." closes, as in the original: who quit while it was shown lost it. Now before (the save stations always did)
- [ ] HD with less work for the processor (shaders), for slower computers
- [ ] HD water and reflections; motion smoother than 60 pictures a second
- [ ] The title and other mode 7 scenes in widescreen
- [ ] The translated code (`Game/Banks`) made readable, part by part

### Ideas, many from Triforge

In the order they seem worth it. Only what is ticked is begun.

- [x] A fault told with a key (F8), and by itself when the game stops on an error: the buttons since the start, the picture and the log in one file, that the player sends or not
- [ ] Save states, some slots of them, and a key to go back a few seconds (`Moment.cs` in `tools/PlayMcp` is the beginning). Off with RetroAchievements if their rules say so
- [x] A key for a picture to a file (F12)
- [x] Fast, balanced or beautiful with one choice, in the launcher's options
- [ ] The best of the three for the player's computer, tried at the first start
- [ ] Brightness; the size and place of the energy and the map; how strong the lights are, in the launcher
- [ ] The game starts with no sound device, and follows when headphones are put in: to try
- [ ] A crash told in the launcher, with what to do: open the report it left
- [ ] L, R, Start and Select together: back to the choice of the game
- [ ] Controllers that are not known: a page to teach their buttons; the game with the controller while another window is in front, as a choice
- [ ] The Steam Deck: its keyboard, the launcher closed while the game runs
- [x] Fans' patches (.ips, .ups, .bps) on a profile's game: what is data plays, the ROM's program does not, and the launcher says how much of it a
      patch changes. 24 hacks tried (`tools/PatchCheck`): each room entered and walked in
- [x] Several patches on one profile, in an order, each on or off
- [ ] Patches in .rar and .7z: unpacked by hand so far
- [x] The small programs that many hacks share, in C# (`Game/SharedCode.cs`), and the numbers in the game's program (`numbers` in
      `tools/Translate/config.json`)
- [ ] More of them: how much of the items was found, at the end; Kraid from the other side; the charge beam's and the drops' tables where hacks
      moved them; the map's scrolling; the energy and the map drawn in another way
- [ ] Music packs (MSU-1), translations of the game's texts
- [ ] The MCP server for who makes mods: rooms, enemies and pictures looked at and changed

## 4. Randomizers

### Seeds of the community

Seeds of [VARIA](https://varia.run/) ([code](https://github.com/theonlydude/RandomMetroidSolver), Python, MIT) and of
[Map Rando](https://maprando.com) ([code](https://github.com/blkerby/MapRandomizer), Rust, MIT but for the folders with a license of
their own), played exactly as they are made. Read on 2026-12-27.

What makes it hard: a seed is a changed ROM, and not only its data (items, doors, rooms). Both put in dozens of patches of the
SNES's own machine code (new items, door colors, the map, saves, the escape, fast doors), and Map Rando makes the ROM 4 MB. Norforge
runs C# made from the unchanged game: it would never run those patches. Writing each again in C# is a second game to keep up with, and one
that is nearly right makes a seed that cannot be finished.

The plan: for a seed, the ROM's own code runs, on a 65816 processor in C#, over the console that is there already (memory, DMA,
picture, sound). New versions of the randomizers then work with nothing to do. The unchanged game stays C#.

- [ ] The 65816 in C#, checked instruction by instruction with public tests, then with the unchanged ROM against the C# game, frame by frame
- [ ] Time as the console has it, as far as the patches need it: interrupts in the middle of the picture, slowdown
- [ ] Maps for ROMs up to 4 MB, and the save memory's size as the seed says
- [ ] Open a seed: a .sfc from their sites, or a patch (.ips, .bps) on the player's own ROM. Kept in the player's folder, never shared
- [ ] In the launcher: a page of seeds, each with its own saves
- [ ] Checks: seeds of both with many different settings, against an accurate emulator with the same buttons; then some finished by hand
- [ ] HD, widescreen, lights and prompts with a seed: they read the game's memory, and some of it is elsewhere. Off where it is not sure
- [ ] Mods with a seed: those that only look and draw first
- [ ] Achievements with a seed: RetroAchievements off (another game to them); of Norforge's own, those that still mean something
- [ ] Later: make seeds from the launcher, with their own programs, and the same seed as their sites give for the same settings and version

### Norforge's own

A randomizer in C#, as a mod, the way
[Triforge's](https://github.com/Lejiww/Triforge-mods/blob/main/RANDOMIZER.md) is made: the game stays C#, and the seed is rules on top of
it. HD, widescreen, lights and other mods go on as they are. Its seeds are its own: those of VARIA and Map Rando are for the part above.

- [ ] In the mod API, what it needs: the item at each place, doors and their colors, where the game starts, bosses, the escape, texts
- [ ] The logic: what can be reached with what, by how hard the player wants it. To look at first: VARIA's (MIT), and
      [sm-json-data](https://github.com/kjbranch/sm-json-data) (its license is still to be read)
- [ ] Items shuffled first, every seed possible to finish; then areas, bosses and doors
- [ ] A seed for each save, chosen when a new game starts, with a code to share: the same code and version give the same seed
- [ ] A tracker over the game, which only knows what the player has seen, and a spoiler to open after
- [ ] Checks: thousands of seeds made and solved by the logic, then some finished by hand
- [ ] Achievements: RetroAchievements off, Norforge's own as with the community's seeds, and some of the randomizer's

## 5. Mods

- [ ] More for mods: items and doors, music, new enemies, text
- [ ] A template for a new mod, and a second example that changes the game
- [ ] A room editor
- [ ] Linux and macOS
