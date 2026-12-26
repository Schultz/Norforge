using Norforge;
using Norforge.Reference;

// Norforge [rom] [--mode csharp|c|both|rom] [--data folder] [--shot file.png --frames n]
string? rom = null, data = null, shot = null;
var mode = ReferenceMode.CSharp;
int frames = 0;
try
{
    for (int i = 0; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--mode": mode = Enum.Parse<ReferenceMode>(args[++i], true); break;
            case "--data": data = args[++i]; break;
            case "--shot": shot = Path.GetFullPath(args[++i]); break;
            case "--frames": frames = int.Parse(args[++i]); break;
            default: rom = Path.GetFullPath(args[i]); break;
        }
    }
}
catch (Exception e) when (e is IndexOutOfRangeException or ArgumentException or FormatException)
{
    Console.Error.WriteLine("Norforge [rom] [--mode csharp|c|both|rom] [--data folder] [--shot file.png --frames n]");
    return 2;
}

// The player's folder: the saves, and where the ROM is (never a copy of it)
data = Path.GetFullPath(data ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Norforge"));
Directory.CreateDirectory(Path.Combine(data, "saves"));
Environment.CurrentDirectory = data;   // sm reads and writes "saves" there

using var game = new NorforgeGame(rom, mode, shot, frames);
game.Run();
return game.Failed ? 1 : 0;
