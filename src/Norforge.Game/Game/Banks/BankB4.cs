// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static ushort* kCreateSprite_Ilists => (ushort*)RomPtr(0xB4BDA8);

    public static ushort CreateSpriteAtPos(ushort x_r18, ushort y_r20, ushort ilist_r22, ushort pal_r24)  // 0xB4BC26
    {
        int v0 = 62;
        while (sprite_instr_list_ptrs[v0 >> 1] != 0)
        {
            v0 -= 2;
            if ((v0 & 0x8000) != 0)
                return 0xffff;
        }
        int v1 = v0 >> 1;
        sprite_palettes[v1] = 0;
        sprite_x_subpos[v1] = 0;
        sprite_y_subpos[v1] = 0;
        sprite_disable_flag[v1] = 0;
        sprite_x_pos[v1] = x_r18;
        sprite_y_pos[v1] = y_r20;
        sprite_palettes[v1] = pal_r24;
        ushort v2 = kCreateSprite_Ilists[ilist_r22];
        sprite_instr_list_ptrs[v1] = v2;
        sprite_instr_timer[v1] = *(ushort*)RomPtr(0xB4, v2);
        return (ushort)v0;
    }

    public static void CallSpriteObjectInstr(uint ea)
    {
        switch (ea)
        {
            case Fn.SpriteObject_Instr_RepeatLast: SpriteObject_Instr_RepeatLast(); return;
            case Fn.SpriteObject_Instr_Terminate: SpriteObject_Instr_Terminate(); return;
            case Fn.SpriteObject_Instr_Goto: SpriteObject_Instr_Goto(); return;
            default: Unreachable(); break;
        }
    }

    public static void HandleSpriteObjects()  // 0xB4BC82
    {
        ushort v1 = 0;
        int v0 = 0;
        ushort v3 = 0;
        if ((debug_time_frozen_for_enemies | time_is_frozen_flag) != 0)
            return;
        sprite_object_index = 62;
        do
        {
            v0 = sprite_object_index >> 1;
            if (sprite_instr_list_ptrs[v0] == 0 || (sprite_disable_flag[v0] & 1) != 0)
                continue;
            v1 = sprite_instr_timer[v0];
            if (!Sign16(v1))
                goto end_1;
        BREAKLABEL:
            CallSpriteObjectInstr((uint)(v1 | 0xB40000));
            continue;
        end_1:
            ;
            sprite_instr_timer[v0] = (ushort)(v1 - 1);
            if (v1 == 1)
            {
                v3 = (ushort)(sprite_instr_list_ptrs[v0] + 4);
                sprite_instr_list_ptrs[v0] = v3;
                v1 = *(ushort*)RomPtr(0xB4, v3);
                if (Sign16(v1))
                    goto BREAKLABEL;
                sprite_instr_timer[sprite_object_index >> 1] = v1;
            }
        }
        while (!Sign16(sprite_object_index -= 2));
    }

    public static void SpriteObject_Instr_RepeatLast()  // 0xB4BCF0
    {
        int v2 = sprite_object_index >> 1;
        sprite_instr_list_ptrs[v2] -= 4;
        sprite_instr_timer[v2] = 0x7FFF;
    }

    public static void SpriteObject_Instr_Terminate()  // 0xB4BD07
    {
        sprite_instr_list_ptrs[sprite_object_index >> 1] = 0;
    }

    public static void SpriteObject_Instr_Goto()  // 0xB4BD12
    {
        ushort v2 = Word(RomPtr(0xB4, sprite_instr_list_ptrs[sprite_object_index >> 1]) + 2);
        sprite_instr_list_ptrs[sprite_object_index >> 1] = v2;
        sprite_instr_timer[sprite_object_index >> 1] = Word(RomPtr(0xB4, v2));
    }

    public static void DrawSpriteObjects()  // 0xB4BD32
    {
        for (int i = 62; i >= 0; i -= 2)
        {
            int v1 = i >> 1;
            if (sprite_instr_list_ptrs[v1] != 0)
            {
                ushort x = (ushort)(sprite_x_pos[v1] - layer1_x_pos);
                if ((short)(x + 16 + View.ReachLeft) >= 0)
                    if (Sign16(x - 272 - View.ReachRight))
                    {
                        short y = (short)(sprite_y_pos[v1] - layer1_y_pos);
                        if (y >= 0)
                            if (Sign16(y - 272))
                            {
                                ushort r3 = (ushort)(sprite_palettes[v1] & 0xE00);
                                ushort r0 = (ushort)(sprite_palettes[v1] & 0x1FF);
                                byte* v3 = RomPtr(0xB4, sprite_instr_list_ptrs[v1]);
                                DrawSpritemapWithBaseTile(0xB4, Word(v3 + 2), x, (ushort)y, r3, r0);
                            }
                    }
            }
        }
    }

    public static void ClearSpriteObjects()  // 0xB4BD97
    {
        int v0 = 1022;
        do
        {
            sprite_instr_list_ptrs[v0 >> 1] = 0;
            v0 -= 2;
        }
        while (v0 != 0);
    }
}
