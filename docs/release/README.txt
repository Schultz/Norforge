NORFORGE
========

Norforge plays Super Metroid on the PC from your own copy of the game, in widescreen and HD, open to mods.

There is nothing of the original game in it. The first time, the launcher asks for your ROM (the Japan/USA version, a .sfc
or .smc file) and makes the game's data from it, on your computer. It does not need the ROM after that.

Starting
--------
Unpack the whole .zip in a folder of your own (not in Program Files: Norforge could not update itself there), then open
Launcher\NorforgeLauncher.exe.

It needs Windows 10 or 11, 64 bits. Nothing has to be installed: .NET is in it. The launcher's window is made with
Microsoft Edge WebView2, which Windows 11 has, and nearly every Windows 10; if the window does not open, get it from Microsoft:
https://developer.microsoft.com/microsoft-edge/webview2/

The programs are not signed: the first time, Windows may say that it protected your PC. More info, then Run anyway.

Your files
----------
Your profiles, saves, the mods you add and the game's data are not here, but in %LOCALAPPDATA%\Norforge (in the launcher:
About, Open folder). An update does not touch them, and removing Norforge leaves them: delete that folder too if you want
nothing to stay. The game's data is Nintendo's, for you alone: do not share it.

LICENSE.txt is Norforge's license. THIRD-PARTY-NOTICES.txt and the Licenses folder have those of the work it is built on.
Fan-made, with no link to Nintendo.
