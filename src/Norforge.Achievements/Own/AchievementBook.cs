using System.Text.Json;

namespace Norforge.Achievements;

/// <summary>What was earned in a profile, with any of its saves: achievements.json of its folder. Once earned, it stays.
/// The mods' are there too, as "mod.id": also while the mod is not.</summary>
public sealed class AchievementBook
{
    public const string FileName = "achievements.json";

    /// <param name="Best">For those that are a count: the most that was reached.</param>
    private sealed record Kept(Dictionary<string, DateTime>? Earned, Dictionary<string, int>? Best);

    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _file;
    private readonly Dictionary<string, DateTime> _earned = [];
    private readonly Dictionary<string, int> _best = [];
    private bool _changed;

    /// <param name="forGame">The game writes it: one that cannot be read is put aside, not written over.</param>
    public AchievementBook(string folder, bool forGame)
    {
        _file = Path.Combine(folder, FileName);
        try
        {
            if (File.Exists(_file) && JsonSerializer.Deserialize<Kept>(File.ReadAllText(_file), s_json) is { } kept)
                (_earned, _best) = (kept.Earned ?? [], kept.Best ?? []);
        }
        catch (IOException) when (!forGame) { }   // the game is writing it
        catch (JsonException e)
        {
            Console.Error.WriteLine($"{Path.GetFullPath(_file)} cannot be read: {e.Message}");
            if (forGame)
                File.Move(_file, $"{_file}.{DateTime.Now:yyyyMMddHHmmss}.bad");
        }
    }

    public bool Has(string id) => _earned.ContainsKey(id);
    public DateTime? When(string id) => _earned.TryGetValue(id, out DateTime when) ? when : null;
    public int Best(string id, int goal) => Has(id) ? goal : _best.GetValueOrDefault(id);
    public int Earned => GameSet.All.Count(a => Has(a.Id));

    /// <returns>It is earned by that.</returns>
    public bool Reached(string id, int goal, int count)
    {
        if (Has(id))
            return false;
        if (count >= goal)
        {
            _earned[id] = DateTime.Now;
            _best.Remove(id);
            return _changed = true;
        }
        if (count > _best.GetValueOrDefault(id))
        {
            _best[id] = count;
            _changed = true;
        }
        return false;
    }

    /// <summary>If there is something new.</summary>
    public void Save()
    {
        if (!_changed)
            return;
        try
        {
            File.WriteAllText(_file + ".new", JsonSerializer.Serialize(new Kept(_earned, _best), s_json));
            File.Move(_file + ".new", _file, true);
            _changed = false;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"The achievements could not be saved: {e.Message}");   // again with the next, or at the end
        }
    }
}
