using System.Runtime.InteropServices;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The three saves (banks 80 and 81).</summary>
public static unsafe class SaveFile
{
    private static ushort* OffsetToSaveSlot => (ushort*)RomPtr(0x81812b);
    private static byte* PackedBytesPerArea_Count => RomPtr(0x818131);
    private static ushort* PackedBytesPerArea_PackedOffs => (ushort*)RomPtr(0x818138);
    private static ushort* PackedBytesPerArea_UnpackedOffs => (ushort*)RomPtr(0x8182d6);

    /// <summary>With no save at all, marks the memory as new; a game completed on it has four sets of demos.</summary>
    public static void VerifySRAM()  // 0x808261
    {
        num_demo_sets = 3;
        var mark = new Span<byte>(g_sram + 0x1fe0, 12);
        if (LoadFromSram(0) && LoadFromSram(1) && LoadFromSram(2))
        {
            "madadameyohn"u8.CopyTo(mark);
            Machine.WriteSaveFile();
        }
        else if (mark.SequenceEqual("supermetroid"u8))
            num_demo_sets = 4;
    }

    /// <summary>True: the slot has no good save, and is cleared.</summary>
    public static bool LoadFromSram(int slot)  // 0x818085
    {
        slot &= 3;
        ushort* saved = (ushort*)(g_sram + OffsetToSaveSlot[slot]);
        int words = SavedBytes / 2;
        ushort sum = 0;
        for (int i = 0; i < words; i++)
        {
            player_data_saved[i] = saved[i];
            sum += saved[i];
        }
        ushort inverted = (ushort)~sum;
        if (sum == kSramChecksum[slot] && inverted == kSramChecksumInverted[slot]
            || sum == kSramChecksumUpper[slot] && inverted == kSramChecksumInvertedUpper[slot])
        {
            // What Samus carries, her energy, the settings: 96 bytes from equipped_items on
            new Span<ushort>(player_data_saved, 48).CopyTo(MemoryMarshal.CreateSpan(ref equipped_items, 48));
            UnpackMapFromSave();
            if (SharedCode.Has(HackRule.WholeMapSaved))
                LoadRestOfMap(slot);
            load_station_index = sram_save_station_index;
            area_index = sram_area_index;
            return false;
        }
        new Span<ushort>(saved, words).Clear();
        load_station_index = 0;
        area_index = 0;
        return true;
    }

    public static void SaveToSram(int slot)  // 0x818000
    {
        slot &= 3;
        MemoryMarshal.CreateSpan(ref equipped_items, 48).CopyTo(new Span<ushort>(player_data_saved, 48));
        new Span<byte>(map_tiles_explored, 256).CopyTo(new Span<byte>((byte*)explored_map_tiles_saved + area_index * 256, 256));
        PackMapToSave();
        sram_save_station_index = load_station_index;
        sram_area_index = area_index;
        ushort* saved = (ushort*)(g_sram + OffsetToSaveSlot[slot]);
        ushort sum = 0;
        for (int i = 0; i < SavedBytes / 2; i++)
        {
            saved[i] = player_data_saved[i];
            sum += saved[i];
        }
        kSramChecksum[slot] = kSramChecksumUpper[slot] = sum;
        kSramChecksumInverted[slot] = kSramChecksumInvertedUpper[slot] = (ushort)~sum;
        if (SharedCode.Has(HackRule.WholeMapSaved))
            SaveRestOfMap(slot);
        Machine.WriteSaveFile();
    }

    /// <summary>
    /// At the ship, once the player said yes: the file as it will be when "Save completed." closes, where the original saves. Who stops the
    /// game before that has it. The console's memory stays as it was: to the game nothing happened.
    /// </summary>
    internal static void SaveAhead()
    {
        byte[] memory = new Span<byte>(g_ram, 0x20000).ToArray(), save = new Span<byte>(g_sram, SnesConsole.SaveSize).ToArray();
        *(ushort*)used_save_stations_and_elevators |= 1;   // as GunshipTop_13
        load_station_index = 0;
        SaveToSram(selected_save_slot);
        memory.CopyTo(new Span<byte>(g_ram, memory.Length));
        save.CopyTo(new Span<byte>(g_sram, save.Length));
        WroteAhead = true;
    }

    /// <summary>The file is the save that is about to be made: that one takes its place, and what was there before both stays beside it.</summary>
    internal static bool WroteAhead { get; set; }

    public static void Copy(int from, int to)
    {
        SlotBytes(from).CopyTo(SlotBytes(to));
        foreach (nint sums in (ReadOnlySpan<nint>)[(nint)kSramChecksum, (nint)kSramChecksumInverted, (nint)kSramChecksumUpper, (nint)kSramChecksumInvertedUpper])
            ((ushort*)sums)[to] = ((ushort*)sums)[from];
        if (SharedCode.Has(HackRule.WholeMapSaved))
            RestOfMap(from).CopyTo(RestOfMap(to));
    }

    public static void Clear(int slot)
    {
        SlotBytes(slot).Clear();
        kSramChecksum[slot] = kSramChecksumInverted[slot] = 0;
        kSramChecksumUpper[slot] = kSramChecksumInvertedUpper[slot] = 0;
        if (SharedCode.Has(HackRule.WholeMapSaved))
            RestOfMap(slot).Clear();
    }

    private static int SavedBytes => (int)((byte*)plm_instruction_timer - (byte*)player_data_saved);
    private static Span<byte> SlotBytes(int slot) => new(g_sram + OffsetToSaveSlot[slot], SavedBytes);

    /// <summary>The slot of the last game, or the first.</summary>
    public static ushort LastSlot
    {
        get
        {
            ushort slot = sram_save_slot_selected;
            return slot < 3 && (slot & sram_save_slot_selected_complement) == 0 ? slot : (ushort)0;
        }
        set
        {
            sram_save_slot_selected = value;
            sram_save_slot_selected_complement = (ushort)~value;
            Machine.WriteSaveFile();
        }
    }

    /// <summary>The game as it begins.</summary>
    public static void New()  // 0x81B2CB
    {
        samus_max_health = 99;
        samus_health = 99;
        samus_max_missiles = 0;
        samus_missiles = 0;
        samus_max_super_missiles = 0;
        samus_super_missiles = 0;
        samus_max_power_bombs = 0;
        samus_power_bombs = 0;
        hud_item_index = 0;
        collected_beams = 0;
        equipped_beams = 0;
        collected_items = 0;
        equipped_items = 0;
        reserve_health_mode = 0;
        samus_max_reserve_health = 0;
        samus_reserve_health = 0;
        samus_reserve_missiles = 0;
        button_config_up = (ushort)Button.Up;
        button_config_down = (ushort)Button.Down;
        button_config_left = (ushort)Button.Left;
        button_config_right = (ushort)Button.Right;
        DefaultButtons();
        game_time_frames = 0;
        game_time_seconds = 0;
        game_time_minutes = 0;
        game_time_hours = 0;
        japanese_text_flag = 0;
        moonwalk_flag = 0;
        hud_auto_cancel_flag = 0;
        debug_flag = 1;
        UNUSED_word_7E09E8 = 1;
        Rtl.Clear(Addr32(room_chozo_bits), 64);
        Rtl.Clear(Addr32(item_bit_array), 64);
        Rtl.Clear(Addr32(opened_door_bit_array), 64);
        Rtl.Clear(Addr32(UNUSED_word_7ED8F0), 8);
        Rtl.Clear(Addr32(map_station_byte_array), 8);
        Rtl.Clear(Addr32(used_save_stations_and_elevators), 16);
        Rtl.Clear(Addr32(explored_map_tiles_saved), 1792);

        static int Addr32(void* p) => (int)((byte*)p - g_ram);
    }

    public static void DefaultButtons()
    {
        button_config_shoot_x = (ushort)Button.X;
        button_config_jump_a = (ushort)Button.A;
        button_config_run_b = (ushort)Button.B;
        button_config_itemcancel_y = (ushort)Button.Y;
        button_config_itemswitch = (ushort)Button.Select;
        button_config_aim_up_R = (ushort)Button.R;
        button_config_aim_down_L = (ushort)Button.L;
    }

    /// <summary>The area's map as the save has it.</summary>
    public static void LoadExploredMap()  // 0x80858C
    {
        ushort at = Swap16(area_index);
        for (int i = 0; i < 128; i++, at += 2)
            ((ushort*)map_tiles_explored)[i] = explored_map_tiles_saved[at >> 1];
        has_area_map = map_station_byte_array[area_index];
    }

    // In the save, the maps are packed: only the tiles that an area has

    internal static void PackMapToSave()  // 0x81834B
    {
        byte* unpacked = (byte*)explored_map_tiles_saved;
        for (int area = 0; area < 6; area++)
        {
            byte* where = RomPtr(0x81, PackedBytesPerArea_UnpackedOffs[area]);
            byte* packed = compressed_map_data + PackedBytesPerArea_PackedOffs[area];
            for (int i = PackedBytesPerArea_Count[area]; i > 0; i--)
                *packed++ = unpacked[area * 256 + *where++];
        }
    }

    internal static void UnpackMapFromSave()  // 0x8182E4
    {
        for (int i = 896; i >= 0; i--)
            explored_map_tiles_saved[i] = 0;
        byte* unpacked = (byte*)explored_map_tiles_saved;
        for (int area = 0; area < 6; area++)
        {
            byte* where = RomPtr(0x81, PackedBytesPerArea_UnpackedOffs[area]);
            byte* packed = compressed_map_data + PackedBytesPerArea_PackedOffs[area];
            for (int i = PackedBytesPerArea_Count[area]; i > 0; i--)
                unpacked[area * 256 + *where++] = *packed++;
        }
    }

    // Hacks with other maps save all of them, in a way of their own. Here the save stays as the original's, for when the patch is taken off: the
    // tiles that its lists have not are behind the three saves, where the original has nothing. Their sum, how long they are, and then what is
    // not zero; a 0 and how many, for the rest: most of a map is not seen, or is no room. All of a map fits, but for one that is all noise.

    private const int AllTiles = 7 * 256, RestAt = 0x1324, RestSize = (0x1FE0 - RestAt) / 3, RestHead = 4;

    private static Span<byte> RestOfMap(int slot) => new(g_sram + RestAt + slot * RestSize, RestSize);

    private static List<int> TilesNotPacked()
    {
        bool[] packed = new bool[AllTiles];
        for (int area = 0; area < 6; area++)
        {
            byte* where = RomPtr(0x81, PackedBytesPerArea_UnpackedOffs[area]);
            for (int i = PackedBytesPerArea_Count[area]; i > 0; i--)
                packed[area * 256 + *where++] = true;
        }
        return [.. Enumerable.Range(0, AllTiles).Where(i => !packed[i])];
    }

    private static void SaveRestOfMap(int slot)
    {
        Span<byte> to = RestOfMap(slot);
        byte* map = (byte*)explored_map_tiles_saved;
        List<int> tiles = TilesNotPacked();
        to.Clear();
        int at = RestHead;
        for (int i = 0; i < tiles.Count && at < to.Length - 1;)
        {
            if (map[tiles[i]] != 0)
            {
                to[at++] = map[tiles[i++]];
                continue;
            }
            int zeros = 1;
            while (zeros < 255 && i + zeros < tiles.Count && map[tiles[i + zeros]] == 0)
                zeros++;
            to[at++] = 0;
            to[at++] = (byte)zeros;
            i += zeros;
        }
        MemoryMarshal.Write(to[2..], (ushort)at);
        MemoryMarshal.Write(to, SumOfRest(to));
    }

    private static void LoadRestOfMap(int slot)
    {
        Span<byte> from = RestOfMap(slot);
        int end = MemoryMarshal.Read<ushort>(from[2..]);
        if (end < RestHead || end > from.Length || MemoryMarshal.Read<ushort>(from) != SumOfRest(from))
            return;
        byte* map = (byte*)explored_map_tiles_saved;
        List<int> tiles = TilesNotPacked();
        for (int at = RestHead, i = 0; at < end && i < tiles.Count;)
            if (from[at] != 0)
                map[tiles[i++]] = from[at++];
            else
            {
                i += from[at + 1];   // they are zeros now
                at += 2;
            }
    }

    private static ushort SumOfRest(ReadOnlySpan<byte> rest)
    {
        ushort sum = 1;
        for (int i = 2; i < rest.Length; i++)
            sum = (ushort)(sum * 31 + rest[i]);
        return sum;
    }
}
