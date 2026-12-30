using System.IO.Compression;
using System.Text;
using Norforge;
using Norforge.SuperMetroid;
using PatchCheck;

// Patches on the game: the kinds of files, what is told of them, and that the game goes on in all their rooms.
if (args.Length < 1)
{
    Console.WriteLine("""
        PatchCheck <supermetroid_assets.dat>                        checks with patches of its own
        PatchCheck <supermetroid_assets.dat> look <patch>...        what is told of these (.ips, .ups, .bps, or a .zip with some)
        PatchCheck <supermetroid_assets.dat> make <patch> <to.dat>  the game's data with this one
        PatchCheck <supermetroid_assets.dat> rooms [patch]          a moment in each room that a door leads to
        """);
    return 2;
}
GameAssets original = GameAssets.Load(args[0]);
switch (args.Skip(1).ToArray())
{
    case []: return OwnPatches.Check(original);
    case ["look", .. var files]:
        foreach (string file in files)
            foreach (var (name, patch) in Patches(file))
                try
                {
                    PatchInfo info = PatchedGame.Make(original, patch, name).Patch!;
                    Console.WriteLine($"{name}\n    {string.Join(", ", info.Changed)}; rooms: {info.RoomsChanged} changed, {info.RoomsNew} new, {info.RoomsLacking} lacking; {info.Program} bytes of program");
                }
                catch (InvalidDataException e)
                {
                    Console.WriteLine($"{name}\n    refused: {e.Message}");
                }
        return 0;
    case ["make", var file, var to]:
        PatchedGame.Make(original, Patches(file).Last().Patch, Path.GetFileNameWithoutExtension(file)).Save(to);
        return 0;
    case ["rooms", .. var file]: return Walk.Rooms(args[0], file);
    case ["rooms-from", var from, .. var file]:   // by itself: a game that crashes takes its program with it
        Walk.From(file.Length == 0 ? original : PatchedGame.Make(original, Patches(file[0]).Last().Patch, file[0]), int.Parse(from));
        return 0;
    default: return 2;
}

static List<(string Name, byte[] Patch)> Patches(string file)
{
    if (!file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        return [(Path.GetFileName(file), File.ReadAllBytes(file))];
    var found = new List<(string, byte[])>();
    using ZipArchive zip = ZipFile.OpenRead(file);
    foreach (ZipArchiveEntry entry in zip.Entries.Where(e => RomPatch.Kinds.Contains(Path.GetExtension(e.Name).ToLowerInvariant())))
    {
        var data = new MemoryStream();
        using (Stream from = entry.Open())
            from.CopyTo(data);
        found.Add((entry.Name, data.ToArray()));
    }
    return found;
}
