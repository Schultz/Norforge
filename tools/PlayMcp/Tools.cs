using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using Norforge;
using Norforge.Api;
using Norforge.Snes;
using Norforge.SuperMetroid;

namespace PlayMcp;

/// <summary>What the AI can do.</summary>
internal sealed class Tools
{
    public const string Instructions = """
        Plays Norforge (Super Metroid in C#), frame by frame: 60 frames are a second, and the game waits between two calls. No window, no
        sound output; the player's own saves are never touched. start, then press: the answer has the picture and what is known of Samus.
        Buttons in the game: a jumps, b runs (held), x shoots, y goes back to the beam, l and r aim down and up, select chooses the weapon, start is the map. The names jump,
        run, shoot, cancel work too. Hold a button for 8 frames or more: the pause screen takes no shorter press. keep a moment before something hard, and go_back to it. For a fault: save_run writes the buttons since power on, play_run plays them again.
        """;

    private readonly Session _game;
    public Tool[] All { get; }
    public string Folder => _game.Folder;
    public string Sum => _game.Sum;

    public Tools(Session game)
    {
        _game = game;
        Argument hd = new("hd", "boolean", "Four times as large, with smooth edges, as the game's HD");
        Argument view = new("view", "string", "console: 256 x 224, as the original; wide: the room goes on beside it, 16:9", false, ["console", "wide"]);
        All =
        [
            new("start", "Turns the power on. The title needs some 200 frames before it takes start.", false,
                [new("save", "string", "A .srm to begin with (8 KB): it is read, never written"), new("keep_save", "boolean", "What was saved in this game is there again: off and on, as a player does"), view with { Help = view.Help + ". For all that follows: enemies wake as far as is seen" }], Start),
            new("press", "Holds buttons for some frames. Answers with the last picture, or several on one sheet.", false,
                [
                    new("buttons", "string", "Parts one after the other, each with its frames: \"right*60, right+jump*20, none*30\". The last can be cut short by until", true),
                    new("until", "string", "Stops early when: room (another room, playable), hit (energy lost), item (a message is shown), step (the game goes to another of its steps: title, menu, playing, door, paused...)", false, ["room", "hit", "item", "step"]),
                    new("pictures", "integer", "How many, evenly over the time, on one sheet: 1 to 12. 0: only the words"),
                ], Press),
            new("look", "The present picture again, also in the other view or in HD.", true, [view, hd, new("write", "boolean", "Also as a PNG file")], Look),
            new("state", "Samus, her energy and items, the room, its doors and enemies, with a map of the blocks around her.", true, [], _ => Protocol.Text(Describe(true))),
            new("keep", "Keeps this moment, all of it, until the server ends.", false, [new("name", "string", "", true)], a =>
            {
                _game.Keep(Text(a, "name")!);
                return Protocol.Text($"Kept. There is: {string.Join(", ", _game.Kept)}");
            }),
            new("go_back", "Goes back to a moment that was kept.", false, [new("name", "string", "", true)], a =>
            {
                _game.GoBack(Text(a, "name")!);
                return Shown(_game.Picture(false));
            }),
            new("change", "Changes what Samus has, or where she is, to try something: not what a player can do.", false,
                [
                    new("energy", "integer", "Its most too, if that is less"), new("missiles", "integer", "The most too"), new("supers", "integer", ""), new("power_bombs", "integer", ""),
                    new("items", "string", $"All she has, by name, or all, or none: {string.Join(", ", Enum.GetNames<Items>().Skip(1))}"),
                    new("beams", "string", $"The same: {string.Join(", ", Enum.GetNames<Beams>().Skip(1))}. Not Spazer with Plasma"),
                    new("x", "integer", "In the room, in pixels"), new("y", "integer", ""),
                    new("station", "string", "Loads the game at a save station, as a saved game does: area.number, such as Crateria.0 (the ship), Brinstar.0. What she has stays"),
                    new("door", "string", "Through a door of the game: its number in bank 83, such as 8916. Some backgrounds are only right after the door that the game has there"),
                ], Change),
            new("memory", "Reads the console's memory, or writes a value there.", false,
                [new("address", "string", "Hexadecimal, 0 to 1FFFF, or 7E0000 and more", true), new("count", "integer", "Bytes to read, 16 if not said"), new("value", "string", "Hexadecimal, two bytes or one by its number of digits: written")], ReadOrWrite),
            new("sound", "How loud each of the last seconds was, and a WAV of them.", true, [new("seconds", "integer", "1 to 240; 10 if not said")], a =>
            {
                int seconds = Math.Clamp(Number(a, "seconds") ?? 10, 1, 240);
                var (loud, clipped) = _game.Heard(seconds);
                return Protocol.Text($"Loudness of each second, 0 to 100: {string.Join(' ', loud)}\nSamples at the limit: {clipped}\n{_game.WriteSound(seconds)}");
            }),
            new("save_run", "Writes the buttons since power on, and the save it began with, to play them again: the same happens each time. The game itself shows its end, with lights and HD: Norforge --run file.run --shot picture.png", false, [new("name", "string", "Letters and digits", true)], SaveRun),
            new("play_run", "Turns the power on and plays such a file, or the one in a report that a player made (F8 in the game): its about.txt says with which mods; here there are none.", false, [new("name", "string", "Of one that save_run wrote"), new("report", "string", "Or the whole path of a report's .zip"), new("frames", "integer", "Only the first ones")], PlayRun),
        ];
    }

    private JsonArray Start(JsonObject a)
    {
        byte[]? save = Flag(a, "keep_save") ? _game.SaveMemory : null;
        if (Text(a, "save") is { } file)
        {
            save = File.Exists(file) ? File.ReadAllBytes(file) : throw new Refusal($"There is no {file}");
            if (save.Length != 0x2000)
                throw new Refusal("A save has 8192 bytes");
        }
        _game.PowerOn(save);
        _game.SetView(Text(a, "view") == "wide");
        return Protocol.Text("The power is on: 0 frames.");
    }

    // ---- Buttons

    private static readonly Dictionary<string, int> s_buttons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["b"] = 1, ["jump"] = 0x100, ["y"] = 2, ["cancel"] = 2, ["select"] = 4, ["start"] = 8, ["up"] = 0x10, ["down"] = 0x20, ["left"] = 0x40, ["right"] = 0x80,
        ["a"] = 0x100, ["run"] = 1, ["x"] = 0x200, ["shoot"] = 0x200, ["l"] = 0x400, ["r"] = 0x800, ["none"] = 0,
    };

    private static List<(int Buttons, int Frames)> Parts(string text)
    {
        var parts = new List<(int, int)>();
        foreach (string part in text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            string[] two = part.Split('*', StringSplitOptions.TrimEntries);
            if (two.Length > 2 || !int.TryParse(two.Length == 2 ? two[1] : "1", NumberStyles.None, CultureInfo.InvariantCulture, out int frames) || frames is < 1 or > 36000)
                throw new Refusal($"\"{part}\" is not buttons*frames");
            int buttons = 0;
            foreach (string name in two[0].Split('+', StringSplitOptions.TrimEntries))
                buttons |= s_buttons.TryGetValue(name, out int button) ? button : throw new Refusal($"There is no button {name}: {string.Join(", ", s_buttons.Keys)}");
            parts.Add((buttons, frames));
        }
        return parts.Count == 0 ? throw new Refusal("No buttons: none*60 waits") : parts.Sum(p => p.Item2) > 36000 ? throw new Refusal("Ten minutes at most in one call") : parts;
    }

    private JsonArray Press(JsonObject a)
    {
        var parts = Parts(Text(a, "buttons")!);
        int pictures = Number(a, "pictures") ?? 1, all = parts.Sum(p => p.Frames), done = 0;
        if (pictures is < 0 or > 12)
            throw new Refusal("pictures: 0 to 12");
        string? until = Text(a, "until");
        int room = Game.Room.Id, energy = Game.Samus.Health, message = Ram.message_box_index;
        GameStep step = Game.Step;
        bool left = false;
        string why = "";
        var seen = new List<(uint[] Pixels, int Width, string Name)>();
        foreach (var (buttons, frames) in parts)
            for (int i = 0; i < frames && why.Length == 0; i++)
            {
                _game.RunFrame(buttons);
                done++;
                left |= Game.Step == GameStep.Door || Game.Room.Id != room;
                // Dead: whatever was asked for, the rest of the buttons are not for that
                if (Game.Step == GameStep.Dying && step != GameStep.Dying)
                    why = "Samus dies";
                else if (until == "room" && left && Game.Step == GameStep.Playing && Ram.game_state == 8)
                    why = "another room";
                else if (until == "hit" && Game.Samus.Health < energy)
                    why = "hit";
                else if (until == "item" && Ram.message_box_index != 0 && Ram.message_box_index != message)
                    why = "a message";
                else if (until == "step" && Game.Step != step)
                    why = $"from {step} to {Game.Step}";
                energy = Game.Samus.Health;
                if (pictures > 1 && (why.Length > 0 || done * pictures / all > seen.Count))
                {
                    var (pixels, width) = _game.Picture(false);
                    seen.Add((pixels, width, $"{_game.Frame}"));
                }
            }
        string words = $"{done} of {all} frames{(why.Length > 0 ? $", stopped: {why}" : until != null ? ", all of them: it did not happen" : "")}.\n{Describe(false)}";
        if (pictures == 0)
            return Protocol.Text(words);
        if (pictures == 1)
            return Shown(_game.Picture(false), words);
        return Shown(Sheet(seen), $"{words}\nPictures, by rows, at frames {string.Join(' ', seen.Select(s => s.Name))}");
    }

    private static (uint[], int) Sheet(List<(uint[] Pixels, int Width, string Name)> seen)
    {
        const int Gap = 4;
        int across = seen.Count <= 2 ? seen.Count : seen.Count <= 6 ? 3 : 4, down = (seen.Count + across - 1) / across, one = seen[0].Width + Gap;
        var all = new uint[one * across * (Ppu.Height + Gap) * down];
        Array.Fill(all, 0xff606060);
        for (int i = 0; i < seen.Count; i++)
            for (int y = 0; y < Ppu.Height; y++)
                seen[i].Pixels.AsSpan(y * seen[i].Width, seen[i].Width).CopyTo(all.AsSpan((i / across * (Ppu.Height + Gap) + y) * one * across + i % across * one));
        return (all, one * across);
    }

    private JsonArray Look(JsonObject a)
    {
        var picture = _game.Picture(Text(a, "view") is { } view ? view == "wide" : View.Width > 256, Flag(a, "hd"));
        string words = Describe(false);
        if (Flag(a, "write"))
            words += "\n" + _game.WritePicture(Png.Pack(picture.Pixels, picture.Width), $"picture-{_game.Frame}.png");
        return Shown(picture, words);
    }

    private static JsonArray Shown((uint[] Pixels, int Width) picture, string? words = null)
    {
        JsonArray all = words == null ? [] : Protocol.Text(words);
        all.Add((JsonNode)Protocol.Picture(Png.Pack(picture.Pixels, picture.Width)));
        return all;
    }

    // ---- Words

    private string Describe(bool more)
    {
        var text = new StringBuilder();
        text.Append(CultureInfo.InvariantCulture, $"Frame {_game.Frame}, {Game.Step} (game state {Ram.game_state})");
        if (Game.MessageShown)
            text.Append(", a message is shown: a button closes it");
        if (!Game.InRoom)
            return text.ToString();
        Samus samus = Game.Samus;
        Room room = Game.Room;
        text.Append($"\nRoom {room.Id:X4} in {room.Area}, {room.WidthInBlocks} x {room.HeightInBlocks} blocks{(room.Effect == RoomEffect.None ? "" : $", {room.Effect}")}{(room.LiquidY is { } y ? $" from y {y}" : "")}");
        text.Append($"\nSamus at {samus.X}, {samus.Y} (block {samus.X / 16}, {samus.Y / 16}), faces {(samus.FacesLeft ? "left" : "right")}{(samus.InBall ? ", in a ball" : "")}, movement {Ram.samus_movement_type}, "
            + $"energy {samus.Health}/{samus.MaxHealth}{(Ram.samus_max_reserve_health > 0 ? $" + {samus.Reserve}/{Ram.samus_max_reserve_health}" : "")}, "
            + $"missiles {samus.Missiles}/{samus.MaxMissiles}, supers {samus.SuperMissiles}/{samus.MaxSuperMissiles}, power bombs {samus.PowerBombs}/{samus.MaxPowerBombs}, chosen {Ram.hud_item_index}");
        if (Ram.timer_status != 0)
            text.Append(", a countdown runs");
        if (!more)
            return text.ToString();
        text.Append($"\nHas {samus.Items}; on: {samus.Equipped}; beams {samus.Beams}, on: {samus.EquippedBeams}");
        text.Append($"\nDoors at {string.Join("; ", room.Doors.Select(d => $"{d.X}, {d.Y}{(d.Upright ? d.FacesLeft ? " (right side)" : " (left side)" : " (floor or ceiling)")}"))}");
        foreach (Enemy enemy in Game.Enemies)
            text.Append($"\n{enemy.Kind} at {enemy.X}, {enemy.Y}, health {enemy.Health}{(enemy.Invisible ? ", not seen" : "")}{(enemy.Frozen > 0 ? ", frozen" : "")}");
        return text.Append('\n').Append(Map(room, samus)).ToString();
    }

    private static string Map(Room room, Samus samus)
    {
        const string Signs = ".\\^~s??b#D^cS?GB";   // by BlockKind
        int left = samus.X / 16 - 20, top = samus.Y / 16 - 10;
        var text = new StringBuilder("# solid, \\ slope, ^ hurts, D door, c crumbles, S and s broken by shots, B and b by bombs, G grapple, ~ water or sand, @ Samus, E an enemy\n");
        var enemies = Game.Enemies.Where(e => !e.Invisible).Select(e => (e.X / 16, e.Y / 16)).ToHashSet();
        for (int row = top; row < top + 20; row++)
        {
            if (row < 0 || row >= room.HeightInBlocks)
                continue;
            text.Append($"{row,4} ");
            for (int column = Math.Max(0, left); column < Math.Min(room.WidthInBlocks, left + 41); column++)
                text.Append(column == samus.X / 16 && Math.Abs(row * 16 + 8 - samus.Y) <= Math.Max(8, samus.HalfHeight) ? '@' : enemies.Contains((column, row)) ? 'E' : Signs[(int)room.BlockAt(column, row)]);
            text.Append('\n');
        }
        return text.Append($"The first column is block {Math.Max(0, left)}").ToString();
    }

    // ---- What a player cannot do

    private unsafe JsonArray Change(JsonObject a)
    {
        if (Ram.game_state != 8)
            throw new Refusal("Only while Samus is played");
        Samus samus = Game.Samus;
        // (by the memory: with the mods' own words it would be a mod that changes the game)
        void Most(string name, int now, int most, int limit)
        {
            if (Number(a, name) is not { } value)
                return;
            value = Math.Clamp(value, 0, limit);
            _game.Poke(most, Math.Max(value, _game.Word(most)));
            _game.Poke(now, value);
        }
        Most("energy", 0x9C2, 0x9C4, 1499);
        Most("missiles", 0x9C6, 0x9C8, 230);
        Most("supers", 0x9CA, 0x9CC, 50);
        Most("power_bombs", 0x9CE, 0x9D0, 50);
        if (Text(a, "items") is { } items)
        {
            int some = Named<Items>(items);
            _game.Poke(0x9A2, some);
            _game.Poke(0x9A4, some);
        }
        if (Text(a, "beams") is { } beams)
        {
            int some = Named<Beams>(beams);
            if (beams.Trim().Equals("all", StringComparison.OrdinalIgnoreCase))
                some &= ~(int)Beams.Spazer;
            if ((some & 0xC) == 0xC)
                throw new Refusal("Spazer and Plasma together break the game's drawing");
            _game.Poke(0x9A6, some);
            _game.Poke(0x9A8, some);
        }
        if (Number(a, "x") != null || Number(a, "y") != null)
        {
            int x = Math.Clamp(Number(a, "x") ?? samus.X, 16, Game.Room.WidthInBlocks * 16 - 16), y = Math.Clamp(Number(a, "y") ?? samus.Y, 16, Game.Room.HeightInBlocks * 16 - 16);
            Place(x, y);
        }
        if (Text(a, "station") is { } station)
        {
            if (station.Split('.') is not [var name, var which] || !Enum.TryParse(name, true, out Area area) || area > Area.Tourian || !int.TryParse(which, NumberStyles.None, CultureInfo.InvariantCulture, out int number) || number > 7)
                throw new Refusal("A station is an area and a number, 0 to 7: Crateria.0");
            _game.Poke(0x79F, (int)area);
            _game.Poke(0x78B, number);
            _game.Poke(0xD914, 5);   // the game goes on in Zebes
            _game.Poke(0x998, 6);
            Settle();
        }
        else if (Text(a, "door") is { } door)
        {
            int number = Hexadecimal(door);
            if (number is < 0x88FE or >= 0xABF0)
                throw new Refusal("The doors are from 88FE to ABEF");
            _game.Poke(0x78D, number);
            _game.Poke(0x99C, 0xE17D);   // as an elevator's: with no door to close behind her
            _game.Poke(0xE16, 0);
            _game.Poke(0x998, 9);
            Settle();
            // The game puts her where she went out of the room before; the doors to the side are in the middle of a screen's height
            DoorDef* way = (DoorDef*)Rtl.RomPtr(0x83, (ushort)number);
            if ((way->door_orientation & 3) < 2)
            {
                Place(way->x_pos_in_room * 256 + ((way->door_orientation & 1) == 0 ? 48 : 208), way->y_pos_in_room * 256 + 136);
                _game.RunFrame(0);
            }
        }
        else
            _game.RunFrame(0);
        return Shown(_game.Picture(false), Describe(false));
    }

    private void Place(int x, int y)
    {
        _game.Poke(0xAF6, x);
        _game.Poke(0xAFA, y);
        _game.Poke(0xB10, x);   // where she was: the camera goes by it
        _game.Poke(0xB14, y);
    }

    private void Settle()
    {
        for (int i = 0; i < 1500 && (i < 5 || Ram.game_state != 8); i++)
            _game.RunFrame(0);
    }

    private static int Named<T>(string text) where T : struct, Enum
    {
        text = text.Trim();
        if (text.Equals("none", StringComparison.OrdinalIgnoreCase))
            return 0;
        if (text.Equals("all", StringComparison.OrdinalIgnoreCase))
            return Enum.GetValues<T>().Aggregate(0, (sum, one) => sum | Convert.ToInt32(one, CultureInfo.InvariantCulture));
        return text.Split(',', '+').Aggregate(0, (sum, name) => sum | (Enum.TryParse(name.Trim(), true, out T one) && Enum.IsDefined(one)
            ? Convert.ToInt32(one, CultureInfo.InvariantCulture) : throw new Refusal($"There is no {name.Trim()}: {string.Join(", ", Enum.GetNames<T>())}")));
    }

    private JsonArray ReadOrWrite(JsonObject a)
    {
        int address = Hexadecimal(Text(a, "address")!);
        address = address >= 0x7E0000 ? address - 0x7E0000 : address;
        if (address is < 0 or >= 0x1FFFF)
            throw new Refusal("The memory is from 0 to 1FFFF");
        if (Text(a, "value") is { } value)
        {
            int bytes = value.Trim().Length <= 2 ? 1 : 2;
            _game.Poke(address, Hexadecimal(value) & 0xffff, bytes);
            return Protocol.Text($"{address:X5} is now {Hexadecimal(value) & 0xffff:X}");
        }
        int count = Math.Clamp(Number(a, "count") ?? 16, 1, Math.Min(1024, 0x20000 - address));
        var text = new StringBuilder();
        for (int i = 0; i < count; i += 16)
            text.Append($"{address + i:X5}: {string.Join(' ', _game.Memory.Slice(address + i, Math.Min(16, count - i)).ToArray().Select(b => b.ToString("X2", CultureInfo.InvariantCulture)))}\n");
        return Protocol.Text(text.ToString());
    }

    // ---- A run: a line for each time that the buttons change

    private string RunFile(JsonObject a)
    {
        string name = Text(a, "name")!;
        return name.Length is > 0 and < 60 && name.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') ? Path.Combine(_game.Folder, name + ".run") : throw new Refusal("A name has letters, digits, - and _");
    }

    private JsonArray SaveRun(JsonObject a)
    {
        string file = RunFile(a);
        var text = new StringBuilder(_game.Wide ? "wide\n" : "");
        for (int i = 0, from = 0; i < _game.Pressed.Count; i++)
            if (i + 1 == _game.Pressed.Count || _game.Pressed[i + 1] != _game.Pressed[i])
            {
                text.Append(CultureInfo.InvariantCulture, $"{_game.Pressed[i]:X3} {i + 1 - from}\n");
                from = i + 1;
            }
        Directory.CreateDirectory(_game.Folder);
        File.WriteAllText(file, text.ToString());
        string save = Path.ChangeExtension(file, ".srm");
        if (_game.Began != null)
            File.WriteAllBytes(save, _game.Began);
        else
            File.Delete(save);
        return Protocol.Text($"{file}: {_game.Pressed.Count} frames{(_game.Altered ? ". It will not lead here: something was changed by hand" : "")}");
    }

    private JsonArray PlayRun(JsonObject a)
    {
        string file = Text(a, "report") is { } report ? Path.GetFullPath(report) : Text(a, "name") != null ? RunFile(a) : throw new Refusal("Give a name, or a report");
        if (!File.Exists(file))
            throw new Refusal($"There is no {file}");
        RecordedRun run;
        try
        {
            run = RecordedRun.Read(file);
        }
        catch (InvalidDataException e)
        {
            throw new Refusal(e.Message);
        }
        if (!run.IsFor(Rtl.Assets!))
            throw new Refusal(run.Patched == null ? "It is of the original game, and this one has a patch: start this program with the original's data" : "It is of a game with a patch (its about.txt has the name): start this program with the data of a profile that has it, Patch/supermetroid_assets.dat in its folder");
        int most = Number(a, "frames") ?? int.MaxValue;
        _game.PowerOn(run.Save);
        _game.Play(run, most);
        string end = run.End == null || _game.Frame < run.Frames ? "" : _game.Sum == run.End ? "\nIt ended as when it was made." : "\nIt did not end as when it was made: another version, or a mod that changes the game.";
        return Shown(_game.Picture(false), Describe(false) + end);
    }

    private static string? Text(JsonObject a, string name) => (string?)a[name];
    private static int? Number(JsonObject a, string name) => (int?)a[name];
    private static bool Flag(JsonObject a, string name) => (bool?)a[name] ?? false;
    private static int Hexadecimal(string text) => int.TryParse(text.Trim().TrimStart('$'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int value) ? value : throw new Refusal($"{text} is not a hexadecimal number");
}
