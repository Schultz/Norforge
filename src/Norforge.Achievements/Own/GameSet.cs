using System.Numerics;
using static Norforge.Achievements.AchievementGroup;
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;

namespace Norforge.Achievements;

/// <summary>Norforge's own achievements, for everyone: no account is needed. They read the game's memory and never change it.</summary>
public static class GameSet
{
    private const int Hour = 60;

    // The game's own marks: for a boss its area and its bit there, in what is saved
    private readonly record struct Boss(string Id, string Name, int Area, int Bit, string Title, string Unhurt);

    private static readonly Boss[] s_bosses =
    [
        new("bomb_torizo", "the Bomb Torizo", 0, 4, "Not Just a Statue", "Statuesque"),
        new("spore_spawn", "Spore Spawn", 1, 2, "Weed Killer", "Hay Fever Free"),
        new("kraid", "Kraid", 1, 1, "Bigger Than the Room", "Out of His Reach"),
        new("crocomire", "Crocomire", 2, 2, "Mind the Edge", "Never a Step Back"),
        new("phantoon", "Phantoon", 3, 1, "Power Restored", "Ghost of a Chance"),
        new("botwoon", "Botwoon", 4, 2, "Snake in the Wall", "Whack-a-Worm"),
        new("draygon", "Draygon", 4, 1, "Deep Trouble", "Hands Off"),
        new("golden_torizo", "the Golden Torizo", 2, 4, "All That Glitters", "Gold Standard"),
        new("ridley", "Ridley", 2, 1, "Old Enemies", "Clipped Wings"),
    ];

    private static readonly (string Id, int Bit, string Name, string Title)[] s_items =
    [
        ("morph_ball", 4, "the Morph Ball", "Roll With It"), ("bombs", 0x1000, "the Bombs", "Short Fuse"),
        ("hi_jump", 0x100, "the Hi-Jump Boots", "Head for Heights"), ("varia", 1, "the Varia Suit", "Dressed for the Heat"),
        ("speed_booster", 0x2000, "the Speed Booster", "No Brakes"), ("grapple", 0x4000, "the Grappling Beam", "Swing Time"),
        ("xray", 0x8000, "the X-Ray Scope", "Seeing Through It"), ("gravity", 0x20, "the Gravity Suit", "Light as Water"),
        ("space_jump", 0x200, "the Space Jump", "Who Needs Floors"), ("spring_ball", 2, "the Spring Ball", "Bouncing Back"),
        ("screw_attack", 8, "the Screw Attack", "Do Not Touch"),
    ];

    private static readonly (string Id, int Bit, string Name, string Title)[] s_beams =
    [
        ("charge", 0x1000, "the Charge Beam", "Hold That Thought"), ("ice", 2, "the Ice Beam", "Cold Shoulder"),
        ("wave", 1, "the Wave Beam", "Walls Are No Matter"), ("spazer", 4, "the Spazer", "Three for One"), ("plasma", 8, "the Plasma Beam", "Straight Through"),
    ];

    public static IReadOnlyList<GameAchievement> All { get; } = [.. Make()];

    public static string PictureOf(AchievementGroup group) => Picture(group.ToString().ToLowerInvariant());
    /// <summary>Of a mod's that brings none.</summary>
    public static string ModPicture => Picture("mods");
    private static string Picture(string name) => Path.Combine(AppContext.BaseDirectory, "AchievementPictures", name + ".png");

    private static GameAchievement If(string id, AchievementGroup group, string title, string description, Func<GameWatch, bool> done) =>
        new(id, group, title, description) { Measure = w => done(w) ? 1 : 0 };

    private static GameAchievement Count(string id, string title, string description, int goal, Func<int> measure, AchievementGroup group = Collection) =>
        new(id, group, title, description) { Goal = goal, Measure = _ => measure() };

    private static IEnumerable<GameAchievement> Make()
    {
        yield return If("ceres", Story, "Last One Out", "Get away from the Ceres station.", _ => area_index < 6);
        yield return If("awake", Story, "Something Stirs", "Wake what sleeps under Crateria.", _ => Happened(0));
        yield return If("wrecked_ship", Story, "Lost and Found", "Go into the Wrecked Ship.", _ => area_index == 3);
        yield return If("maridia", Story, "Into the Deep", "Reach Maridia.", _ => area_index == 4);
        yield return Count("guardians", "Four Statues", "Beat Kraid, Phantoon, Draygon and Ridley.", 4,
            () => (Beaten(1, 1) ? 1 : 0) + (Beaten(3, 1) ? 1 : 0) + (Beaten(4, 1) ? 1 : 0) + (Beaten(2, 1) ? 1 : 0), Story);
        yield return If("tourian", Story, "The Way Down", "Open the way to Tourian.", _ => Happened(0xA));
        yield return Count("metroids", "Pest Control", "Clear the four halls of Metroids in Tourian.", 4,
            () => Enumerable.Range(0x10, 4).Count(Happened), Story);
        yield return If("mother_brain", Story, "Unplugged", "Beat Mother Brain.", _ => Beaten(5, 2));
        yield return If("escape", Story, "See You Next Mission", "Leave Zebes before it is gone.", w => w.Leaving);

        foreach (Boss b in s_bosses)
            yield return If(b.Id, Bosses, b.Title, $"Beat {b.Name}.", _ => Beaten(b.Area, b.Bit));
        foreach (Boss b in s_bosses)
            yield return If(b.Id + "_unhurt", Challenges, b.Unhurt, $"Beat {b.Name} without losing any energy in the room.", w => w.BeatenUnhurt(b.Area, b.Bit));

        foreach (var (id, bit, name, title) in s_items)
            yield return If(id, Items, title, $"Find {name}.", _ => (collected_items & bit) != 0);
        foreach (var (id, bit, name, title) in s_beams)
            yield return If(id, Items, title, $"Find {name}.", _ => (collected_beams & bit) != 0);
        yield return If("missile", Items, "Red Doors Welcome", "Find your first missiles.", _ => samus_max_missiles > 0);
        yield return If("super_missile", Items, "Green Light", "Find your first Super Missiles.", _ => samus_max_super_missiles > 0);
        yield return If("power_bomb", Items, "Cover Your Ears", "Find your first Power Bombs.", _ => samus_max_power_bombs > 0);
        yield return If("reserve", Items, "Rainy Day", "Find a Reserve Tank.", _ => samus_max_reserve_health > 0);

        yield return Count("energy_7", "Half Full", "Find 7 Energy Tanks.", 7, EnergyTanks);
        yield return Count("energy_14", "Full of Life", "Find all 14 Energy Tanks.", 14, EnergyTanks);
        yield return Count("reserve_4", "Ready for Anything", "Find all 4 Reserve Tanks.", 4, () => samus_max_reserve_health / 100);
        yield return Count("missile_230", "Arsenal", "Carry 230 missiles.", 230, () => samus_max_missiles);
        yield return Count("super_missile_50", "Super Stock", "Carry 50 Super Missiles.", 50, () => samus_max_super_missiles);
        yield return Count("power_bomb_50", "Bomb Collector", "Carry 50 Power Bombs.", 50, () => samus_max_power_bombs);
        yield return Count("found_50", "Halfway There", "Find 50% of all items.", 50, Found);
        yield return Count("found_100", "Nothing Left Behind", "Find 100% of all items.", 100, Found);

        yield return If("wall_jump", Skills, "Off the Wall", "Jump off a wall.", w => w.Playing && samus_pose is kPose_83_FaceR_Walljump or kPose_84_FaceL_Walljump);
        yield return If("shinespark", Skills, "Human Rocket", "Let a shinespark go.", w => w.Playing && samus_pose is >= kPose_C9_FaceR_Shinespark_Horiz and <= kPose_CE_FaceL_Shinespark_Diag);
        yield return If("crystal_flash", Skills, "Light Show", "Do a Crystal Flash.", w => w.Playing && samus_pose is kPose_D3_FaceR_CrystalFlash or kPose_D4_FaceL_CrystalFlash);

        yield return If("ending_10h", Challenges, "Before Dinner", "Finish the game in under 10 hours.", w => w.Leaving && Minutes < 10 * Hour);
        yield return If("ending_3h", Challenges, "Helmet Off", "Finish the game in under 3 hours.", w => w.Leaving && Minutes < 3 * Hour);
        yield return If("ending_90m", Challenges, "In a Hurry", "Finish the game in under an hour and a half.", w => w.Leaving && Minutes < Hour + Hour / 2);
        yield return If("ending_100", Challenges, "Clean Sweep", "Finish the game with 100% of all items.", w => w.Leaving && Found() >= 100);
        yield return If("ending_20", Challenges, "Travelling Light", "Finish the game with 20% of all items or less.", w => w.Leaving && Found() <= 20);
        yield return If("no_gravity", Challenges, "Heavy Boots", "Beat Botwoon before you find the Gravity Suit.", _ => Beaten(4, 2) && (collected_items & 0x20) == 0);

        yield return If("animals", Secrets, "No One Left Behind", "Free the animals during the escape.", _ => Happened(0xF));
        yield return If("tube", Secrets, "Breaking Glass", "Break the glass tube in Maridia.", _ => Happened(0xB));
        yield return If("shaktool", Secrets, "Digging Deep", "Get through Shaktool's room.", _ => Happened(0xD));
        yield return If("chozo", Secrets, "A Helping Hand", "Have a Chozo statue lower the acid.", _ => Happened(0xC));
        yield return If("game_over", Secrets, "Only Human", "Run out of energy.", w => w.Dying);
    }

    private static int Minutes => game_time_hours * 60 + game_time_minutes;
    private static int EnergyTanks() => Math.Max(0, samus_max_health - 99) / 100;

    /// <summary>As the game counts at its end: 100 things.</summary>
    private static int Found() => EnergyTanks() + samus_max_reserve_health / 100 + (samus_max_missiles + samus_max_super_missiles + samus_max_power_bombs) / 5
        + BitOperations.PopCount(collected_items) + BitOperations.PopCount(collected_beams);

    private static unsafe bool Happened(int what) => (events_that_happened[what >> 3] & 1 << (what & 7)) != 0;
    internal static unsafe bool Beaten(int area, int bit) => (boss_bits_for_area[area] & bit) != 0;
}
