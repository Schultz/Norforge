# To do

In the order they are planned. What is done is in the README's table.

## 1. Launcher

- [x] ROM once, profiles (saves, options, mods of their own), mods (add, remove, on or off), options, backups, Play
- [x] Keys and controller buttons to choose
- [x] A mod's choices on its card (`Mod.Options`); others in `ModSettings/` by hand
- [ ] The controller moves in the launcher
- [ ] An icon, for the launcher and the game
- [ ] A package to download (.zip or setup), then updates offered by the launcher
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
- [ ] Before it is given to others: a run of the whole game, start to end. An achievement earned by a fault of the port cannot be taken back

## 3. The game

- [ ] Play it from start to end by hand: sound, controller, bosses, doors, X-ray and power bombs in widescreen
- [ ] HD with less work for the processor (shaders), for slower computers
- [ ] HD water and reflections; motion smoother than 60 pictures a second
- [ ] The title and other mode 7 scenes in widescreen
- [ ] The translated code (`Game/Banks`) made readable, part by part

## 4. Mods

- [ ] More for mods: items and doors, music, new enemies, text
- [ ] A template for a new mod, and a second example that changes the game
- [ ] A room editor
- [ ] Linux and macOS
