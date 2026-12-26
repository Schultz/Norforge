using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>From power on to the title: the console set up, and the Nintendo logo (banks 80 and 8B).</summary>
public static unsafe class Startup
{
    private const ushort NintendoLogo = 0x80BB;
    /// <summary>The colors of the logo and of the title.</summary>
    public const uint TitlePalette = 0x8ce1e9;

    public static bool Vector_RESET_Async()  // 0x80841C
    {
        switch (coroutine_state_0)
        {
            case 1:
                WriteReg(MEMSEL, ref reg_MEMSEL, 1);
                ClearRam(0x2000);
                goto case 2;
            case 2:
                if (NintendoLogo_Async())
                {
                    coroutine_state_0 = 2;
                    return true;
                }
                goto case 3;
            case 3:   // a soft reset begins here
                Reset();
                coroutine_state_0 = 2;
                return false;
            default:
                throw new InvalidOperationException($"coroutine_state_0 is {coroutine_state_0}");
        }
    }

    private static void ClearRam(int size)
    {
        ushort keep = bug_fix_counter;   // sm's, not the game's
        Clear(0, size);
        bug_fix_counter = keep;
    }

    private static void Reset()
    {
        Machine.UploadToApu(0xCF8000);
        WriteReg(INIDISP, 0x8F);
        ClearRam(0x10000);
        WriteReg(NMITIMEN, ref reg_NMITIMEN, 0);
        reg_INIDISP = 0x8f;
        InitializeCpuIoRegs();
        InitializePpuIoRegs();
        // The three tilemaps, filled with an empty tile
        new Span<ushort>(g_ram + 0x3000, 0x400).Fill(0x1C2F);
        new Span<ushort>(g_ram + 0x4000, 0x400).Fill(0x1C2F);
        new Span<ushort>(g_ram + 0x6000, 0x400).Fill(0x1C2F);
        // (The sound and sprite variables that the game clears one by one here are all in the memory cleared above.)
        reg_OAMaddr_UNUSED = 0;
        Sprites.ClearUnusedOam();
        Nmi.EnableNMI();
        Machine.WriteApu(0, 0);
        Machine.WriteApu(2, 0);
        random_number = 97;
        SaveFile.VerifySRAM();
    }

    private static void InitializeCpuIoRegs()  // 0x80875D
    {
        WriteReg(NMITIMEN, ref reg_NMITIMEN, 1);
        for (int reg = WRIO; reg <= MDMAEN; reg++)
            WriteReg(reg, 0);
        WriteReg(HDMAEN, ref reg_HDMAEN, 0);
        WriteReg(MEMSEL, ref reg_MEMSEL, 1);
    }

    private static void InitializePpuIoRegs()  // 0x808792
    {
        SpriteRegs();
        WriteReg(BGMODE, ref reg_BGMODE, 9);
        WriteReg(MOSAIC, ref reg_MOSAIC, 0);
        BackgroundRegs(0x40, 0x44, 0x48, 5);
        WindowRegs(0xF8);
        WriteReg(TM, ref reg_TM, 0x11);
        WriteReg(TMW, ref reg_TMW, 0x11);
        WriteReg(TS, ref reg_TS, 2);
        WriteReg(TSW, ref reg_TSW, 2);
        WriteReg(CGWSEL, ref next_gameplay_CGWSEL, 2);
        WriteReg(CGADSUB, ref next_gameplay_CGADSUB, 0xA1);
        WriteReg(COLDATA, 0xE0);
        WriteReg(COLDATA, 0xE0);
        WriteReg(COLDATA, ref reg_COLDATA[0], 0x80);
        WriteReg(COLDATA, ref reg_COLDATA[1], 0x40);
        WriteReg(COLDATA, ref reg_COLDATA[2], 0x20);
        WriteReg(SETINI, ref reg_SETINI, 0);
    }

    // What the reset and the logo both set, each with its values

    private static void SpriteRegs()
    {
        WriteReg(INIDISP, ref reg_INIDISP, 0x8F);
        WriteReg(OBSEL, ref reg_OBSEL, 3);
        WriteReg(OAMADDL, ref Lo(ref reg_OAMaddr_UNUSED), 0);
        WriteReg(OAMADDH, ref Hi(ref reg_OAMaddr_UNUSED), 0x80);
        WriteReg(OAMDATA, 0);
        WriteReg(OAMDATA, 0);
    }

    private static void BackgroundRegs(byte map1, byte map2, byte map3, byte tiles34)
    {
        WriteReg(BG1SC, ref reg_BG1SC, map1);
        WriteReg(BG2SC, ref reg_BG2SC, map2);
        WriteReg(BG3SC, ref reg_BG3SC, map3);
        WriteReg(BG4SC, ref reg_BG4SC, 0);
        WriteReg(BG12NBA, ref reg_BG12NBA, 0);
        WriteReg(BG34NBA, ref reg_BG34NBA, tiles34);
        for (int reg = BG1HOFS; reg <= BG4VOFS; reg++)
        {
            WriteReg(reg, 0);
            WriteReg(reg, 0);
        }
        WriteReg(VMAIN, 0);
        WriteReg(M7SEL, ref reg_M7SEL, 0);
        for (int reg = M7A; reg <= M7Y; reg++)
            WriteReg(reg, 0);
    }

    private static void WindowRegs(byte right1)
    {
        WriteReg(W12SEL, ref reg_W12SEL, 0);
        WriteReg(W34SEL, ref reg_W34SEL, 0);
        WriteReg(WOBJSEL, ref reg_WOBJSEL, 0);
        WriteReg(WH0, ref reg_WH0, 0);
        WriteReg(WH1, ref reg_WH1, right1);
        WriteReg(WH2, ref reg_WH2, 0);
        WriteReg(WH3, ref reg_WH3, 0);
        WriteReg(WBGLOG, ref reg_WBGLOG, 0);
        WriteReg(WOBJLOG, ref reg_WOBJLOG, 0);
    }

    // ---- The logo: faded in, held for 120 frames, faded out ----

    private static bool NintendoLogo_Async()  // 0x8B9146
    {
        // Each case but 0 is a wait for the next frame; case n waits, and goes on when the game comes back to it
        switch (coroutine_state_1)
        {
            case 0:
                PrepareLogo();
                goto FadeIn;
            case 1:
                if (Wait(1))
                    return true;
            FadeIn:
                AddLogoToOam();
                bool visible = Cinematic.AdvanceFastScreenFadeIn();
                Sprites.ClearUnusedOam();
                if (!visible)
                    goto case 1;
                goto case 2;
            case 2:
                if (Wait(2))
                    return true;
                game_options_screen_index = 120;
                goto Hold;
            case 3:
                if (Wait(3))
                    return true;
            Hold:
                AddLogoToOam();
                bool held = --game_options_screen_index == 0;
                Sprites.ClearUnusedOam();
                if (!held)
                    goto case 3;
                goto case 4;
            case 4:
                if (Wait(4))
                    return true;
                screen_fade_delay = 1;
                screen_fade_counter = 1;
                goto FadeOut;
            case 5:
                if (Wait(5))
                    return true;
            FadeOut:
                AddLogoToOam();
                bool dark = Cinematic.AdvanceFastScreenFadeOut();
                Sprites.ClearUnusedOam();
                if (!dark)
                    goto case 5;
                goto case 6;
            case 6:
                if (Wait(6))
                    return true;
                WriteReg(INIDISP, ref reg_INIDISP, 0x8F);
                coroutine_state_1 = 0;
                return false;
            default:
                throw new InvalidOperationException($"coroutine_state_1 is {coroutine_state_1}");
        }

        static bool Wait(byte state)
        {
            if (!Nmi.WaitForNMI_Async())
                return false;
            coroutine_state_1 = state;
            return true;
        }

        static void AddLogoToOam()
        {
            Sprites.ClearOamExt();
            oam_next_ptr = 0;
            Sprites.DrawSpritemap(0x8C, NintendoLogo, 128, 112, 0);
        }
    }

    private static void PrepareLogo()
    {
        WriteReg(INIDISP, ref reg_INIDISP, 0x8F);
        oam_next_ptr = 0;
        Sprites.ClearOamExt();
        Sprites.ClearUnusedOam();
        nmi_copy_samus_halves = 0;
        nmi_copy_samus_top_half_src = 0;
        nmi_copy_samus_bottom_half_src = 0;
        InitializeCpuIoRegs();
        WriteReg(OBSEL, ref reg_OBSEL, 3);
        WriteReg(OAMADDL, ref Lo(ref reg_OAMaddr_UNUSED), 0);
        WriteReg(OAMADDH, ref Hi(ref reg_OAMaddr_UNUSED), 0x80);
        WriteReg(OAMDATA, 0);
        WriteReg(OAMDATA, 0);
        WriteReg(BGMODE, ref reg_BGMODE, 1);
        WriteReg(MOSAIC, ref reg_MOSAIC, 0);
        BackgroundRegs(0, 0, 0, 0);
        WindowRegs(0);
        WriteReg(TM, ref reg_TM, 0x10);
        WriteReg(TMW, ref reg_TMW, 0);
        WriteReg(TS, ref reg_TS, 0);
        WriteReg(TSW, ref reg_TSW, 0);
        WriteReg(CGWSEL, ref next_gameplay_CGWSEL, 0);
        WriteReg(CGADSUB, ref next_gameplay_CGADSUB, 0);
        WriteReg(COLDATA, 0xE0);
        reg_COLDATA[0] = 0x20;
        reg_COLDATA[1] = 0x40;
        reg_COLDATA[2] = 0x80;
        WriteReg(SETINI, ref reg_SETINI, 0);
        Decompress.ToMem(0x9580D8, g_ram + 0x15000);
        Nmi.CopyToVram(0x7f5000, 0x6000, 0x4000);
        reg_INIDISP = 0x80;
        new Span<ushort>(RomPtr(TitlePalette), 256).CopyTo(new Span<ushort>(palette_buffer, 256));
        Nmi.EnableNMI();
        screen_fade_delay = 1;
        screen_fade_counter = 1;
    }
}
