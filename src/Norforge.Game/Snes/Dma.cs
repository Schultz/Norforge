namespace Norforge.Snes;

/// <summary>
/// The eight channels that copy between memory and the picture chip: at once (DMA), or a few bytes before each line of
/// the picture (HDMA), from a table that says for how many lines.
/// </summary>
public sealed class Dma(Dma.IBus bus)
{
    /// <summary>What the channels copy between: the whole of the memory, and registers 0x2100 to 0x21FF.</summary>
    public interface IBus
    {
        byte Read(int address);
        void Write(int address, byte value);
        byte ReadChip(byte register);
        void WriteChip(byte register, byte value);
    }

    private sealed class Channel
    {
        public byte Control = 0xff, Register = 0xff, Bank = 0xff, IndirectBank = 0xff, Lines = 0xff, Unused = 0xff;
        public ushort Address = 0xffff, Size = 0xffff, Table = 0xffff;   // Size: with HDMA, the indirect address
        public bool Hdma, Over, Transfers;

        public int Mode => Control & 7;
        public int Step => (Control & 0x18) switch { 0 => 1, 0x10 => -1, _ => 0 };
        public bool Indirect => (Control & 0x40) != 0;
        public bool FromChip => (Control & 0x80) != 0;
    }

    // For each mode: the registers that its bytes go to, after the channel's own
    private static readonly byte[][] s_registers = [[0, 0, 0, 0], [0, 1, 0, 1], [0, 0, 0, 0], [0, 0, 1, 1], [0, 1, 2, 3], [0, 1, 0, 1], [0, 0, 0, 0], [0, 0, 1, 1]];
    private static readonly byte[] s_lengths = [1, 2, 2, 4, 4, 4, 2, 4];   // of a line's transfer

    private readonly Channel[] _channels = [new(), new(), new(), new(), new(), new(), new(), new()];

    /// <summary>Registers 0x4300 to 0x437F.</summary>
    public byte Read(int register)
    {
        Channel c = _channels[register >> 4 & 7];
        return (byte)((register & 0xf) switch
        {
            0 => c.Control,
            1 => c.Register,
            2 => c.Address,
            3 => c.Address >> 8,
            4 => c.Bank,
            5 => c.Size,
            6 => c.Size >> 8,
            7 => c.IndirectBank,
            8 => c.Table,
            9 => c.Table >> 8,
            0xa => c.Lines,
            0xb or 0xf => c.Unused,
            _ => 0,
        });
    }

    public void Write(int register, byte value)
    {
        Channel c = _channels[register >> 4 & 7];
        switch (register & 0xf)
        {
            case 0: c.Control = value; break;
            case 1: c.Register = value; break;
            case 2: c.Address = Low(c.Address, value); break;
            case 3: c.Address = High(c.Address, value); break;
            case 4: c.Bank = value; break;
            case 5: c.Size = Low(c.Size, value); break;
            case 6: c.Size = High(c.Size, value); break;
            case 7: c.IndirectBank = value; break;
            case 8: c.Table = Low(c.Table, value); break;
            case 9: c.Table = High(c.Table, value); break;
            case 0xa: c.Lines = value; break;
            case 0xb or 0xf: c.Unused = value; break;
        }
        static ushort Low(ushort was, byte value) => (ushort)(was & 0xff00 | value);
        static ushort High(ushort was, byte value) => (ushort)(was & 0xff | value << 8);
    }

    /// <summary>Copies now, with the channels whose bits are set.</summary>
    public void Start(byte channels)
    {
        for (int i = 0; i < 8; i++)
        {
            if ((channels >> i & 1) == 0)
                continue;
            Channel c = _channels[i];
            byte[] registers = s_registers[c.Mode];
            int n = 0;
            do   // a size of 0 is 65536
            {
                Copy(c, c.Bank << 16 | c.Address, registers[n++ & 3]);
                c.Address += (ushort)c.Step;
            }
            while (--c.Size != 0);
        }
    }

    /// <summary>The channels to use during the picture.</summary>
    public void EnableHdma(byte channels)
    {
        for (int i = 0; i < 8; i++)
            _channels[i].Hdma = (channels >> i & 1) != 0;
    }

    /// <summary>Before the picture: each table from its start.</summary>
    public void BeginPicture()
    {
        foreach (Channel c in _channels)
        {
            c.Transfers = c.Hdma;
            c.Over = false;
            if (!c.Hdma)
                continue;
            c.Table = c.Address;
            c.Lines = NextOfTable(c);
            c.Over = c.Lines == 0;
            if (!c.Over && c.Indirect)
                c.Size = (ushort)(NextOfTable(c) | NextOfTable(c) << 8);
        }
    }

    /// <summary>After each line of the picture.</summary>
    public void EndLine()
    {
        foreach (Channel c in _channels)
        {
            if (!c.Hdma || c.Over)
                continue;
            if (c.Transfers)
            {
                byte[] registers = s_registers[c.Mode];
                for (int i = 0; i < s_lengths[c.Mode]; i++)
                    Copy(c, c.Indirect ? c.IndirectBank << 16 | c.Size++ : c.Bank << 16 | c.Table++, registers[i]);
            }
            c.Lines--;
            c.Transfers = (c.Lines & 0x80) != 0;   // set: again on each line
            if ((c.Lines & 0x7f) != 0)
                continue;
            c.Lines = NextOfTable(c);
            if (c.Indirect)
                c.Size = (ushort)(NextOfTable(c) | NextOfTable(c) << 8);
            c.Over = c.Lines == 0;
            c.Transfers = true;
        }
    }

    private byte NextOfTable(Channel c) => bus.Read(c.Bank << 16 | c.Table++);

    private void Copy(Channel c, int address, byte register)
    {
        register += c.Register;
        if (c.FromChip)
            bus.Write(address, bus.ReadChip(register));
        else
            bus.WriteChip(register, bus.Read(address));
    }
}
