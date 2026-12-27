# To do

In the order they are planned. What is done is in the README's table.

## 1. Launcher

- [x] ROM once, profiles (saves, options, mods of their own), mods (add, remove, on or off), options, backups, Play
- [x] Keys and controller buttons to choose
- [ ] Each mod's own settings (`ModSettings/`) on its card
- [ ] The controller moves in the launcher
- [ ] An icon, for the launcher and the game
- [ ] A package to download (.zip or setup), then updates offered by the launcher
- [ ] A catalogue of mods to browse, once there are mods to put in it

## 2. Achievements (RetroAchievements)

The player's own RetroAchievements account and the official Super Metroid set. Their rules for
[decompilations](https://docs.retroachievements.org/general/recomps-and-decomps), read on 2026-12-27: allowed in **casual mode
only**, no hardcore and no leaderboards; the original game's set, not one of our own; no approval needed; the logic must be their
library's ([rcheevos](https://github.com/RetroAchievements/rcheevos), MIT), never written again.

Built into Norforge, not a mod: it must know which mods run, keep the player's token away from them, and sign in from the launcher.
Mods are told when one is earned. Off until the player signs in.

- [ ] Build rcheevos as a native library, called from C# (`rc_client`), hardcore turned off as soon as it is made
- [ ] Its `read_memory` on the console's memory: Norforge keeps the SNES's own layout, so no table of addresses is needed. To
      check against rcheevos' `consoleinfo.c`: work memory first, then the save memory
- [ ] The ROM's RetroAchievements hash kept when the data is made (data version 3): the game is found by it, never by a fixed number
- [ ] Requests over HTTPS from C#, always as `Norforge/<version> (<system>)`
- [ ] Signing in, in the launcher: the password is used once and never kept, only the name and the token, protected by the system
- [ ] In the game: a notice when one is earned, the progress, and those earned offline sent later
- [ ] For mods: an event when one is earned (`Game.Events`)
- [ ] In the launcher: an Achievements page (earned, to earn, pictures)
- [ ] Mods that change the game. Their rules say nothing of mods: ask them. Until then, none is earned with a mod that is not
      known to change only the picture or sound (DynamicLights is one)
- [ ] Ask RAdmin to add Norforge to the clients they know, or players see an "Unknown Emulator" warning
- [ ] Before all this: a run of the whole game, start to end. An achievement earned by a fault of the port cannot be taken back

## 3. The game

- [ ] Play it from start to end by hand: sound, controller, bosses, doors, X-ray and power bombs in widescreen
- [ ] HD with less work for the processor (shaders), for slower computers
- [ ] HD water and reflections; motion smoother than 60 pictures a second
- [ ] The title and other mode 7 scenes in widescreen
- [ ] The translated code (`Game/Banks`) made readable, part by part

## 4. Mods

- [ ] More for mods: items and doors, music, new enemies, text, drawing on the screen
- [ ] A template for a new mod, and a second example that changes the game
- [ ] A room editor
- [ ] Linux and macOS
