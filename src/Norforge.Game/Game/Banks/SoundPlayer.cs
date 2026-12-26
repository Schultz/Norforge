// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class SoundPlayer
{
    private static readonly ConstTable<byte> kEffectByteLength = Table<byte>([
        1, 1, 2, 3, 0, 1, 2, 1, 2, 1, 1, 3, 0, 1, 2, 3, 1, 3, 3, 0, 1, 3, 0, 3, 3, 3, 1, 2, 0, 0, 0,
    ]);
    private static readonly ConstTable<ushort> kSfx1InstrListPtrs = Table<ushort>([
        0x2b71, 0x2baf, 0x2bb7, 0x2bc4, 0x2bd1, 0x2bfc, 0x2c2f, 0x2c37, 0x2cff, 0x2d12, 0x2d1a, 0x2d27, 0x2d4b,
        0x2d5d, 0x2d5f, 0x2d76, 0x2d95, 0x2d97, 0x2d99, 0x2da6, 0x2da8, 0x2daa, 0x2dac, 0x2dc8, 0x2de7, 0x2dfe,
        0x2e00, 0x2e17, 0x2e19, 0x2e1b, 0x2e1d, 0x2e34, 0x2e36, 0x2e38, 0x2e3a, 0x2e68, 0x2eaf, 0x2ed0, 0x2ef6,
        0x2f2c, 0x2f37, 0x2f3f, 0x2f47, 0x2f4a, 0x2f4d, 0x2f50, 0x2fb0, 0x2fb8, 0x2fc3, 0x2fdd, 0x2fe5, 0x3040,
        0x3048, 0x3055, 0x305d, 0x3065, 0x3070, 0x3078, 0x307b, 0x308b, 0x309b, 0x30a8, 0x30d6, 0x30e1, 0x312a,
        0x313f,
    ]);
    private static readonly ConstTable<byte> kSfx1Conf = Table<byte>([
        5, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0,
        0, 2, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 2, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 2, 2,
    ]);
    private static readonly ConstTable<ushort> kSfx2InstrListPtrs = Table<ushort>([
        0x3ab1, 0x3ac3, 0x3ad5, 0x3af1, 0x3af3, 0x3af5, 0x3b0c, 0x3b28, 0x3b2a, 0x3b3a, 0x3b42, 0x3b5e, 0x3b73,
        0x3b85, 0x3b92, 0x3ba9, 0x3bb4, 0x3bc1, 0x3be7, 0x3c08, 0x3c33, 0x3c3b, 0x3c43, 0x3c56, 0x3c90, 0x3cff,
        0x3d46, 0x3d4e, 0x3d65, 0x3d81, 0x3d9b, 0x3da8, 0x3dbf, 0x3dd6, 0x3ded, 0x3e04, 0x3e20, 0x3e41, 0x3e66,
        0x3e94, 0x3eb0, 0x3ecc, 0x3ece, 0x3f03, 0x3f18, 0x3f20, 0x3f44, 0x3f5e, 0x3f75, 0x3f82, 0x3f8a, 0x3f97,
        0x3f9f, 0x401f, 0x4036, 0x4066, 0x407c, 0x407e, 0x4086, 0x4088, 0x408a, 0x408c, 0x409e, 0x40a6, 0x40b1,
        0x40b4, 0x40bc, 0x40ce, 0x40d1, 0x40de, 0x40f5, 0x410c, 0x412c, 0x4143, 0x415a, 0x4162, 0x416f, 0x41a9,
        0x41c7, 0x41d9, 0x41ee, 0x421c, 0x4224, 0x4236, 0x424d, 0x4268, 0x4288, 0x429a, 0x42af, 0x42bf, 0x42d4,
        0x42d6, 0x42fe, 0x4310, 0x4322, 0x4334, 0x433c, 0x4347, 0x4352, 0x43c1, 0x43cc, 0x43e8, 0x43fa, 0x4422,
        0x442f, 0x4441, 0x4443, 0x4446, 0x444e, 0x446f, 0x447f, 0x448f, 0x449c, 0x44a4, 0x44b9, 0x44ce, 0x44ed,
        0x4598, 0x459a, 0x4618, 0x462d, 0x4642, 0x4657, 0x466c, 0x4679, 0x4686, 0x468e,
    ]);
    private static readonly ConstTable<byte> kSfx2Conf = Table<byte>([
        1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 2, 2, 0, 1, 0, 3, 1, 0, 0, 0, 0, 0, 0,
        0, 3, 0, 0, 0, 0, 3, 1, 3, 0, 0, 0, 0, 0, 0, 1, 0, 2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0,
        0, 0, 0, 3, 0, 3, 3, 0, 0, 1, 0, 2, 0, 2, 3, 2, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 3,
        0, 0, 3, 3, 3, 3, 0, 3, 2, 2, 2, 2, 1, 1, 1, 2,
    ]);
    private static readonly ConstTable<ushort> kSfx3InstrListPtrs = Table<ushort>([
        0x4eed, 0x4ef5, 0x4f00, 0x4f4b, 0x4f5b, 0x4f6b, 0x4f73, 0x4f89, 0x4f9f, 0x4fb6, 0x4fe1, 0x4ff7, 0x4fff,
        0x500c, 0x5047, 0x50a8, 0x50c4, 0x50d1, 0x50d4, 0x50f0, 0x511a, 0x5130, 0x5142, 0x5175, 0x5178, 0x5188,
        0x518b, 0x51b9, 0x51c1, 0x51d4, 0x51f0, 0x51fd, 0x5200, 0x5208, 0x5229, 0x5231, 0x5239, 0x5241, 0x524e,
        0x5256, 0x5277, 0x5293, 0x52a5, 0x52b0, 0x52c6, 0x52f1, 0x530b,
    ]);
    private static readonly ConstTable<byte> kSfx3Conf = Table<byte>([
        0, 1, 2, 3, 3, 2, 4, 4, 2, 5, 3, 2, 2, 4, 3, 2, 2, 5, 2, 4, 4, 2, 2, 2, 4, 2, 4, 2, 2, 2, 2, 5, 5, 2, 2, 5, 2,
        2, 2, 2, 2, 2, 2, 4, 2, 4, 2,
    ]);

    public static void Dsp_Write(SpcPlayer* p, byte reg, byte value)
    {
        if (p->dsp != null)
            dsp_write(p->dsp, reg, value);
    }

    public static void Not_Implemented()
    {
    }

    public static ushort SpcDivHelper(int a, byte b)
    {
        int org_a = a;
        if ((a & 0x100) != 0)
            a = -a;
        int q = b != 0 ? (a & 0xff) / b : 0xff;
        int r = b != 0 ? (a & 0xff) % b : a & 0xff;
        int t = (q << 8) + (b != 0 ? (r << 8) / b & 0xff : 0xff);
        return (ushort)((org_a & 0x100) != 0 ? -t : t);
    }

    public static void SetupEchoParameter_EDL(SpcPlayer* p, byte a)
    {
        p->echo_parameter_EDL = a;
        if (a != p->last_written_edl)
        {
            a = (byte)(p->last_written_edl & 0xf ^ 0xff);
            if ((p->echo_stored_time & 0x80) != 0)
                a += p->echo_stored_time;
            p->echo_stored_time = a;
            Dsp_Write(p, EON, 0);
            Dsp_Write(p, EFB, 0);
            Dsp_Write(p, EVOLR, 0);
            Dsp_Write(p, EVOLL, 0);
            Dsp_Write(p, FLG, (byte)(p->reg_FLG | 0x20));
            p->last_written_edl = p->echo_parameter_EDL;
            Dsp_Write(p, EDL, p->echo_parameter_EDL);
        }
        Dsp_Write(p, ESA, (byte)((p->echo_parameter_EDL * 8 ^ 0xff) + 0x16));
    }

    private static readonly ConstTable<byte> kVolumeTable = Table<byte>([
        0, 1, 3, 7, 13, 21, 30, 41, 52, 66, 81, 94, 103, 110, 115, 119, 122, 124, 125, 126, 127, 127,
    ]);
    public static void WriteVolumeToDsp(SpcPlayer* p, Channel* c, ushort volume)
    {
        if ((p->is_chan_on & p->cur_chan_bit) != 0)
            return;
        for (int i = 0; i < 2; i++)
        {
            int j = volume >> 8;
            byte t;
            if (j >= 21)
                t = (byte)(p->ram[j + 0x1E1D] + ((p->ram[j + 0x1E1D + 1] - p->ram[j + 0x1E1D]) * (byte)volume >> 8));
            else
                t = (byte)(kVolumeTable[j] + ((kVolumeTable[j + 1] - kVolumeTable[j]) * (byte)volume >> 8));
            t = (byte)(t * c->final_volume >> 8);
            if ((c->pan_flag_with_phase_invert << i & 0x80) != 0)
                t = (byte)-t;
            Dsp_Write(p, (byte)(V0VOLL + i + c->index * 16), t);
            volume = (ushort)(0x1400 - volume);
        }
    }

    private static readonly ConstTable<ushort> kBaseNoteFreqs = Table<ushort>([
        2143, 2270, 2405, 2548, 2700, 2860, 3030, 3211, 3402, 3604, 3818, 4045, 4286,
    ]);
    public static void WritePitchInner(SpcPlayer* p, Channel* c, ushort pitch)
    {
        byte pp = (byte)(pitch >> 8 & 0x7f);
        byte q = (byte)(pp / 12);
        byte r = (byte)(pp % 12);
        ushort t = (ushort)(kBaseNoteFreqs[r] + ((byte)(kBaseNoteFreqs[r + 1] - kBaseNoteFreqs[r]) * (byte)pitch >> 8));
        t *= 2;
        while (q != 6)
        {
            t >>= 1;
            q++;
        }
        t = (ushort)(c->instrument_pitch_base * t >> 8);
        if ((p->cur_chan_bit & p->is_chan_on) == 0)
        {
            byte reg = (byte)(c->index * 16);
            Dsp_Write(p, (byte)(reg + V0PITCHL), (byte)(t & 0xff));
            Dsp_Write(p, (byte)(reg + V0PITCHH), (byte)(t >> 8));
        }
    }

    public static void WritePitch(SpcPlayer* p, Channel* c, ushort pitch)
    {
        if (pitch >> 8 >= 0x34)
            pitch += (ushort)((pitch >> 8) - 0x34);
        else if (pitch >> 8 < 0x13)
            pitch += (ushort)((byte)(((pitch >> 8) - 0x13) * 2) - 256);
        WritePitchInner(p, c, pitch);
    }

    public static void Music_ResetChan(SpcPlayer* p)
    {
        Channel* c = &p->channel[7];
        p->cur_chan_bit = 0x80;
        do
        {
            Hi(ref c->channel_volume) = 0xff;
            c->pan_flag_with_phase_invert = 10;
            c->pan_value = 2560;
            c->instrument_id = 0;
            c->fine_tune = 0;
            c->channel_transposition = 0;
            c->pitch_envelope_num_ticks = 0;
            c->cutk = 0;
            c->vib_depth = 0;
            c->tremolo_depth = 0;
        }
        while (After((nint)(c--), p->cur_chan_bit >>= 1) != 0);
        p->master_volume_fade_ticks = 0;
        p->echo_volume_fade_ticks = 0;
        p->tempo_fade_num_ticks = 0;
        p->global_transposition = 0;
        p->block_count = 0;
        p->percussion_base_id = 0;
        Hi(ref p->master_volume) = 0xc0;
        Hi(ref p->tempo) = 0x20;
    }

    public static void Channel_SetInstrument_NoSetId(SpcPlayer* p, Channel* c, byte instrument)
    {
        if ((instrument & 0x80) != 0)
            instrument = (byte)(instrument + 54 + p->percussion_base_id);
        byte* ip = p->ram + instrument * 6 + 0x6c00;
        if ((p->is_chan_on & p->cur_chan_bit) != 0)
            return;
        byte reg = (byte)(c->index * 16);
        if ((ip[0] & 0x80) != 0)
        {
            p->reg_FLG = (byte)(p->reg_FLG & 0x20 | ip[0] & 0x1f);
            p->reg_NON |= p->cur_chan_bit;
            Dsp_Write(p, (byte)(reg + V0SRCN), 0);
        }
        else
            Dsp_Write(p, (byte)(reg + V0SRCN), ip[0]);
        Dsp_Write(p, (byte)(reg + V0ADSR1), ip[1]);
        Dsp_Write(p, (byte)(reg + V0ADSR2), ip[2]);
        Dsp_Write(p, (byte)(reg + V0GAIN), ip[3]);
        c->instrument_pitch_base = (ushort)(ip[4] << 8 | ip[5]);
    }

    public static void Channel_SetInstrument(SpcPlayer* p, Channel* c, byte instrument)
    {
        c->instrument_id = instrument;
        Channel_SetInstrument_NoSetId(p, c, instrument);
    }

    public static void ComputePitchAdd(Channel* c, byte pitch)
    {
        c->pitch_target = (byte)(pitch & 0x7f);
        c->pitch_add_per_tick = SpcDivHelper(c->pitch_target - (c->pitch >> 8), c->pitch_slide_length);
    }

    public static void PitchSlideToNote_Check(SpcPlayer* p, Channel* c)
    {
        if (c->pitch_slide_length != 0 || p->ram[c->pattern_order_ptr_for_chan] != 0xf9)
            return;
        c->pattern_order_ptr_for_chan++;
        c->pitch_slide_delay_left = p->ram[c->pattern_order_ptr_for_chan++];
        c->pitch_slide_length = p->ram[c->pattern_order_ptr_for_chan++];
        ComputePitchAdd(c, (byte)(p->ram[c->pattern_order_ptr_for_chan++] + p->global_transposition + c->channel_transposition));
    }

    private static readonly ConstTable<sbyte> kEchoFirParameters = Table<sbyte>([
        127, 0, 0, 0, 0, 0, 0, 0, 88, -65, -37, -16, -2, 7, 12, 12, 12, 33, 43, 43, 19, -2, -13, -7, 52, 51, 0, -39,
        -27, 1, -4, -21,
    ]);
    public static void HandleEffect(SpcPlayer* p, Channel* c, byte effect)
    {
        byte arg = (byte)(kEffectByteLength[effect - 0xe0] != 0 ? p->ram[c->pattern_order_ptr_for_chan++] : 0);
        switch (effect)
        {
            case 0xe0: Channel_SetInstrument(p, c, arg); break;
            case 0xe1:
                c->pan_flag_with_phase_invert = arg;
                c->pan_value = (ushort)((arg & 0x1f) << 8);
                break;
            case 0xe2:
                c->pan_num_ticks = arg;
                c->pan_target_value = p->ram[c->pattern_order_ptr_for_chan++];
                c->pan_add_per_tick = SpcDivHelper(c->pan_target_value - (c->pan_value >> 8), arg);
                break;
            case 0xe3:
                c->vibrato_delay_ticks = arg;
                c->vibrato_rate = p->ram[c->pattern_order_ptr_for_chan++];
                c->vibrato_depth_target = c->vib_depth = p->ram[c->pattern_order_ptr_for_chan++];
                c->vibrato_fade_num_ticks = 0;
                break;
            case 0xe4:
                c->vibrato_depth_target = c->vib_depth = 0;
                c->vibrato_fade_num_ticks = 0;
                break;
            case 0xe5: p->master_volume = (ushort)(arg << 8); break;
            case 0xe6:
                p->master_volume_fade_ticks = arg;
                p->master_volume_fade_target = p->ram[c->pattern_order_ptr_for_chan++];
                p->master_volume_fade_add_per_tick = SpcDivHelper(p->master_volume_fade_target - (p->master_volume >> 8), arg);
                break;
            case 0xe7: p->tempo = (ushort)(arg << 8); break;
            case 0xe8:
                p->tempo_fade_num_ticks = arg;
                p->tempo_fade_final = p->ram[c->pattern_order_ptr_for_chan++];
                p->tempo_fade_add = SpcDivHelper(p->tempo_fade_final - (p->tempo >> 8), arg);
                break;
            case 0xe9: p->global_transposition = arg; break;
            case 0xea: c->channel_transposition = arg; break;
            case 0xeb:
                c->tremolo_delay_ticks = arg;
                c->tremolo_rate = p->ram[c->pattern_order_ptr_for_chan++];
                c->tremolo_depth = p->ram[c->pattern_order_ptr_for_chan++];
                break;
            case 0xec: c->tremolo_depth = 0; break;
            case 0xed: c->channel_volume = (ushort)(arg << 8); break;
            case 0xee:
                c->volume_fade_ticks = arg;
                c->volume_fade_target = p->ram[c->pattern_order_ptr_for_chan++];
                c->volume_fade_addpertick = SpcDivHelper(c->volume_fade_target - (c->channel_volume >> 8), arg);
                break;
            case 0xef:
                c->pattern_start_ptr = (ushort)(p->ram[c->pattern_order_ptr_for_chan++] << 8 | arg);
                c->subroutine_num_loops = p->ram[c->pattern_order_ptr_for_chan++];
                c->saved_pattern_ptr = c->pattern_order_ptr_for_chan;
                c->pattern_order_ptr_for_chan = c->pattern_start_ptr;
                break;
            case 0xf0:
                c->vibrato_fade_num_ticks = arg;
                c->vibrato_fade_add_per_tick = (byte)(arg != 0 ? c->vib_depth / arg : 0xff);
                break;
            case 0xf1:
            case 0xf2:
                c->pitch_envelope_direction = (byte)(effect == 0xf1 ? 1 : 0);
                c->pitch_envelope_delay = arg;
                c->pitch_envelope_num_ticks = p->ram[c->pattern_order_ptr_for_chan++];
                c->pitch_envelope_slide_value = p->ram[c->pattern_order_ptr_for_chan++];
                break;
            case 0xf3: c->pitch_envelope_num_ticks = 0; break;
            case 0xf4: c->fine_tune = arg; break;
            case 0xf5:
                p->reg_EON = arg;
                p->echo_volume_left = (ushort)(p->ram[c->pattern_order_ptr_for_chan++] << 8);
                p->echo_volume_right = (ushort)(p->ram[c->pattern_order_ptr_for_chan++] << 8);
                p->reg_FLG &= 223;
                break;
            case 0xf6:
                p->echo_volume_left = 0;
                p->echo_volume_right = 0;
                p->reg_FLG |= 0x20;
                break;
            case 0xf7:
            {
                SetupEchoParameter_EDL(p, arg);
                p->reg_EFB = p->ram[c->pattern_order_ptr_for_chan++];
                sbyte* ep = (sbyte*)p->ram + 0x1E32 + p->ram[c->pattern_order_ptr_for_chan++] * 8;
                for (int i = 0; i < 8; i++)
                    Dsp_Write(p, (byte)(FIR0 + i * 16), (byte)*ep++);
                break;
            }
            case 0xf8:
                p->echo_volume_fade_ticks = arg;
                p->echo_volume_fade_target_left = p->ram[c->pattern_order_ptr_for_chan++];
                p->echo_volume_fade_target_right = p->ram[c->pattern_order_ptr_for_chan++];
                p->echo_volume_fade_add_left = SpcDivHelper(p->echo_volume_fade_target_left - (p->echo_volume_left >> 8), arg);
                p->echo_volume_fade_add_right = SpcDivHelper(p->echo_volume_fade_target_right - (p->echo_volume_right >> 8), arg);
                break;
            case 0xf9:
                c->pitch_slide_delay_left = arg;
                c->pitch_slide_length = p->ram[c->pattern_order_ptr_for_chan++];
                ComputePitchAdd(c, (byte)(p->ram[c->pattern_order_ptr_for_chan++] + p->global_transposition + c->channel_transposition));
                break;
            case 0xfa: p->percussion_base_id = arg; break;
            case 0xfb: c->pattern_order_ptr_for_chan++; break;
            case 0xfc: c->cutk = (byte)(arg + 1); break;
            case 0xfd:
                p->fast_forward = (byte)(arg + 1);
                p->key_OFF |= (byte)~p->is_chan_on;
                break;
            case 0xfe:
                p->fast_forward = arg;
                p->key_OFF |= (byte)~p->is_chan_on;
                break;
            default: Not_Implemented(); break;
        }
    }

    public static bool WantWriteKof(SpcPlayer* p, Channel* c)
    {
        int loops = c->subroutine_num_loops;
        int ptr = c->pattern_order_ptr_for_chan;
        for (; ; )
        {
            byte cmd = p->ram[ptr++];
            if (cmd == 0)
            {
                if (loops == 0)
                    return true;
                ptr = --loops == 0 ? c->saved_pattern_ptr : c->pattern_start_ptr;
            }
            else
            {
                while ((cmd & 0x80) == 0)
                    cmd = p->ram[ptr++];
                if (cmd == 0xc8)
                    return false;
                if (cmd == 0xef)
                    ptr = p->ram[ptr + 0] | p->ram[ptr + 1] << 8;
                else if (cmd >= 0xe0)
                    ptr += kEffectByteLength[cmd - 0xe0];
                else
                    return true;
            }
        }
    }

    public static void CalcFinalVolume(SpcPlayer* p, Channel* c, byte vol)
    {
        int t = (p->master_volume >> 8) * vol >> 8;
        t = t * c->channel_volume_master >> 8;
        t = t * (c->channel_volume >> 8) >> 8;
        c->final_volume = (byte)(t * t >> 8);
    }

    public static void CalcTremolo(SpcPlayer* p, Channel* c, byte a)
    {
        if ((a & 0x80) != 0)
            a = (byte)(a * 2 ^ 0xff);
        else
            a = (byte)(a * 2);
        a = (byte)(a * c->tremolo_depth >> 8);
        CalcFinalVolume(p, c, (byte)(a ^ 0xff));
    }

    public static void HandleTremolo(SpcPlayer* p, Channel* c)
    {
        p->did_affect_volumepitch_flag |= 0x80;
        CalcTremolo(p, c, (byte)(c->tremolo_rate * p->main_tempo_accum >> 8));
    }

    public static void CalcVibratoAddPitch(SpcPlayer* p, Channel* c, ushort pitch, byte value)
    {
        int t = value << 2;
        t ^= (t & 0x100) != 0 ? 0xff : 0;
        int r = c->vib_depth >= 0xf1 ? (byte)t * (c->vib_depth & 0xf) : (byte)t * c->vib_depth >> 8;
        WritePitch(p, c, (ushort)(pitch + ((value & 0x80) != 0 ? -r : r)));
    }

    public static void HandlePanAndSweep(SpcPlayer* p, Channel* c)
    {
        p->did_affect_volumepitch_flag = 0;
        if (c->tremolo_depth != 0 && c->tremolo_hold_count == c->tremolo_delay_ticks)
            HandleTremolo(p, c);
        ushort volume = c->pan_value;
        if (c->pan_num_ticks != 0)
        {
            p->did_affect_volumepitch_flag = 0x80;
            volume += (ushort)(p->main_tempo_accum * (short)c->pan_add_per_tick / 256);
        }
        if (p->did_affect_volumepitch_flag != 0)
            WriteVolumeToDsp(p, c, volume);
        p->did_affect_volumepitch_flag = 0;
        ushort pitch = c->pitch;
        if (c->pitch_slide_length != 0 && c->pitch_slide_delay_left == 0)
        {
            p->did_affect_volumepitch_flag |= 0x80;
            pitch += (ushort)(p->main_tempo_accum * (short)c->pitch_add_per_tick / 256);
        }
        if (c->vib_depth != 0 && c->vibrato_delay_ticks == c->vibrato_hold_count)
        {
            CalcVibratoAddPitch(p, c, pitch, (byte)((p->main_tempo_accum * c->vibrato_rate >> 8) + c->vibrato_count));
            return;
        }
        if (p->did_affect_volumepitch_flag != 0)
            WritePitch(p, c, pitch);
    }

    public static void HandleNoteTick(SpcPlayer* p, Channel* c)
    {
        if (c->note_keyoff_ticks_left != 0 && (--c->note_keyoff_ticks_left == 0 || c->note_ticks_left == 2))
            if (WantWriteKof(p, c) && (p->cur_chan_bit & p->is_chan_on) == 0)
                Dsp_Write(p, KOF, p->cur_chan_bit);
        p->did_affect_volumepitch_flag = 0;
        if (c->pitch_slide_length != 0)
            if (c->pitch_slide_delay_left != 0)
                c->pitch_slide_delay_left--;
            else
            {
                p->did_affect_volumepitch_flag = 0x80;
                if (--c->pitch_slide_length == 0)
                    c->pitch = (ushort)(c->pitch_target << 8 | c->fine_tune);
                else
                    c->pitch += c->pitch_add_per_tick;
            }
        ushort pitch = c->pitch;
        if (c->vib_depth != 0)
        {
            if (c->vibrato_delay_ticks == c->vibrato_hold_count)
            {
                if (c->vibrato_change_count == c->vibrato_fade_num_ticks)
                    c->vib_depth = c->vibrato_depth_target;
                else
                    c->vib_depth = (byte)((c->vibrato_change_count++ == 0 ? 0 : c->vib_depth) + c->vibrato_fade_add_per_tick);
                c->vibrato_count += c->vibrato_rate;
                CalcVibratoAddPitch(p, c, pitch, c->vibrato_count);
                return;
            }
            c->vibrato_hold_count++;
        }
        if (p->did_affect_volumepitch_flag != 0)
            WritePitch(p, c, pitch);
    }

    public static void Chan_HandleTick(SpcPlayer* p, Channel* c)
    {
        if (c->volume_fade_ticks != 0)
        {
            if (--c->volume_fade_ticks == 0)
                c->channel_volume = (ushort)(c->volume_fade_target << 8);
            else
                c->channel_volume += c->volume_fade_addpertick;
            p->vol_dirty |= p->cur_chan_bit;
        }
        if (c->tremolo_depth != 0)
        {
            if (c->tremolo_delay_ticks == c->tremolo_hold_count)
            {
                p->vol_dirty |= p->cur_chan_bit;
                if ((c->tremolo_count & 0x80) != 0 && c->tremolo_depth == 0xff)
                    c->tremolo_count = 0x80;
                else
                    c->tremolo_count += c->tremolo_rate;
                CalcTremolo(p, c, c->tremolo_count);
            }
            else
            {
                c->tremolo_hold_count++;
                CalcFinalVolume(p, c, 0xff);
            }
        }
        else
            CalcFinalVolume(p, c, 0xff);
        if (c->pan_num_ticks != 0)
        {
            if (--c->pan_num_ticks == 0)
                c->pan_value = (ushort)(c->pan_target_value << 8);
            else
                c->pan_value += c->pan_add_per_tick;
            p->vol_dirty |= p->cur_chan_bit;
        }
        if ((p->vol_dirty & p->cur_chan_bit) != 0)
            WriteVolumeToDsp(p, c, c->pan_value);
    }

    private static readonly ConstTable<byte> kNoteVol = Table<byte>([
        25, 50, 76, 101, 114, 127, 140, 152, 165, 178, 191, 203, 216, 229, 242, 252,
    ]);
    private static readonly ConstTable<byte> kNoteGateOffPct = Table<byte>([50, 101, 127, 152, 178, 203, 229, 252]);
    public static void Music_HandleCmdFromSnes(SpcPlayer* p)
    {
        Channel* c = null;
        int t = 0;
        byte a = 0;
        int i = 0;
        byte cmd = 0;
        a = p->input_ports[0];
        p->input_ports[0] = 255;
        if (a == 0xf0)
            p->key_OFF |= (byte)~p->is_chan_on;
        else
        {
            if (!(a != 0xf1 && a != 255 && a != p->port_to_snes[0]))
                goto end_1;
        start_playing_sound:
            ;
            {
                p->port_to_snes[0] = a;
                p->music_ptr_toplevel = *(ushort*)&p->ram[0x5820 + (a - 1) * 2];
                p->counter_sf0c = 2;
                p->key_OFF |= (byte)~p->is_chan_on;
                return;
            }
        end_1:
            ;
            if (p->port_to_snes[0] == 0)
                return;
            if (p->counter_sf0c == 0)
                goto label_a;
            if (--p->counter_sf0c != 0)
            {
                Music_ResetChan(p);
                return;
            }
        again_2:
            ;
        next_phrase:
            ;
            {
                t = *(ushort*)&p->ram[p->music_ptr_toplevel];
                p->music_ptr_toplevel += 2;
                if (t >> 8 != 0)
                    goto end_2;
                if (t == 0)
                {
                    a = 0;
                    goto start_playing_sound;
                }
                if (t == 0x80)
                    p->fast_forward = 0x80;
                else if (t == 0x81)
                    p->fast_forward = 0;
                else
                {
                    if (Sign8(--p->block_count))
                        p->block_count = (byte)t;
                    t = *(ushort*)&p->ram[p->music_ptr_toplevel];
                    p->music_ptr_toplevel += 2;
                    if (p->block_count != 0)
                        p->music_ptr_toplevel = (ushort)t;
                }
            }
            ;
            goto again_2;
        end_2:
            ;
            for (i = 0; i < 8; i++)
            {
                p->channel[i].pattern_order_ptr_for_chan = *(ushort*)&p->ram[t];
                t += 2;
            }
            c = p->channel;
            p->cur_chan_bit = 1;
            do
            {
                if ((byte)(c->pattern_order_ptr_for_chan >> 8) != 0 && c->instrument_id == 0)
                    Channel_SetInstrument(p, c, 0);
                c->subroutine_num_loops = 0;
                c->volume_fade_ticks = 0;
                c->pan_num_ticks = 0;
                c->note_ticks_left = 1;
            }
            while (After((nint)(c++), p->cur_chan_bit <<= 1) != 0);
        label_a:
            p->vol_dirty = 0;
            c = p->channel;
            p->cur_chan_bit = 1;
            do
            {
                if ((byte)(c->pattern_order_ptr_for_chan >> 8) == 0)
                    continue;
                if (--c->note_ticks_left == 0)
                {
                    for (; ; )
                    {
                        cmd = p->ram[c->pattern_order_ptr_for_chan++];
                        if (cmd == 0)
                        {
                            if (c->subroutine_num_loops == 0)
                                goto next_phrase;
                            c->pattern_order_ptr_for_chan = --c->subroutine_num_loops == 0 ? c->saved_pattern_ptr : c->pattern_start_ptr;
                            continue;
                        }
                        if ((cmd & 0x80) == 0)
                        {
                            c->note_length = cmd;
                            cmd = p->ram[c->pattern_order_ptr_for_chan++];
                            if ((cmd & 0x80) == 0)
                            {
                                c->note_gate_off_fixedpt = kNoteGateOffPct[cmd >> 4 & 7];
                                c->channel_volume_master = kNoteVol[cmd & 0xf];
                                cmd = p->ram[c->pattern_order_ptr_for_chan++];
                            }
                        }
                        if (cmd >= 0xe0)
                        {
                            HandleEffect(p, c, cmd);
                            continue;
                        }
                        if ((c->cutk | p->fast_forward) == 0)
                            PlayNote(p, c, cmd);
                        c->note_ticks_left = c->note_length;
                        t = c->note_ticks_left * c->note_gate_off_fixedpt >> 8;
                        c->note_keyoff_ticks_left = (byte)(t != 0 ? t : 1);
                        PitchSlideToNote_Check(p, c);
                        break;
                    }
                }
                else if (p->fast_forward == 0)
                {
                    HandleNoteTick(p, c);
                    PitchSlideToNote_Check(p, c);
                }
            }
            while (After((nint)(c++), p->cur_chan_bit <<= 1) != 0);
            if (p->tempo_fade_num_ticks != 0)
                p->tempo = (ushort)(--p->tempo_fade_num_ticks == 0 ? p->tempo_fade_final << 8 : p->tempo + p->tempo_fade_add);
            if (p->echo_volume_fade_ticks != 0)
            {
                p->echo_volume_left += p->echo_volume_fade_add_left;
                p->echo_volume_right += p->echo_volume_fade_add_right;
                if (--p->echo_volume_fade_ticks == 0)
                {
                    p->echo_volume_left = (ushort)(p->echo_volume_fade_target_left << 8);
                    p->echo_volume_right = (ushort)(p->echo_volume_fade_target_right << 8);
                }
            }
            if (p->master_volume_fade_ticks != 0)
            {
                p->master_volume = (ushort)(--p->master_volume_fade_ticks == 0 ? p->master_volume_fade_target << 8 : p->master_volume + p->master_volume_fade_add_per_tick);
                p->vol_dirty = 0xff;
            }
            c = p->channel;
            p->cur_chan_bit = 1;
            do
                if ((byte)(c->pattern_order_ptr_for_chan >> 8) != 0)
                    Chan_HandleTick(p, c);
            while (After((nint)(c++), p->cur_chan_bit <<= 1) != 0);
        }
    }

    public static void PlayNote(SpcPlayer* p, Channel* c, byte note)
    {
        if (note >= 0xca)
        {
            Channel_SetInstrument(p, c, note);
            note = 0xa4;
        }
        if (note >= 0xc8 || (p->is_chan_on & p->cur_chan_bit) != 0)
            return;
        c->pitch = (ushort)((note & 0x7f) + p->global_transposition + c->channel_transposition << 8 | c->fine_tune);
        c->vibrato_count = (byte)(c->vibrato_fade_num_ticks << 7);
        c->vibrato_hold_count = 0;
        c->vibrato_change_count = 0;
        c->tremolo_count = 0;
        c->tremolo_hold_count = 0;
        p->vol_dirty |= p->cur_chan_bit;
        p->key_ON |= p->cur_chan_bit;
        c->pitch_slide_length = c->pitch_envelope_num_ticks;
        if (c->pitch_slide_length != 0)
        {
            c->pitch_slide_delay_left = c->pitch_envelope_delay;
            if (c->pitch_envelope_direction == 0)
                c->pitch -= (ushort)(c->pitch_envelope_slide_value << 8);
            ComputePitchAdd(c, (byte)((c->pitch >> 8) + c->pitch_envelope_slide_value));
        }
        WritePitch(p, c, c->pitch);
    }

    public static void Spc_Loop_Part1(SpcPlayer* p)
    {
        Dsp_Write(p, KOF, p->key_OFF);
        Dsp_Write(p, PMON, 0);
        Dsp_Write(p, NON, p->reg_NON);
        Dsp_Write(p, KOF, 0);
        Dsp_Write(p, KON, p->key_ON);
        if ((p->echo_stored_time & 0x80) == 0)
        {
            Dsp_Write(p, FLG, p->reg_FLG);
            if (p->echo_stored_time == p->echo_parameter_EDL)
            {
                Dsp_Write(p, EON, p->reg_EON);
                Dsp_Write(p, EFB, p->reg_EFB);
                Dsp_Write(p, EVOLR, (byte)(p->echo_volume_right >> 8));
                Dsp_Write(p, EVOLL, (byte)(p->echo_volume_left >> 8));
            }
        }
        p->key_OFF = p->key_ON = 0;
    }

    public static void Spc_Loop_Part2(SpcPlayer* p, byte ticks)
    {
        int t = p->sfx_timer_accum + (byte)(ticks * 0x20);
        p->sfx_timer_accum = (byte)t;
        if (t >= 0x100)
        {
            Sfx1_HandleCmdFromSnes(p);
            Sfx2_HandleCmdFromSnes(p);
            Sfx3_HandleCmdFromSnes(p);
            if (p->echo_stored_time != p->echo_parameter_EDL)
                p->echo_stored_time++;
        }
        t = p->main_tempo_accum + (byte)(ticks * (byte)(p->tempo >> 8));
        p->main_tempo_accum = (byte)t;
        if (t >= 256)
            do
                Music_HandleCmdFromSnes(p);
            while (p->fast_forward != 0);
        else if (p->port_to_snes[0] != 0)
        {
            Channel* c = p->channel;
            for (p->cur_chan_bit = 1; p->cur_chan_bit != 0; p->cur_chan_bit <<= 1, c++)
                if ((byte)(c->pattern_order_ptr_for_chan >> 8) != 0)
                    HandlePanAndSweep(p, c);
        }
    }

    public static void Vector_Reset_Spc(SpcPlayer* p)
    {
        dsp_reset(p->dsp);
        Fill(&p->ram[0x500], 0, 0x1000);
        Fill(&p->ram[0x20], 0, 0xf);
        Fill(&p->ram[0xd0], 0, 0x1f);
        Fill(&p->ram[0x391], 0, 0x6f);
        Fill(&p->ram[0x440], 0, 0x7f);
        for (int i = 0; i < 8; i++)
            p->channel[i].index = (byte)i;
        SetupEchoParameter_EDL(p, 1);
        p->reg_FLG |= 0x20;
        Dsp_Write(p, MVOLL, 0x60);
        Dsp_Write(p, MVOLR, 0x60);
        Dsp_Write(p, DIR, 0x6d);
        Hi(ref p->tempo) = 16;
        p->timer_cycles = 0;
    }

    public static void Sfx_Chan_Reset(SpcPlayer* p, SfxRegs* sr, SfxChan* s)
    {
        s->disable = 0xff;
        s->update_adsr = 0;
        sr->enabled_voices &= s->channel_mask;
        p->is_chan_on &= s->channel_mask;
        p->cur_chan_bit |= s->voice_bitset;
        p->key_OFF |= s->voice_bitset;
        Channel* c = &p->channel[s->voice_index >> 1];
        Channel_SetInstrument_NoSetId(p, c, c->instrument_id);
        c->final_volume = s->volume;
        c->pan_flag_with_phase_invert = s->phase_invert;
        if (sr->enabled_voices == 0)
        {
            sr->cur_sound = 0;
            sr->priority = 0;
            sr->init_flag = 0;
        }
    }

    public static void Sfx1_HandleCmdFromSnes(SpcPlayer* p)
    {
        byte a = p->input_ports[1];
        p->input_ports[1] = 255;
        if (a == 255 || a == 0 || a != 1 && a != 2 && p->sfx1.priority != 0)
        {
            if (p->sfx1.cur_sound != 0)
                Sfx1_Process(p);
            return;
        }
        if (p->sfx1.cur_sound != 0)
        {
            p->sfx1.enabled_voices = 0;
            Sfx_Chan_Reset(p, &p->sfx1, &p->sfx_chans_1[0]);
            Sfx_Chan_Reset(p, &p->sfx1, &p->sfx_chans_1[1]);
            Sfx_Chan_Reset(p, &p->sfx1, &p->sfx_chans_1[2]);
            Sfx_Chan_Reset(p, &p->sfx1, &p->sfx_chans_1[3]);
        }
        for (int i = 0; i != 4; i++)
            p->sfx_chans_1[i].legato = 0;
        p->sfx1.cur_sound_index = (byte)((a - 1) * 2);
        p->sfx1.cur_ptr = kSfx1InstrListPtrs[p->sfx1.cur_sound_index >> 1];
        p->sfx1.cur_sound = a;
        switch (kSfx1Conf[a - 1])
        {
            case 0:
                p->sfx1.voices_to_setup = 1;
                p->sfx1.priority = 0;
                break;
            case 1:
                p->sfx1.voices_to_setup = 1;
                p->sfx1.priority = 1;
                break;
            case 2:
                p->sfx1.voices_to_setup = 2;
                p->sfx1.priority = 0;
                break;
            case 3:
                p->sfx1.voices_to_setup = 3;
                p->sfx1.priority = 1;
                break;
            case 4:
                p->sfx1.voices_to_setup = 4;
                p->sfx1.priority = 0;
                break;
            case 5:
                p->sfx1.voices_to_setup = 4;
                p->sfx1.priority = 0;
                break;
        }
    }

    public static void Sfx2_HandleCmdFromSnes(SpcPlayer* p)
    {
        byte a = p->input_ports[2];
        p->input_ports[2] = 255;
        if (a == 255 || a == 0 || a != 0x71 && a != 0x7e && p->sfx2.priority != 0)
        {
            if (p->sfx2.cur_sound != 0)
                Sfx2_Process(p);
            return;
        }
        if (p->sfx2.cur_sound != 0)
        {
            p->sfx2.enabled_voices = 0;
            Sfx_Chan_Reset(p, &p->sfx2, &p->sfx_chans_2[0]);
            Sfx_Chan_Reset(p, &p->sfx2, &p->sfx_chans_2[1]);
        }
        for (int i = 0; i != 2; i++)
            p->sfx_chans_2[i].legato = 0;
        p->sfx2.cur_sound_index = (byte)((a - 1) * 2);
        p->sfx2.cur_ptr = kSfx2InstrListPtrs[p->sfx2.cur_sound_index >> 1];
        p->sfx2.cur_sound = a;
        switch (kSfx2Conf[a - 1])
        {
            case 0:
                p->sfx2.voices_to_setup = 1;
                p->sfx2.priority = 0;
                break;
            case 1:
                p->sfx2.voices_to_setup = 1;
                p->sfx2.priority = 1;
                break;
            case 2:
                p->sfx2.voices_to_setup = 2;
                p->sfx2.priority = 0;
                break;
            case 3:
                p->sfx2.voices_to_setup = 2;
                p->sfx2.priority = 1;
                break;
        }
    }

    public static void Sfx3_HandleCmdFromSnes(SpcPlayer* p)
    {
        byte a = p->input_ports[3];
        p->input_ports[3] = 255;
        if (a == 255 || a == 0 || a != 1 && (p->sfx3.some_value == 2 || a != 2 && p->sfx3.priority != 0))
        {
            if (p->sfx3.cur_sound != 0)
                Sfx3_Process(p);
            return;
        }
        if (p->sfx3.cur_sound != 0)
        {
            p->sfx3.enabled_voices = 0;
            Sfx_Chan_Reset(p, &p->sfx3, &p->sfx_chans_3[0]);
            Sfx_Chan_Reset(p, &p->sfx3, &p->sfx_chans_3[1]);
        }
        for (int i = 0; i != 2; i++)
            p->sfx_chans_3[i].legato = 0;
        p->sfx3.cur_sound_index = (byte)((a - 1) * 2);
        p->sfx3.cur_ptr = kSfx3InstrListPtrs[p->sfx3.cur_sound_index >> 1];
        p->sfx3.cur_sound = a;
        if (p->sfx3.cur_sound >= 0xfe)
        {
            Sfx3_Process(p);
            return;
        }
        switch (kSfx3Conf[a - 1])
        {
            case 0:
                p->sfx3.voices_to_setup = 1;
                p->sfx3.some_value = 0;
                p->sfx3.priority = 1;
                break;
            case 1:
                p->sfx3.voices_to_setup = 1;
                p->sfx3.some_value = 2;
                break;
            case 2:
                p->sfx3.voices_to_setup = 1;
                p->sfx3.priority = 0;
                break;
            case 3:
                p->sfx3.voices_to_setup = 2;
                p->sfx3.priority = 0;
                break;
            case 4:
                p->sfx3.voices_to_setup = 2;
                p->sfx3.priority = 1;
                break;
            case 5:
                p->sfx3.voices_to_setup = 1;
                p->sfx3.priority = 1;
                break;
        }
    }

    public static byte SfxChan_GetByte(SpcPlayer* p, SfxChan* s)
    {
        return p->ram[s->ptr + s->ptr_idx++];
    }

    public static void Sfx_RunChan(SpcPlayer* p, SfxRegs* sr, SfxChan* s)
    {
        if (s->disable == 0xff)
            return;
        if (--s->instr_timer == 0)
        {
            if (s->legato == 0)
            {
                s->enable_pitch_slide = 0;
                s->subnote_delta = 0;
                s->target_note = 0;
                if (s->release_flag != 0xff)
                {
                    p->key_OFF |= s->voice_bitset;
                    s->release_timer = 2;
                    s->instr_timer = 1;
                    s->release_flag = 0xff;
                }
                if (--s->release_timer != 0)
                    return;
                s->release_flag = 0;
                p->cur_chan_bit &= s->channel_mask;
                p->reg_NON &= s->channel_mask;
            }
            byte a;
        next:
            a = SfxChan_GetByte(p, s);
            if (a == 0xf9)
            {
                s->adsr_settings = SfxChan_GetByte(p, s);
                s->adsr_settings |= (ushort)(SfxChan_GetByte(p, s) << 8);
                s->ptr_idx += 2;
                s->update_adsr = 0xff;
                goto next;
            }
            if (a == 0xf5 || a == 0xf8)
            {
                s->enable_pitch_slide_legato = (byte)(a == 0xf5 ? 0xf5 : 0);
                s->subnote_delta = SfxChan_GetByte(p, s);
                s->target_note = SfxChan_GetByte(p, s);
                s->enable_pitch_slide = 0xff;
                a = SfxChan_GetByte(p, s);
            }
            if (a == 0xff)
            {
                Sfx_Chan_Reset(p, sr, s);
                return;
            }
            if (a == 0xfe)
            {
                s->repeat_ctr = SfxChan_GetByte(p, s);
                s->repeat_pt = s->ptr_idx;
                a = SfxChan_GetByte(p, s);
            }
            if (a == 0xfb || a == 0xfd)
            {
                if (a != 0xfb && --s->repeat_ctr == 0)
                    goto next;
                s->ptr_idx = s->repeat_pt;
                a = SfxChan_GetByte(p, s);
            }
            if (a == 0xfc)
            {
                p->reg_NON |= s->voice_bitset;
                goto next;
            }
            Channel* c = &p->channel[s->voice_index >> 1];
            Channel_SetInstrument_NoSetId(p, c, a);
            c->final_volume = SfxChan_GetByte(p, s);
            c->pan_flag_with_phase_invert = 0;
            WriteVolumeToDsp(p, c, (ushort)(SfxChan_GetByte(p, s) << 8));
            a = SfxChan_GetByte(p, s);
            if (a != 0xf6)
            {
                s->note = a;
                s->subnote = 0;
            }
            WritePitchInner(p, c, (ushort)(s->note << 8 | s->subnote));
            s->instr_timer = SfxChan_GetByte(p, s);
            if (s->update_adsr != 0)
            {
                Dsp_Write(p, (byte)(s->voice_index_mult8 | V0ADSR1), (byte)s->adsr_settings);
                Dsp_Write(p, (byte)(s->voice_index_mult8 | V0ADSR2), (byte)(s->adsr_settings >> 8));
            }
            if (s->legato == 0)
                p->key_ON |= s->voice_bitset;
        }
        if (s->enable_pitch_slide != 0xff)
            return;
        if (s->enable_pitch_slide_legato != 0)
            s->legato = 0xff;
        if (s->note >= s->target_note)
        {
            int t = s->subnote - s->subnote_delta;
            s->subnote = (byte)t;
            if ((t & 256) != 0 && --s->note == s->target_note)
                s->enable_pitch_slide = s->legato = 0;
        }
        else
        {
            int t = s->subnote + s->subnote_delta;
            s->subnote = (byte)t;
            if ((t & 256) != 0 && ++s->note == s->target_note)
                s->enable_pitch_slide = s->legato = 0;
        }
        WritePitchInner(p, &p->channel[s->voice_index >> 1], (ushort)(s->note << 8 | s->subnote));
    }

    public static void Sfx1_Process(SpcPlayer* p)
    {
        if (p->sfx1.init_flag != 0xff)
        {
            Sfx1_Init(p);
            for (int i = 0; i < 4; i++)
            {
                SfxChan* s = &p->sfx_chans_1[i];
                s->ptr = *(ushort*)&p->ram[p->sfx1.cur_ptr + i * 2];
                s->voice_index_mult8 = (byte)(s->voice_index * 8);
                s->ptr_idx = 0;
                s->instr_timer = 1;
            }
        }
        for (int i = 0; i < 4; i++)
            Sfx_RunChan(p, &p->sfx1, &p->sfx_chans_1[i]);
    }

    public static void Sfx2_Process(SpcPlayer* p)
    {
        if (p->sfx2.init_flag != 0xff)
        {
            Sfx2_Init(p);
            for (int i = 0; i < 2; i++)
            {
                SfxChan* s = &p->sfx_chans_2[i];
                s->ptr = *(ushort*)&p->ram[p->sfx2.cur_ptr + i * 2];
                s->voice_index_mult8 = (byte)(s->voice_index * 8);
                s->ptr_idx = 0;
                s->instr_timer = 1;
            }
        }
        for (int i = 0; i < 2; i++)
            Sfx_RunChan(p, &p->sfx2, &p->sfx_chans_2[i]);
    }

    public static void Sfx3_Process(SpcPlayer* p)
    {
        if (p->sfx3.init_flag != 0xff)
        {
            Sfx3_Init(p);
            for (int i = 0; i < 2; i++)
            {
                SfxChan* s = &p->sfx_chans_3[i];
                s->ptr = *(ushort*)&p->ram[p->sfx3.cur_ptr + i * 2];
                s->voice_index_mult8 = (byte)(s->voice_index * 8);
                s->ptr_idx = 0;
                s->instr_timer = 1;
            }
        }
        for (int i = 0; i < 2; i++)
            Sfx_RunChan(p, &p->sfx3, &p->sfx_chans_3[i]);
    }

    private static readonly ConstTable<ushort> kSomeAddrs = Table<ushort>([
        0x3a6, 0x3aa, 0x3af, 0x446, 0x448, 0x44b, 0x47e, 0x480, 0x483,
    ]);
    public static void Sfx_Init(SpcPlayer* p, SfxRegs* sr, SfxChan* channels, int which_sfx)
    {
        int num = which_sfx == 0 ? 4 : 2;
        sr->voice_id = 9;
        sr->voices_remaining = p->is_chan_on;
        sr->init_flag = 0xff;
        sr->chan_idx = sr->chan_idx_x2 = 0;
        for (int i = 0; i < num; i++)
        {
            channels[i].voice_bitset = 0;
            channels[i].voice_index = 0;
            channels[i].channel_mask = 0xff;
            channels[i].disable = 0xff;
        }
        while (--sr->voice_id != 0)
        {
            int t = sr->voices_remaining;
            sr->voices_remaining <<= 1;
            if ((t & 0x80) == 0)
            {
                if (sr->voices_to_setup == 0)
                    return;
                sr->voices_to_setup--;
                SfxChan* c = &channels[sr->chan_idx];
                c->disable = 0;
                sr->chan_voice_bitset_ptr = (ushort)((kSomeAddrs.At + which_sfx * 3)[0] + sr->chan_idx);
                sr->chan_voice_mask_ptr = (ushort)((kSomeAddrs.At + which_sfx * 3)[1] + sr->chan_idx);
                sr->chan_voice_index_ptr = (ushort)((kSomeAddrs.At + which_sfx * 3)[2] + sr->chan_idx);
                sr->chan_idx += 1;
                sr->chan_idx_x2 += 2;
                sr->voice_index = (byte)((sr->voice_id - 1) * 2);
                c->voice_index = sr->voice_index;
                int t_2 = sr->voice_id - 1;
                c->volume = (byte)(p->channel[t_2].final_volume | p->channel[t_2].pan_flag_with_phase_invert << 8);
                int m = 1 << t_2;
                p->is_chan_on |= (byte)m;
                p->cur_chan_bit &= (byte)~m;
                p->reg_EON &= (byte)~m;
                sr->enabled_voices |= (byte)m;
                c->voice_bitset = (byte)m;
                c->channel_mask = (byte)~m;
            }
        }
    }

    public static void Sfx1_Init(SpcPlayer* p)
    {
        Sfx_Init(p, &p->sfx1, p->sfx_chans_1, 0);
    }

    public static void Sfx2_Init(SpcPlayer* p)
    {
        Sfx_Init(p, &p->sfx2, p->sfx_chans_2, 1);
    }

    public static void Sfx3_Init(SpcPlayer* p)
    {
        Sfx_Init(p, &p->sfx3, p->sfx_chans_3, 2);
    }

    public static void SpcPlayer_Initialize(SpcPlayer* p)
    {
        Vector_Reset_Spc(p);
        Spc_Loop_Part1(p);
    }

    public static void SpcPlayer_GenerateSamples(SpcPlayer* p)
    {
        for (; ; )
        {
            if (p->timer_cycles >= 64)
            {
                Spc_Loop_Part2(p, (byte)(p->timer_cycles >> 6));
                Spc_Loop_Part1(p);
                p->timer_cycles &= 63;
            }
            int n = 534 - p->dsp->sampleOffset;
            if (n > 64 - p->timer_cycles)
                n = 64 - p->timer_cycles;
            p->timer_cycles += (byte)n;
            for (int i = 0; i < n; i++)
                dsp_cycle(p->dsp);
            if (p->dsp->sampleOffset == 534)
                break;
        }
    }

    public static void SpcPlayer_Upload(SpcPlayer* p, byte* data)
    {
        Dsp_Write(p, EVOLL, 0);
        Dsp_Write(p, EVOLR, 0);
        Dsp_Write(p, KOF, 0xff);
        for (; ; )
        {
            int numbytes = *(ushort*)data;
            if (numbytes == 0)
                break;
            int target = *(ushort*)(data + 2);
            data += 4;
            do
                p->ram[target++ & 0xffff] = *data++;
            while (--numbytes != 0);
        }
        p->port_to_snes[0] = 0;
        p->input_ports[0] = p->input_ports[1] = p->input_ports[2] = p->input_ports[3] = 255;
        p->music_ptr_toplevel = *(ushort*)&p->ram[0x581e];
        p->counter_sf0c = 2;
        p->key_OFF |= (byte)~p->is_chan_on;
    }
}
