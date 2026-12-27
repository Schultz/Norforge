using System.IO.Compression;

namespace Norforge.Launcher.Model;

/// <summary>Copies of a profile's saves, in its backups folder: made before each game when they changed, and when asked.</summary>
internal static class Backups
{
    private const int Kept = 20;

    public static IEnumerable<string> Of(Profile profile)
    {
        string folder = FolderOf(profile);
        return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.zip").Select(f => Path.GetFileNameWithoutExtension(f)).OrderDescending(StringComparer.Ordinal) : [];
    }

    /// <summary>False: there was nothing to copy, or nothing new.</summary>
    public static bool Make(Profile profile)
    {
        if (!File.Exists(profile.SaveFile))
            return false;
        byte[] save = File.ReadAllBytes(profile.SaveFile);
        string folder = FolderOf(profile);
        if (Of(profile).FirstOrDefault() is { } last && Read(Path.Combine(folder, last + ".zip")).AsSpan().SequenceEqual(save))
            return false;
        Directory.CreateDirectory(folder);
        string name = $"{DateTime.Now:yyyy-MM-dd HH.mm.ss}", file = Path.Combine(folder, name + ".zip");
        for (int i = 2; File.Exists(file); i++)
            file = Path.Combine(folder, $"{name} {i}.zip");
        using (ZipArchive zip = ZipFile.Open(file, ZipArchiveMode.Create))
        using (Stream entry = zip.CreateEntry("sm.srm").Open())
            entry.Write(save);
        foreach (string old in Of(profile).Skip(Kept).ToArray())
            File.Delete(Path.Combine(folder, old + ".zip"));
        return true;
    }

    /// <summary>What was there is copied first.</summary>
    public static void BringBack(Profile profile, string name)
    {
        if (!Of(profile).Contains(name))
            throw new Refusal("That backup is not there any more.");
        byte[] save = Read(Path.Combine(FolderOf(profile), name + ".zip"));   // before: making one can remove the oldest
        Make(profile);
        Directory.CreateDirectory(Path.GetDirectoryName(profile.SaveFile)!);
        File.WriteAllBytes(profile.SaveFile, save);
    }

    private static string FolderOf(Profile profile) => Path.Combine(profile.Folder, "backups");

    private static byte[] Read(string file)
    {
        using ZipArchive zip = ZipFile.OpenRead(file);
        using Stream entry = (zip.GetEntry("sm.srm") ?? throw new Refusal("That backup has no save in it.")).Open();
        using var all = new MemoryStream();
        entry.CopyTo(all);
        return all.ToArray();
    }
}
