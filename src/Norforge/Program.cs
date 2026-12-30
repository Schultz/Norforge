using Norforge;
using Norforge.Api.Loading;

// Norforge [rom] [--data folder] [--profile folder] [--no-mods] [--list-mods file] [--export folder] [--size 1920x1080] [--shot file.png --frames n|--run file.run|report.zip [--list part]] [--achievements-host http://127.0.0.1:port]
string? rom = null, data = null, profile = null, modList = null, shot = null, export = null, run = null, host = null;
bool mods = true;
int frames = 0;
int? list = null;
(int Width, int Height)? size = null;
try
{
    for (int i = 0; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--data": data = args[++i]; break;
            case "--profile": profile = Path.GetFullPath(args[++i]); break;
            case "--list-mods": modList = Path.GetFullPath(args[++i]); break;
            case "--no-mods": mods = false; break;
            case "--export": export = Path.GetFullPath(args[++i]); break;
            case "--size": size = args[++i].Split('x') is [var w, var h] ? (int.Parse(w), int.Parse(h)) : throw new FormatException(); break;
            case "--shot": shot = Path.GetFullPath(args[++i]); break;
            case "--run": run = Path.GetFullPath(args[++i]); break;
            case "--achievements-host": host = args[++i]; break;   // for the checks
            case "--list": list = int.Parse(args[++i]); break;   // the achievements' list, open in the picture
            case "--frames": frames = int.Parse(args[++i]); break;
            default: rom = Path.GetFullPath(args[i]); break;
        }
    }
}
catch (Exception e) when (e is IndexOutOfRangeException or ArgumentException or FormatException)
{
    Console.Error.WriteLine("Norforge [rom] [--data folder] [--profile folder] [--no-mods] [--list-mods file] [--export folder] [--size 1920x1080] [--shot file.png --frames n|--run file.run|report.zip [--list part]] [--achievements-host http://127.0.0.1:port]");
    return 2;
}

// The player's folder: the game's data, made once from the ROM, their mods, and the saves and settings; with a profile (the
// launcher's), these last two are in its own folder
data = Path.GetFullPath(data ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Norforge"));
profile ??= data;
Directory.CreateDirectory(data);
Directory.CreateDirectory(Path.Combine(profile, "saves"));
Environment.CurrentDirectory = profile;
string[] modFolders = [Path.Combine(AppContext.BaseDirectory, "Mods"), Path.Combine(data, "Mods")];

if (modList != null)
{
    ModLoader.WriteList(modFolders, modList);
    return 0;
}

if (export != null)
{
    if (PlayerAssets.Get(data, profile, rom, out string problem) is not { } assets)
    {
        Console.Error.WriteLine(problem);
        return 1;
    }
    AssetExport.Write(assets, export, Console.WriteLine);
    return 0;
}

if (run != null && (shot == null || list != null))
{
    Console.Error.WriteLine("--run is for --shot, without --list");
    return 2;
}
using var game = new NorforgeGame(data, rom, mods ? modFolders : [], size, shot, frames, run, list, host);
try
{
    game.Run();
}
catch (Exception e) when (game.ReportCrash(e))   // never caught: it only looks, while all is still there
{
}
ModLoader.UnloadAll();
return game.Failed ? 1 : 0;
