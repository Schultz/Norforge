using System.Reflection;
using System.Text.Json;
using System.Runtime.Loader;

namespace Norforge.Api.Loading;

/// <summary>
/// Finds the mods (Mods/&lt;folder&gt;/&lt;folder&gt;.dll), checks them, and loads them after those they need. A mod that
/// cannot run is left out with a word in the log; the game goes on.
/// </summary>
internal static class ModLoader
{
    private sealed record Found(Mod Mod, string Folder, Version? Built);

    /// <summary>The mods that run, in the order they were loaded.</summary>
    public static IReadOnlyList<Mod> Loaded => s_loaded;
    private static readonly List<Mod> s_loaded = [];

    public static IEnumerable<ModKey> Keys => s_loaded.SelectMany(m => m.Context.Keys);

    /// <param name="folders">Where the mods are, each in a folder of its own.</param>
    /// <param name="dataFolder">The player's: the log, and the mods' settings.</param>
    /// <param name="off">Folders' names of those not to run: nothing of theirs is even read.</param>
    public static void LoadAll(IEnumerable<string> folders, string dataFolder, IReadOnlyCollection<string> off)
    {
        ModLog.Open(dataFolder);
        var found = new Dictionary<string, Found>(StringComparer.OrdinalIgnoreCase);
        foreach (string folder in In(folders))
            if (off.Contains(Path.GetFileName(folder), StringComparer.OrdinalIgnoreCase))
                ModLog.Write(Path.GetFileName(folder), "off");
            else
                Discover(folder, found, Refuse);

        var done = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);   // false: cannot run, or its turn has not ended
        foreach (string id in found.Keys)
            Load(id);

        bool Load(string id)
        {
            if (done.TryGetValue(id, out bool runs))
                return runs;
            done[id] = false;
            var (mod, folder, built) = found[id];
            if (ModApi.WhyNot(built) is { } why)
                return Refuse(id, why);
            try
            {
                foreach (string text in mod.Dependencies)
                {
                    string[] parts = text.Split(">=", StringSplitOptions.TrimEntries);
                    if (!found.TryGetValue(parts[0], out Found? needed))
                        return Refuse(id, $"it needs the mod {text}, which is not there");
                    if (parts.Length > 1 && needed.Mod.Version < Version.Parse(parts[1]))
                        return Refuse(id, $"it needs {text}, and {needed.Mod.Version} is there");
                    if (!Load(parts[0]))
                        return Refuse(id, $"it needs the mod {parts[0]}, which cannot run (or needs this one)");
                }
                mod.Context = new ModContext(mod, folder, Path.Combine(dataFolder, "ModSettings"));
                if (ModAchievement.ProblemOf(mod.Context.Achievements) is { } wrong)
                    return Refuse(id, wrong);
                Gameplay.Running = mod.Load;
                mod.Load(mod.Context);
            }
            catch (Exception e)
            {
                return Refuse(id, $"it failed:\n{e}");
            }
            s_loaded.Add(mod);
            ModLog.Write(id, $"{mod.Name} {mod.Version} by {mod.Author}");
            foreach (ModKey key in mod.Context.Keys)
                ModLog.Write(id, $"key {key.Key}: {key.Description}");
            return done[id] = true;
        }
    }

    /// <summary>What there is, for the launcher, as JSON: each folder with the mod in it, or why there is none.</summary>
    public static void WriteList(IEnumerable<string> folders, string file)
    {
        var list = new List<object>();
        foreach (string folder in In(folders))
        {
            var found = new Dictionary<string, Found>(StringComparer.OrdinalIgnoreCase);
            string? problem = null;
            Discover(folder, found, (_, why) => { problem ??= why; return false; });
            Found? mod = found.Values.FirstOrDefault();
            if (mod != null)
                problem ??= ModApi.WhyNot(mod.Built) ?? ModAchievement.ProblemOf(mod.Mod.Achievements);
            list.Add(new
            {
                folder = Path.GetFileName(folder), path = folder, id = mod?.Mod.Id, name = mod?.Mod.Name, version = mod?.Mod.Version.ToString(),
                options = mod?.Mod.Options.Where(o => o.Choices.Length > 0) ?? [],
                achievements = problem == null ? mod?.Mod.Achievements ?? [] : [],
                author = mod?.Mod.Author, description = mod?.Mod.Description, needs = mod?.Mod.Dependencies ?? [], problem,
            });
        }
        File.WriteAllText(file, JsonSerializer.Serialize(list));
    }

    private static IEnumerable<string> In(IEnumerable<string> roots) =>
        roots.Where(Directory.Exists).SelectMany(root => Directory.GetDirectories(root).Order(StringComparer.OrdinalIgnoreCase));

    private static bool Refuse(string id, string why)
    {
        ModLog.Write(id, $"error: not loaded, {why}");
        return false;
    }

    private static void Discover(string folder, Dictionary<string, Found> found, Func<string, string, bool> refuse)
    {
        string name = Path.GetFileName(folder), file = Path.Combine(folder, name + ".dll");
        if (!File.Exists(file))
        {
            refuse(name, $"there is no {name}.dll in its folder");
            return;
        }
        try
        {
            Assembly library = new Context(file).Load(file);
            var types = library.GetTypes().Where(t => t.IsSubclassOf(typeof(Mod)) && !t.IsAbstract).ToList();
            if (types.Count == 0)
                refuse(name, ModApi.WhyNot(ModApi.BuiltWith(library)) ?? "it has no class that derives from Mod");
            foreach (Type type in types)
            {
                var mod = (Mod)Activator.CreateInstance(type, true)!;
                if (!Mod.IsValidId(mod.Id))
                    refuse(name, $"its id '{mod.Id}' must be letters, digits and '_', starting with a letter");
                else if (!found.TryAdd(mod.Id, new(mod, folder, ModApi.BuiltWith(library))))
                    refuse(mod.Id, $"{found[mod.Id].Folder} has the same id as {folder}");
            }
        }
        catch (Exception e)
        {
            refuse(name, $"its library cannot be read:\n{e}");
        }
    }

    public static void UnloadAll()
    {
        foreach (Mod mod in s_loaded)
        {
            try
            {
                mod.Unload();
            }
            catch (Exception e)
            {
                ModLog.Write(mod.Id, $"error in Unload:\n{e}");
            }
        }
        s_loaded.Clear();
        Game.Events.Clear();
    }

    /// <summary>Whose a handler is, for the log.</summary>
    public static string OwnerOf(Delegate handler)
    {
        Assembly of = handler.Method.Module.Assembly;
        return s_loaded.FirstOrDefault(m => m.GetType().Assembly == of)?.Id ?? of.GetName().Name ?? "?";
    }

    /// <summary>Each mod has its own, so that two may bring different versions of a library. The game's own are shared.</summary>
    private sealed class Context(string file) : AssemblyLoadContext(Path.GetFileNameWithoutExtension(file))
    {
        /// <summary>From its bytes: the file stays free, to be built again while the game runs.</summary>
        public Assembly Load(string path)
        {
            using var library = new MemoryStream(File.ReadAllBytes(path));
            string symbols = Path.ChangeExtension(path, ".pdb");
            using var pdb = File.Exists(symbols) ? new MemoryStream(File.ReadAllBytes(symbols)) : null;
            return LoadFromStream(library, pdb);
        }

        protected override Assembly? Load(AssemblyName name)
        {
            if (name.Name!.StartsWith("Norforge"))
                return null;   // the game's
            string path = Path.Combine(Path.GetDirectoryName(file)!, name.Name + ".dll");
            return File.Exists(path) ? Load(path) : null;
        }
    }
}
