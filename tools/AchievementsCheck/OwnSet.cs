using System.Runtime.InteropServices;
using Norforge.Achievements;
using Norforge.SuperMetroid;

/// <summary>Norforge's own achievements, on a memory with no game in it: each mark put there by hand.</summary>
internal static unsafe class OwnSet
{
    public static void Run(string folder, Action<string, bool> check)
    {
        Directory.CreateDirectory(folder);
        byte* ram = (byte*)NativeMemory.AllocZeroed(0x20000);
        Rtl.g_ram = ram;
        var all = GameSet.All;
        check($"{all.Count} achievements: each its own id and title", all.Select(a => a.Id).Distinct().Count() == all.Count && all.Select(a => a.Title).Distinct().Count() == all.Count);
        check("a picture for each", all.All(a => File.Exists(GameSet.PictureOf(a.Group))));

        var told = new List<(string Id, bool FromSave)>();
        AchievementBook book = null!;
        GameWatch watch = null!;
        Open();
        void Open()
        {
            told.Clear();
            book = new AchievementBook(folder, true);
            watch = new GameWatch(book, (list, fromSave) => told.AddRange(list.Select(a => (a.Id, fromSave))));
        }
        bool Told(string id, bool fromSave = false) => told.Contains((id, fromSave));
        void Frame(int state)
        {
            Ram.game_state = (ushort)state;
            watch.Frame();
        }
        void Boss(int area, int bit) => Ram.boss_bits_for_area[area] |= (byte)bit;
        void Event(int what) => Ram.events_that_happened[what >> 3] |= (byte)(1 << (what & 7));

        // A new game: the intro has 900 missiles, demos have everything
        Ram.samus_max_missiles = 900;
        Frame(1); Frame(30); Frame(42);
        check("nothing by the intro and the demos", told.Count == 0);
        Ram.samus_max_missiles = 0;
        Ram.samus_max_health = Ram.samus_health = 99;
        Ram.area_index = 6;
        Frame(4); Frame(31); Frame(8);
        check("nothing by a new game", told.Count == 0);
        Frame(34); Frame(37);
        Ram.area_index = 0;
        Frame(6); Frame(8);
        check("away from Ceres, told as new", told.SequenceEqual([("ceres", false)]));
        Ram.samus_max_health = 399;
        Frame(8);
        check("a count kept, not earned", !told.Any(t => t.Id == "energy_7") && book.Best("energy_7", 7) == 3);
        Ram.collected_items |= 4;
        Frame(8);
        check("an item", Told("morph_ball"));
        int count = told.Count;
        Frame(8);
        check("once", told.Count == count);

        // Bosses: with no energy lost in the room, or with
        Ram.room_ptr = 1; Ram.area_index = 1; Ram.samus_health = 300;
        Frame(8);
        Ram.samus_health = 250;
        Frame(8);
        Ram.samus_health = 300;
        Frame(8);
        Boss(1, 1);
        Frame(8);
        check("Kraid, hurt", Told("kraid") && !Told("kraid_unhurt"));
        Ram.room_ptr = 2;
        Ram.samus_health = 200;   // lost on the way: it is another room
        Frame(8);
        Boss(1, 2);
        Frame(8);
        check("Spore Spawn, not hurt", Told("spore_spawn") && Told("spore_spawn_unhurt"));
        Event(0xF);
        Frame(8);
        check("a secret", Told("animals"));
        Ram.samus_pose = 0x84;
        Frame(8);
        check("a wall jump", Told("wall_jump"));

        // The end
        Ram.game_time_hours = 2; Ram.game_time_minutes = 10;
        Frame(38);
        check("the end, by its time and what was found", Told("escape") && Told("ending_10h") && Told("ending_3h") && !Told("ending_90m") && Told("ending_20") && !Told("ending_100"));
        book.Save();

        // Another day, another save of the same profile
        Boss(3, 1);
        Open();
        Frame(5); Frame(6); Frame(7);
        check("what a save had done: told as such, and not again", Told("phantoon", true) && !Told("phantoon_unhurt", true) && told.All(t => t.FromSave) && !told.Any(t => t.Id == "kraid"));
        check("kept in the profile", new AchievementBook(folder, false).Has("animals") && new AchievementBook(folder, false).When("kraid")?.Date == DateTime.Now.Date);

        // All there is
        new Span<byte>(Ram.boss_bits_for_area, 8).Fill(0);
        Frame(5); Frame(8);
        Boss(4, 2); Frame(8);   // Botwoon, before the Gravity Suit
        for (int i = 0; i < 8; i++) Boss(i, 7);
        for (int i = 0; i < 24; i++) Event(i);
        Ram.collected_items = 0xF32F; Ram.collected_beams = 0x100F;
        Ram.samus_max_health = 1499; Ram.samus_max_reserve_health = 400; Ram.samus_max_missiles = 230; Ram.samus_max_super_missiles = Ram.samus_max_power_bombs = 50;
        Frame(8);
        Ram.samus_pose = 0xC9; Frame(8);
        Ram.samus_pose = 0xD3; Frame(8);
        Ram.area_index = 3; Frame(8);
        Ram.area_index = 4; Frame(8);
        Frame(20);
        Ram.game_time_hours = 1; Ram.game_time_minutes = 5;
        Frame(38);
        string[] missing = [.. all.Where(a => !book.Has(a.Id)).Select(a => a.Id)];
        check($"all can be earned{(missing.Length > 0 ? " but " + string.Join(", ", missing) : "")}", missing.Length == 0);

        int before = book.Earned;
        check("a mod's: a count, then earned, once", !book.Reached("MyMod.ten", 10, 4) && !book.Reached("MyMod.ten", 10, 2) && book.Best("MyMod.ten", 10) == 4 && book.Reached("MyMod.ten", 10, 12) && !book.Reached("MyMod.ten", 10, 12));
        book.Save();
        check("kept beside Norforge's own, not counted with them", new AchievementBook(folder, false) is var again && again.Has("MyMod.ten") && again.Earned == before);

        string file = Path.Combine(folder, AchievementBook.FileName);
        File.WriteAllText(file, "{ damaged");
        check("a damaged file: put aside, not lost", new AchievementBook(folder, true).Earned == 0 && Directory.GetFiles(folder, "*.bad").Length == 1);
    }
}
