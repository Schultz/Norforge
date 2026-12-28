using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Norforge.Achievements;

/// <summary>The player's RetroAchievements account, one for all their profiles, in Achievements/ of their folder. Never the password.</summary>
/// <param name="Token">What RetroAchievements gave for it.</param>
public sealed record Account(string Name, string DisplayName, string Token)
{
    private sealed record Kept(string Name, string DisplayName, string Token);

    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static string Folder(string player) => Path.Combine(player, "Achievements");
    private static string File_(string player) => Path.Combine(Folder(player), "account.json");

    /// <summary>Null: not signed in, or what is there was made by another user of the computer.</summary>
    public static Account? Load(string player)
    {
        try
        {
            return File.Exists(File_(player)) && JsonSerializer.Deserialize<Kept>(File.ReadAllText(File_(player)), s_json) is { Name: not null, Token: not null } kept
                ? new(kept.Name, kept.DisplayName ?? kept.Name, Encoding.UTF8.GetString(Open(Convert.FromBase64String(kept.Token)))) : null;
        }
        catch (Exception e) when (e is JsonException or FormatException or CryptographicException or IOException)
        {
            return null;
        }
    }

    public void Save(string player)
    {
        Directory.CreateDirectory(Folder(player));
        // What was earned by another is not this one's
        if (AchievementShelf.Load(player)?.User != Name)
            AchievementShelf.Forget(player);
        string file = File_(player), text = JsonSerializer.Serialize(new Kept(Name, DisplayName, Convert.ToBase64String(Close(Encoding.UTF8.GetBytes(Token)))), s_json);
        var how = new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write };
        if (!OperatingSystem.IsWindows())
            how.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        using var writer = new StreamWriter(file, how);
        writer.Write(text);
    }

    public static void Forget(string player)
    {
        File.Delete(File_(player));
        AchievementShelf.Forget(player);
    }

    // Windows' own, for this user of this computer; elsewhere only the file's rights
    private static byte[] Close(byte[] data) => OperatingSystem.IsWindows() ? ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser) : data;
    private static byte[] Open(byte[] data) => OperatingSystem.IsWindows() ? ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser) : data;
}

/// <summary>The achievements as the game last had them, for the launcher to show: it never says to RetroAchievements that one is playing.</summary>
public sealed record AchievementShelf(string User, DateTime When, List<AchievementInfo> All)
{
    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web);

    private static string File_(string player) => Path.Combine(Account.Folder(player), "list.json");

    public static AchievementShelf? Load(string player)
    {
        try
        {
            return File.Exists(File_(player)) ? JsonSerializer.Deserialize<AchievementShelf>(File.ReadAllText(File_(player)), s_json) is { User: not null, All: not null } shelf ? shelf : null : null;
        }
        catch (Exception e) when (e is JsonException or IOException)
        {
            return null;
        }
    }

    public void Save(string player)
    {
        Directory.CreateDirectory(Account.Folder(player));
        File.WriteAllText(File_(player) + ".new", JsonSerializer.Serialize(this, s_json));
        File.Move(File_(player) + ".new", File_(player), true);
    }

    public static void Forget(string player) => File.Delete(File_(player));

    /// <summary>Where a badge's picture is kept once it was had. Null: its name is not one for a file.</summary>
    public static string? BadgeFile(string player, AchievementInfo of, bool earned) =>
        of.Badge.Length > 0 && of.Badge.All(char.IsAsciiLetterOrDigit) ? Path.Combine(Account.Folder(player), "badges", $"{of.Badge}{(earned ? "" : "_lock")}.png") : null;
}
