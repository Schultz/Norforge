using Norforge;
using Norforge.Api.Loading;

// Norforge [rom] [--data folder] [--no-mods] [--export folder] [--size 1920x1080] [--shot file.png --frames n]
string? rom = null, data = null, shot = null, export = null;
bool mods = true;
int frames = 0;
(int Width, int Height)? size = null;
try
{
    for (int i = 0; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--data": data = args[++i]; break;
            case "--no-mods": mods = false; break;
            case "--export": export = Path.GetFullPath(args[++i]); break;
            case "--size": size = args[++i].Split('x') is [var w, var h] ? (int.Parse(w), int.Parse(h)) : throw new FormatException(); break;
            case "--shot": shot = Path.GetFullPath(args[++i]); break;
            case "--frames": frames = int.Parse(args[++i]); break;
            default: rom = Path.GetFullPath(args[i]); break;
        }
    }
}
catch (Exception e) when (e is IndexOutOfRangeException or ArgumentException or FormatException)
{
    Console.Error.WriteLine("Norforge [rom] [--data folder] [--no-mods] [--export folder] [--size 1920x1080] [--shot file.png --frames n]");
    return 2;
}

// The player's folder: the saves, and the game's data, made once from the ROM
data = Path.GetFullPath(data ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Norforge"));
Directory.CreateDirectory(Path.Combine(data, "saves"));
Environment.CurrentDirectory = data;

if (export != null)
{
    if (PlayerAssets.Get(rom, out string problem) is not { } assets)
    {
        Console.Error.WriteLine(problem);
        return 1;
    }
    AssetExport.Write(assets, export, Console.WriteLine);
    return 0;
}

using var game = new NorforgeGame(rom, mods, size, shot, frames);
game.Run();
ModLoader.UnloadAll();
return game.Failed ? 1 : 0;
