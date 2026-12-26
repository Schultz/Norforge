using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The queues of music and sound effects (bank 80).</summary>
public static unsafe class Sound
{
    private const uint MusicPointers = 0x8fe7e1;

    public static void HandleMusicQueue()  // 0x808F0C
    {
        bool now = music_timer-- == 1;
        if (!Sign16(music_timer))
        {
            if (!now)
                return;
            if (Sign16(music_entry))
            {
                music_data_index = (byte)music_entry;
                cur_music_track = 0xff;
                byte* p = RomPtr(MusicPointers) + (byte)music_entry;
                Machine.UploadToApu((uint)(p[2] << 16 | Word(p)));
                cur_music_track = 0;
                NextEntry();
                return;
            }
            music_track_index = (ushort)(music_entry & 0x7F);
            Machine.WriteApu(0, (byte)(music_entry & 0x7F));
            cur_music_track = (byte)(music_entry & 0x7F);
            NextEntry();
        }
        if (music_queue_read_pos == music_queue_write_pos)
            music_timer = 0;
        else
        {
            music_entry = music_queue_track[music_queue_read_pos >> 1];
            music_timer = music_queue_delay[music_queue_read_pos >> 1];
        }

        static void NextEntry()
        {
            int at = music_queue_read_pos;
            music_queue_track[at >> 1] = 0;
            music_queue_delay[at >> 1] = 0;
            music_queue_read_pos = (ushort)(at + 2 & 0xE);
            sound_handler_downtime = 8;
        }
    }

    /// <summary>A track, or from 0xff00 a block of music for the sound chip.</summary>
    public static void QueueMusic_Delayed8(ushort entry)  // 0x808FC1
    {
        if (game_state >= 40 || (music_queue_write_pos + 2 & 0xE) == music_queue_read_pos)
            return;
        int at = music_queue_write_pos >> 1;
        music_queue_track[at] = entry;
        music_queue_delay[at] = 8;
        music_queue_write_pos = (ushort)(music_queue_write_pos + 2 & 0xE);
    }

    /// <param name="delay">Frames before it, at least 8.</param>
    public static void QueueMusic(ushort entry, int delay)  // 0x808FF7
    {
        if (game_state >= 40)
            return;
        int at = music_queue_write_pos >> 1;
        music_queue_track[at] = entry;
        music_queue_delay[at] = (ushort)Math.Max(delay, 8);
        music_queue_write_pos = (ushort)(music_queue_write_pos + 2 & 0xE);
    }

    public static bool HasQueuedMusic => new Span<ushort>(music_queue_delay, 8).ContainsAnyExcept((ushort)0);  // 0x808EF4

    public static void QueueSfx1_Max6(byte sound) => QueueSfx(0, sfx1_queue, sound, 6);  // 0x809049
    public static void QueueSfx2_Max6(byte sound) => QueueSfx(1, sfx2_queue, sound, 6);  // 0x8090CB
    public static void QueueSfx3_Max6(byte sound) => QueueSfx(2, sfx3_queue, sound, 6);  // 0x80914D

    /// <param name="channel">Of the three that play sounds side by side.</param>
    private static void QueueSfx(int channel, byte* queue, byte sound, byte max)  // 0x809051, 0x8090D3, 0x809155
    {
        sfx_max_queued[channel] = max;
        if ((sfx_writepos[channel] - sfx_readpos[channel] & 0xF) >= max)
            return;
        if (debug_disable_sounds != 0 || game_state >= 40 || Sign16(power_bomb_explosion_status))
            return;
        int at = sfx_writepos[channel], next = at + 1 < 0x10 ? at + 1 : 0;
        if (next == sfx_readpos[channel])
        {
            // Full: the last one goes if this one matters more
            if (sound < queue[at])
                queue[at] = sound;
        }
        else
        {
            queue[at] = sound;
            sfx_writepos[channel] = (byte)next;
            queue[next] = 0;
        }
    }
}
