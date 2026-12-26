using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

/// <summary>Colors that go to black, or come from it, in 32 steps: some of them out while others come in (bank 8B).</summary>
/// <remarks>Works at 0x2000, on 256 colors: as shown, as they are when lit, then red, green and blue as they are now
/// (in 1/256) and the step of each.</remarks>
public static unsafe class PaletteFade
{
    /// <summary>So many colors from one on.</summary>
    public readonly record struct Colors(int From, int Count);

    private static ushort* Shown => tilemap_stuff;
    private static ushort* Lit => tilemap_stuff + 0x100;
    private static ushort* Now(int part) => tilemap_stuff + 0x200 + part * 0x100;
    private static ushort* Step(int part) => tilemap_stuff + 0x500 + part * 0x100;

    /// <summary>All the colors as they are when lit, and those that will come in black.</summary>
    public static void Start(ushort* lit, ReadOnlySpan<Colors> comingIn)  // 0x8B8C09, 0x8B8C5E
    {
        new Span<ushort>(lit, 256).CopyTo(new Span<ushort>(Lit, 256));
        for (int i = 0; i < 256; i++)
            for (int part = 0; part < 3; part++)
            {
                int value = Lit[i] >> part * 5 & 0x1F;
                Now(part)[i] = (ushort)(value << 8);
                Step(part)[i] = (ushort)(value << 3);
            }
        foreach (var (from, count) in comingIn)
        {
            new Span<ushort>(Lit + from, count).Clear();
            for (int part = 0; part < 3; part++)
                new Span<ushort>(Now(part) + from, count).Clear();
        }
        Show();
    }

    public static void Advance(ReadOnlySpan<Colors> comingIn, ReadOnlySpan<Colors> goingOut)
    {
        for (int part = 0; part < 3; part++)
        {
            foreach (var (from, count) in goingOut)  // 0x8B8C83
                for (int i = from; i < from + count; i++)
                    Now(part)[i] -= Step(part)[i];
            foreach (var (from, count) in comingIn)  // 0x8B8CB2
                for (int i = from; i < from + count; i++)
                    Now(part)[i] = (ushort)(Now(part)[i] + Step(part)[i] & 0x1FFF);
        }
        Show();
    }

    private static void Show()  // 0x8B8CEA
    {
        for (int i = 0; i < 256; i++)
            palette_buffer[i] = Shown[i] =
                (ushort)(Now(0)[i] >> 8 & 0x1F | Now(1)[i] >> 3 & 0x3E0 | Now(2)[i] << 2 & 0x7C00);
    }
}
