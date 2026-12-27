using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>The vertical blank: what the frame prepared goes to the picture chip (bank 80).</summary>
public static unsafe class Nmi
{
    public static void EnableNMI() => WriteReg(NMITIMEN, ref reg_NMITIMEN, (byte)(reg_NMITIMEN | 0x80));  // 0x80834B

    /// <summary>For functions that take several frames: true the first time, false when the next frame comes back to it.</summary>
    public static bool WaitForNMI_Async()  // 0x808338
    {
        if (coroutine_completion_flags != 0)
        {
            coroutine_completion_flags = 0;
            return false;
        }
        waiting_for_nmi = 1;
        coroutine_completion_flags = 1;
        return true;
    }

    public static void Vector_NMI()  // 0x809583
    {
        if (waiting_for_nmi != 0)
        {
            UpdatePalettesAndOam();
            View.SendSprites();
            TransferSamusToVram();
            ProcessAnimtilesVramTransfers();
            UpdateIoRegisters();
            for (int i = 0; i < 6; i++)
                if (hdma_object_channels_bitmask[i] != 0)
                    WriteRegWord((byte)hdma_object_bank_slot[i] + A1T0L, hdma_object_table_pointers[i]);
            if (reg_BGMODE == 7 || reg_BGMODE_fake == 7)
                ProcessMode7Queue();
            ProcessVramWriteQueue();
            ProcessVramReadQueue();
            WriteReg(HDMAEN, reg_HDMAEN);
            waiting_for_nmi = 0;
            nmi_frames_missed = 0;
            ++nmi_frame_counter_byte;
            ++nmi_frame_counter_word;
        }
        else if (++nmi_frames_missed >= nmi_frames_missed_max)
            nmi_frames_missed_max = nmi_frames_missed;
        ++nmi_frame_counter_including_lag;
    }

    /// <summary>Sets up a copy to the picture chip; writing MDMAEN then makes it.</summary>
    public static void SetupDmaTransfer(int channel, byte control, byte target, uint from, ushort size)  // 0x8091A9
    {
        int at = channel * 16;
        WriteRegWord(at + DMAP0, control | target << 8);
        WriteRegWord(at + A1T0L, (ushort)from);
        WriteReg(at + A1B0, (int)(from >> 16));
        WriteRegWord(at + DAS0L, size);
    }

    private static void UpdatePalettesAndOam()  // 0x80933A
    {
        WriteRegWord(DMAP0, 0x400);
        WriteRegWord(A1T0L, Addr16(oam_ent));
        WriteReg(A1B0, 0);
        WriteRegWord(DAS0L, 0x220);
        WriteRegWord(OAMADDL, 0);
        WriteRegWord(DMAP1, 0x2200);
        WriteRegWord(A1T1L, Addr16(palette_buffer));
        WriteReg(A1B1, 0x7E);
        WriteRegWord(DAS1L, 0x200);
        WriteReg(CGADD, 0);
        WriteReg(MDMAEN, 3);
    }

    private static void TransferSamusToVram()  // 0x809376
    {
        WriteReg(VMAIN, 0x80);
        if ((byte)nmi_copy_samus_halves != 0)
            CopyHalf(nmi_copy_samus_top_half_src, 0x6000);
        if (nmi_copy_samus_halves >> 8 != 0)
            CopyHalf(nmi_copy_samus_bottom_half_src, 0x6080);

        static void CopyHalf(ushort tiles, ushort to)
        {
            byte* p = RomPtr(0x92, tiles);   // address and bank, size of the first row, size of the second
            ushort from = Word(p), size1 = Word(p + 3), size2 = Word(p + 5);
            WriteRegWord(VMADDL, to);
            WriteRegWord(DMAP1, 0x1801);
            WriteRegWord(A1T1L, from);
            WriteReg(A1B1, p[2]);
            WriteRegWord(DAS1L, size1);
            WriteReg(MDMAEN, 2);
            WriteRegWord(VMADDL, to + 0x100);
            WriteRegWord(A1T1L, from + size1);
            if (size2 != 0)
            {
                WriteRegWord(DAS1L, size2);
                WriteReg(MDMAEN, 2);
            }
        }
    }

    private static void ProcessAnimtilesVramTransfers()  // 0x809416
    {
        if (!Sign16(animtiles_enable_flag))
            return;
        for (int i = 5; i >= 0; i--)
        {
            if (animtiles_ids[i] == 0 || animtiles_src_ptr[i] == 0)
                continue;
            WriteRegWord(A1T0L, animtiles_src_ptr[i]);
            WriteReg(A1B0, 0x87);
            WriteRegWord(DMAP0, 0x1801);
            WriteRegWord(DAS0L, animtiles_sizes[i]);
            WriteRegWord(VMADDL, animtiles_vram_ptr[i]);
            WriteReg(VMAIN, 0x80);
            WriteReg(MDMAEN, 1);
            animtiles_src_ptr[i] = 0;
        }
    }

    private static void UpdateIoRegisters()  // 0x8091EE
    {
        WriteReg(NMITIMEN, reg_NMITIMEN);
        WriteReg(INIDISP, reg_INIDISP);
        WriteReg(OBSEL, reg_OBSEL);
        WriteReg(BGMODE, reg_BGMODE);
        WriteReg(MOSAIC, reg_MOSAIC);
        WriteReg(BG1SC, reg_BG1SC);
        WriteReg(BG2SC, reg_BG2SC);
        WriteReg(BG3SC, reg_BG3SC);
        WriteReg(BG4SC, reg_BG4SC);
        WriteReg(BG12NBA, reg_BG12NBA);
        WriteReg(BG34NBA, reg_BG34NBA);
        WriteReg(M7SEL, reg_M7SEL);
        WriteReg(W12SEL, reg_W12SEL);
        WriteReg(W34SEL, reg_W34SEL);
        WriteReg(WOBJSEL, reg_WOBJSEL);
        WriteReg(WH0, reg_WH0);
        WriteReg(WH1, reg_WH1);
        WriteReg(WH2, reg_WH2);
        WriteReg(WH3, reg_WH3);
        WriteReg(WBGLOG, reg_WBGLOG);
        WriteReg(WOBJLOG, reg_WOBJLOG);
        gameplay_TM = reg_TM;
        WriteReg(TM, reg_TM);
        WriteReg(TMW, reg_TMW);
        WriteReg(TS, reg_TS);
        WriteReg(TSW, reg_TSW);
        WriteReg(CGWSEL, reg_CGWSEL);
        WriteReg(CGADSUB, reg_CGADSUB);
        gameplay_CGWSEL = next_gameplay_CGWSEL;
        gameplay_CGADSUB = next_gameplay_CGADSUB;
        for (int i = 0; i < 3; i++)
            WriteReg(COLDATA, reg_COLDATA[i]);
        WriteReg(SETINI, reg_SETINI);
        Twice(BG1HOFS, reg_BG1HOFS);
        Twice(BG1VOFS, reg_BG1VOFS);
        Twice(BG2HOFS, reg_BG2HOFS);
        Twice(BG2VOFS, reg_BG2VOFS);
        Twice(BG3HOFS, reg_BG3HOFS);
        Twice(BG3VOFS, reg_BG3VOFS);
        Twice(BG4HOFS, reg_BG4HOFS);
        Twice(BG4VOFS, reg_BG4VOFS);
        Hi(ref hdma_data_table_in_ceres) = reg_BGMODE_fake;
        if ((reg_BGMODE & 7) == 7 || (reg_BGMODE_fake & 7) == 7)
        {
            Twice(M7A, reg_M7A);
            Twice(M7B, reg_M7B);
            Twice(M7C, reg_M7C);
            Twice(M7D, reg_M7D);
            Twice(M7X, reg_M7X);
            Twice(M7Y, reg_M7Y);
        }

        static void Twice(int reg, ushort value)
        {
            WriteReg(reg, value);
            WriteReg(reg, value >> 8);
        }
    }

    // ---- Mode 7: a list of copies to video memory (7 or 9 bytes each) made in the blank ----

    public static void QueueMode7Transfers(int bank, ushort list)  // 0x808B4F
    {
        byte* p = RomPtr(bank, list), queue = g_ram + 0x2D0, to = queue + mode7_vram_write_queue_tail;
        while (true)
        {
            int size = (*p & 0x80) != 0 ? 9 : (*p & 0x40) != 0 ? 7 : 0;
            if (size == 0)
                break;
            to[size] = 0;
            new Span<byte>(p, size).CopyTo(new Span<byte>(to, size));
            p += size;
            to += size;
        }
        mode7_vram_write_queue_tail = (ushort)(to - queue);
    }

    private static void ProcessMode7Queue()  // 0x808BBA
    {
        if (mode7_vram_write_queue_tail == 0)
            return;
        for (byte* p = g_ram + 0x2D0; ;)
        {
            byte tag = *p;
            bool toVram = (tag & 0x80) != 0;
            if (!toVram && (tag & 0x40) == 0)
                break;
            WriteReg(DMAP1, tag & 0x1F);
            WriteRegWord(A1T1L, Word(p + 1));
            WriteReg(A1B1, p[3]);
            WriteRegWord(DAS1L, Word(p + 4));
            if (toVram)
            {
                WriteReg(BBAD1, (tag & 0x40) != 0 ? 0x19 : 0x18);
                WriteRegWord(VMADDL, Word(p + 6));
                WriteReg(VMAIN, p[8]);
            }
            else
            {
                WriteReg(BBAD1, 0x22);
                WriteReg(CGADD, p[6]);
            }
            WriteReg(MDMAEN, 2);
            p += toVram ? 9 : 7;
        }
        Clear(0x2D0, 2);
        mode7_vram_write_queue_tail = 0;
    }

    // ---- The other copies ----

    /// <summary>Copies to the picture chip now: only with the picture off.</summary>
    public static void CopyToVram(uint from, ushort to, ushort size)
    {
        WriteReg(VMADDL, to);
        WriteReg(VMADDH, to >> 8);
        WriteReg(VMAIN, 0x80);
        SetupDmaTransfer(1, 1, 0x18, from, size);
        WriteReg(MDMAEN, 2);
    }

    /// <summary>Copies to the picture chip in the next vertical blank.</summary>
    public static void QueueCopyToVram(uint from, ushort to, ushort size)
    {
        var e = (VramWriteEntry*)(g_ram + 0xD0 + vram_write_queue_tail);
        e->size = size;
        e->src.addr = (ushort)from;
        e->src.bank = (byte)(from >> 16);
        e->vram_dst = to;
        vram_write_queue_tail += 7;
    }

    internal static void ProcessVramWriteQueue()  // 0x808C83
    {
        if (vram_write_queue_tail != 0)
        {
            byte* queue = g_ram + 0xD0;
            ((VramWriteEntry*)(queue + vram_write_queue_tail))->size = 0;
            WriteRegWord(DMAP1, 0x1801);
            for (var e = (VramWriteEntry*)queue; e->size != 0; e++)
            {
                WriteRegWord(DAS1L, e->size);
                WriteRegWord(A1T1L, e->src.addr);
                WriteReg(A1B1, e->src.bank);
                WriteRegWord(VMAIN, Sign16(e->vram_dst) ? 0x81 : 0x80);
                WriteRegWord(VMADDL, e->vram_dst);
                WriteReg(MDMAEN, 2);
            }
        }
        vram_write_queue_tail = 0;

        // The column of blocks that scrolls in at the side
        WriteReg(VMAIN, 0x81);
        if ((byte)bg1_update_col_enable != 0)
        {
            Lo(ref bg1_update_col_enable) = 0;
            CopyStrip(1, bg1_update_col_unwrapped_dst, bg1_update_col_unwrapped_size,
                Addr16(bg1_column_update_tilemap_left_halves), Addr16(bg1_column_update_tilemap_right_halves),
                bg1_update_col_wrapped_dst, bg1_update_col_wrapped_size, bg1_update_col_wrapped_left_src, bg1_update_col_wrapped_right_src);
        }
        if ((byte)bg2_update_col_enable != 0)
        {
            Lo(ref bg2_update_col_enable) = 0;
            CopyStrip(1, bg2_update_col_unwrapped_dst, bg2_update_col_unwrapped_size,
                Addr16(bg2_column_update_tilemap_left_halves), Addr16(bg2_column_update_tilemap_right_halves),
                bg2_update_col_wrapped_dst, bg2_update_col_wrapped_size, bg2_update_col_wrapped_left_src, bg2_update_col_wrapped_right_src);
        }

        // The row that scrolls in at the top or bottom
        WriteReg(VMAIN, 0x80);
        if ((byte)bg1_update_row_enable != 0)
        {
            Lo(ref bg1_update_row_enable) = 0;
            CopyStrip(0x20, bg1_update_row_unwrapped_dst, bg1_update_row_unwrapped_size,
                Addr16(bg1_column_update_tilemap_top_halves), Addr16(bg1_column_update_tilemap_bottom_halves),
                bg1_update_row_wrapped_dst, bg1_update_row_wrapped_size, bg1_update_row_wrapped_top_src, bg1_update_row_wrapped_bottom_src);
        }
        if ((byte)bg2_update_row_enable != 0)
        {
            Lo(ref bg2_update_row_enable) = 0;
            CopyStrip(0x20, bg2_update_row_unwrapped_dst, bg2_update_row_unwrapped_size,
                Addr16(bg2_column_update_tilemap_top_halves), Addr16(bg2_column_update_tilemap_bottom_halves),
                bg2_update_row_wrapped_dst, bg2_update_row_wrapped_size, bg2_update_row_wrapped_top_src, bg2_update_row_wrapped_bottom_src);
        }
    }

    /// <summary>
    /// A strip of blocks, two tiles wide: each half is a copy, and again for the part past the tilemap's edge.
    /// </summary>
    /// <param name="next">From the first half to the second: 1 (a column, added) or 0x20 (a row, or-ed).</param>
    private static void CopyStrip(int next, ushort to, ushort size, ushort from1, ushort from2,
        ushort wrappedTo, ushort wrappedSize, ushort wrappedFrom1, ushort wrappedFrom2)  // 0x808CD8, 0x808DAC
    {
        WriteRegWord(VMADDL, to);
        WriteRegWord(DMAP1, 0x1801);
        WriteRegWord(A1T1L, from1);
        WriteReg(A1B1, 0x7E);
        WriteRegWord(DAS1L, size);
        WriteReg(MDMAEN, 2);
        WriteRegWord(VMADDL, Second(to));
        WriteRegWord(DAS1L, size);
        WriteRegWord(A1T1L, from2);
        WriteReg(MDMAEN, 2);
        WriteRegWord(A1T1L, wrappedFrom1);
        if (wrappedSize == 0)
            return;
        WriteRegWord(DAS1L, wrappedSize);
        WriteRegWord(VMADDL, wrappedTo);
        WriteReg(MDMAEN, 2);
        WriteRegWord(VMADDL, Second(wrappedTo));
        WriteRegWord(DAS1L, wrappedSize);
        WriteRegWord(A1T1L, wrappedFrom2);
        WriteReg(MDMAEN, 2);

        int Second(ushort first) => next == 1 ? first + 1 : first | next;
    }

    private static void ProcessVramReadQueue()  // 0x808EA2
    {
        if ((byte)vram_read_queue_tail == 0)
            return;
        ((byte*)vram_read_queue)[(byte)vram_read_queue_tail] = 0;
        WriteReg(VMAIN, 0x80);
        for (VramReadQueueEnt* e = vram_read_queue; e->vram_target != 0; e++)
        {
            WriteRegWord(VMADDL, e->vram_target);
            ReadRegWord(RDVRAML);
            WriteRegWord(DMAP1, e->dma_parameters);
            WriteRegWord(A1T1L, e->src.addr);
            WriteRegWord(A1T1H, e->src.addr >> 8 | e->src.bank << 8);
            WriteRegWord(DAS1L, e->size);
            WriteRegWord(DAS10, 0);
            WriteRegWord(A2A1H, 0);
            WriteReg(MDMAEN, 2);
        }
        Lo(ref vram_read_queue_tail) = 0;
    }
}
