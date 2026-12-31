// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class GameCode
{
    private static ushort* g_off_938413 => (ushort*)RomPtr(0x938413);
    private static ref ProjectileDamagesAndInstrPtr g_stru_938679 => ref *(ProjectileDamagesAndInstrPtr*)RomPtr(0x938679);
    private static ref ProjectileDamagesAndInstrPtr g_stru_938691 => ref *(ProjectileDamagesAndInstrPtr*)RomPtr(0x938691);
    private static ref ProjectileDamagesAndInstrPtr kProjInstrList_Explosion => ref *(ProjectileDamagesAndInstrPtr*)RomPtr(0x938681);
    private static ushort* kProjectileData_ChargedBeams => (ushort*)RomPtr(0x9383D9);
    private static ushort* kProjectileData_NonBeams => (ushort*)RomPtr(0x9383F1);
    private static ushort* kProjectileData_UnchargedBeams => (ushort*)RomPtr(0x9383C1);
    private static ushort* kRunInstrForSuperMissile => (ushort*)RomPtr(0x93842B);
    private static ushort* kShinesparkEchoSpazer_ProjectileData => (ushort*)RomPtr(0x938403);

    public static void InitializeProjectile(ushort k)  // 0x938000
    {
        int v1 = k >> 1;
        int r18 = projectile_dir[v1] & 0xF;
        ushort v2 = projectile_type[v1];
        ushort v3;
        if ((v2 & 0xF00) != 0)
            v3 = kProjectileData_NonBeams[(byte)(v2 >> 8) & 0xF];
        else if ((v2 & 0x10) != 0)
            v3 = kProjectileData_ChargedBeams[projectile_type[v1] & 0xF];
        else
            v3 = kProjectileData_UnchargedBeams[projectile_type[v1] & 0xF];
        ProjectileDataTable* PD = get_ProjectileDataTable(v3);
        if (Sign16(PD->damage))
            InvalidInterrupt_Crash();
        projectile_damage[v1] = PD->damage;
        ushort v7 = PD->instr_ptrs[r18];
        projectile_bomb_instruction_ptr[v1] = v7;
        byte* v8 = RomPtr(0x93, v7);
        projectile_x_radius[v1] = v8[4];
        projectile_y_radius[v1] = v8[5];
        projectile_bomb_instruction_timers[v1] = 1;
    }

    public static void InitializeInstrForSuperMissile(ushort v0)  // 0x938071
    {
        int v1 = v0 >> 1;
        byte* v3 = RomPtr(0x93, kRunInstrForSuperMissile[(byte)(projectile_type[v1] >> 8) & 0xF]);
        ushort v4 = Word(v3);
        projectile_damage[v1] = v4;
        if (Sign16(v4))
            InvalidInterrupt_Crash();
        projectile_bomb_instruction_ptr[v1] = Word(v3 + 2);
        projectile_bomb_instruction_timers[v1] = 1;
    }

    public static void InitializeInstrForMissile(ushort v0)  // 0x9380A0
    {
        int v1 = v0 >> 1;
        byte* v3 = RomPtr(0x93, kProjectileData_NonBeams[(byte)(projectile_type[v1] >> 8) & 0xF]);
        ushort v4 = Word(v3);
        projectile_damage[v1] = Word(v3);
        if (Sign16(v4))
            InvalidInterrupt_Crash();
        projectile_bomb_instruction_ptr[v1] = Word(v3 + 2);
        projectile_bomb_instruction_timers[v1] = 1;
    }

    public static void KillProjectileInner(ushort k)  // 0x9380CF
    {
        int v1 = k >> 1;
        if ((projectile_type[v1] & 0xF00) != 0)
        {
            if (cinematic_function == 0)
                QueueSfx2_Max6(7);
            ushort v2 = projectile_type[v1];
            projectile_type[v1] = (ushort)(v2 & 0xF0FF | 0x800);
            if ((v2 & 0x200) != 0)
            {
                projectile_bomb_instruction_ptr[v1] = (ushort)(g_stru_938691.damages >> 16);
                earthquake_type = Code(0x938125, 20);
                earthquake_timer = Code(0x93812B, 30);
            }
            else
                projectile_bomb_instruction_ptr[v1] = *(Ptr(ref g_stru_938679.instr_ptr) + 1);
            if (!Sign16(cooldown_timer - 21))
                cooldown_timer = 20;
        }
        else
        {
            projectile_type[v1] = (ushort)(projectile_type[v1] & 0xF0FF | 0x700);
            projectile_bomb_instruction_ptr[v1] = (ushort)(g_stru_938679.damages >> 16);
            QueueSfx2_Max6(0xC);
        }
        projectile_bomb_instruction_timers[v1] = 1;
        projectile_damage[v1] = 8;
    }

    public static void InitializeBombExplosion(ushort k)  // 0x93814E
    {
        int v1 = k >> 1;
        projectile_bomb_instruction_ptr[v1] = (ushort)(kProjInstrList_Explosion.damages >> 16);
        projectile_bomb_instruction_timers[v1] = 1;
    }

    public static void InitializeShinesparkEchoOrSpazerSba(ushort k)  // 0x938163
    {
        int v1 = k >> 1;
        int r18 = projectile_dir[v1] & 0xF;
        ProjectileDataTable* PD = get_ProjectileDataTable(kShinesparkEchoSpazer_ProjectileData[(byte)projectile_type[v1] - 34]);
        projectile_damage[v1] = PD->damage;
        if (Sign16(PD->damage))
            InvalidInterrupt_Crash();
        projectile_bomb_instruction_ptr[v1] = PD->instr_ptrs[r18];
        projectile_bomb_instruction_timers[v1] = 1;
    }

    public static void InitializeSbaProjectile(ushort k)  // 0x9381A4
    {
        int v1 = k >> 1;
        byte* v2 = RomPtr(0x93, g_off_938413[projectile_type[v1] & 0xF]);
        ushort v3 = Word(v2);
        projectile_damage[v1] = v3;
        if (Sign16(v3))
            InvalidInterrupt_Crash();
        projectile_bomb_instruction_ptr[v1] = Word(v2 + 2);
        projectile_bomb_instruction_timers[v1] = 1;
    }

    public static ushort ProjectileInsts_GetValue(ushort k)  // 0x9381D1
    {
        int ip = projectile_bomb_instruction_ptr[k >> 1];
        int delta = projectile_bomb_instruction_timers[k >> 1] == 1 && !Sign16(get_ProjectileInstr((ushort)ip)->timer) ? 0 : -8;
        return get_ProjectileInstr((ushort)(ip + delta))->field_6;
    }

    public static ushort CallProj93Instr(uint ea, ushort j, ushort k)
    {
        switch (ea)
        {
            case Fn.Proj93Instr_Delete: return Proj93Instr_Delete(j, k);
            case Fn.Proj93Instr_Goto: return Proj93Instr_Goto(j, k);
            default: return (ushort)(Unreachable() ? 1 : 0);
        }
    }

    public static void RunProjectileInstructions()  // 0x9381E9
    {
        ProjectileInstr* PI;
        ushort v0 = projectile_index;
        int v1 = projectile_index >> 1;
        if (projectile_bomb_instruction_timers[v1]-- == 1)
        {
            ushort v3 = projectile_bomb_instruction_ptr[v1];
            while (true)
            {
                PI = get_ProjectileInstr(v3);
                if ((PI->timer & 0x8000) == 0)
                    break;
                v3 = CallProj93Instr((uint)(PI->timer | 0x930000), v0, (ushort)(v3 + 2));
                if (v3 == 0)
                    return;
            }
            projectile_bomb_instruction_timers[v1] = PI->timer;
            projectile_spritemap_pointers[v1] = PI->spritemap_ptr;
            projectile_x_radius[v1] = PI->x_radius;
            projectile_y_radius[v1] = PI->y_radius;
            projectile_bomb_instruction_ptr[v1] = (ushort)(v3 + 8);
        }
    }

    public static ushort Proj93Instr_Delete(ushort k, ushort j)  // 0x93822F
    {
        ClearProjectile(k);
        return 0;
    }

    public static ushort Proj93Instr_Goto(ushort k, ushort j)  // 0x938239
    {
        return *(ushort*)RomPtr(0x93, j);
    }

    public static void DrawPlayerExplosions2()  // 0x938254
    {
        ushort v0 = 8;
        ushort r18;
        ushort r20;
        projectile_index = 8;
        do
        {
            int v1 = v0 >> 1;
            if (projectile_bomb_instruction_ptr[v1] == 0)
                goto LABEL_25;
            ushort v2;
            ushort v3;
            v2 = projectile_type[v1];
            if (SharedCode.Has(HackRule.SteadyShots) || (v2 & (kProjectileType_TypeMask | 0x10)) != 0)
            {
                if (!Sign16((v2 & 0xF00) - 768))
                    goto LABEL_25;
            }
            else if ((v2 & 0xC) != 0)
            {
                if ((v0 & 2) != 0)
                {
                    if ((nmi_frame_counter_word & 2) == 0)
                        goto LABEL_25;
                }
                else if ((nmi_frame_counter_word & 2) != 0)
                    goto LABEL_25;
            }
            else if ((v0 & 2) != 0)
            {
                if ((nmi_frame_counter_word & 1) != 0)
                    goto LABEL_25;
            }
            else if ((nmi_frame_counter_word & 1) == 0)
                goto LABEL_25;
            if ((ceres_status & 0x8000) == 0)
            {
                r20 = (ushort)(projectile_x_pos[v1] - layer1_x_pos);
                v3 = (ushort)(projectile_y_pos[v1] - layer1_y_pos);
                r18 = v3;
            }
            else
            {
                Point16U pt = CalcExplosion_Mode7(v0);
                v3 = r18 = pt.y;   // sm leaves r18 unset
                r20 = pt.x;
            }
            if ((v3 & 0xFF00) == 0 && (projectile_spritemap_pointers[v1] & 0x8000) != 0)
                DrawProjectileSpritemap(v0, r20, r18);
            v0 = projectile_index;
        LABEL_25:
            v0 -= 2;
            projectile_index = v0;
        }
        while ((v0 & 0x8000) == 0);
        Samus_DrawShinesparkCrashEchoProjectiles();
        HandleProjectileTrails();
    }

    public static void DrawBombAndProjectileExplosions()  // 0x93834D
    {
        ushort v0 = 0;
        ushort v2 = 0;
        ushort r18 = 0;
        ushort r20 = 0;
        int v1 = 0;
        ushort v3 = 0;
        v0 = 18;
        projectile_index = 18;
        do
        {
            v1 = v0 >> 1;
            if (projectile_bomb_instruction_ptr[v1] == 0 || (short)((projectile_type[v1] & 0xF00) - 768) < 0)
                goto LABEL_16;
            if (!((projectile_type[v1] & 0xF00) == 768))
                goto end_1;
            if (projectile_variables[v1] == 0)
                goto LABEL_16;
        LABEL_9:
            ;
            v3 = (ushort)(projectile_x_pos[v1] - layer1_x_pos);
            r20 = v3;
            if (!Sign16(v3 - 304 - View.ReachRight) || Sign16(v3 + 48 + View.ReachLeft))
                goto LABEL_16;
            v2 = (ushort)(projectile_y_pos[v1] - layer1_y_pos);
            r18 = v2;
            goto LABEL_12;
        end_1:
            ;
            if ((projectile_type[v1] & 0xF00) == 1280 || (ceres_status & 0x8000) == 0)
                goto LABEL_9;
            Point16U pt = CalcExplosion_Mode7(v0);
            r20 = pt.x;
            v2 = r18 = pt.y;   // sm leaves them unset
        LABEL_12:
            if ((v2 & 0xFF00) != 0)
            { }
            else
                DrawProjectileSpritemap(v0, r20, r18);
            v0 = projectile_index;
        LABEL_16:
            v0 -= 2;
            projectile_index = v0;
        }
        while ((v0 & 0x8000) == 0);
    }
}
