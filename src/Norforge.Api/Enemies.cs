using System.Reflection;
using Norforge.Api.Loading;
using Norforge.SuperMetroid;

namespace Norforge.Api;

/// <summary>
/// A kind of enemy: its number in the game (where the ROM describes it, 0xD6BF for a Fireflea). <see cref="Name"/> is the
/// one that sm's authors gave its code, the same for its variants. Doors, platforms and Samus's ship are "enemies" too.
/// </summary>
public readonly unsafe record struct EnemyKind(ushort Id)
{
    public string Name
    {
        get
        {
            if (!s_names.TryGetValue(Id, out string? name))
            {
                EnemyDef* d = Id >= 0x8000 ? (EnemyDef*)Rtl.RomPtr(0xA0, Id) : null;
                s_names[Id] = name = d != null && s_starts.TryGetValue((uint)(d->bank << 16 | d->ai_init), out string? found) ? found : $"{Id:X4}";
            }
            return name;
        }
    }
    public override string ToString() => Name;

    private static readonly Dictionary<ushort, string> s_names = [];
    // By the function that each kind starts with: Fireflea_Init...
    private static readonly Dictionary<uint, string> s_starts = typeof(Fn).GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f.Name.EndsWith("_Init") && f.GetRawConstantValue() is uint and >= 0xA00000 and < 0xB40000)
        .GroupBy(f => (uint)f.GetRawConstantValue()!).ToDictionary(g => g.Key, g => g.First().Name[..^"_Init".Length]);
}

/// <summary>One of the 32 places for enemies in the room. When it is gone, another may take its place.</summary>
public readonly unsafe record struct Enemy(int Index)
{
    internal const int Count = 32;
    private EnemyData* Data => (EnemyData*)(Rtl.g_ram + 0xF78) + Index;

    public bool Exists => Data->enemy_ptr != 0;
    public EnemyKind Kind => new(Data->enemy_ptr);
    public int X { get => Data->x_pos; set { Gameplay.Change(); Data->x_pos = (ushort)value; } }
    public int Y { get => Data->y_pos; set { Gameplay.Change(); Data->y_pos = (ushort)value; } }
    /// <summary>From its middle to its sides.</summary>
    public int HalfWidth => Data->x_width;
    public int HalfHeight => Data->y_height;
    public int Health { get => Data->health; set { Gameplay.Change(); Data->health = (ushort)Math.Clamp(value, 0, 0xffff); } }
    public bool Invisible => (Data->properties & 0x100) != 0;
    /// <summary>For how many frames more the ice beam holds it.</summary>
    public int Frozen { get => Data->frozen_timer; set { Gameplay.Change(); Data->frozen_timer = (ushort)value; } }
}

public enum ShotKind { Beam, Missile, SuperMissile, PowerBomb, Bomb, Explosion, Other }

/// <summary>One of the ten places for Samus's shots (0 to 4) and bombs (5 to 9).</summary>
public readonly unsafe record struct Shot(int Index)
{
    internal const int Count = 10;

    public bool Exists => Ram.projectile_bomb_instruction_ptr[Index] != 0;
    public int X => Ram.projectile_x_pos[Index];
    public int Y => Ram.projectile_y_pos[Index];
    public int Damage { get => Ram.projectile_damage[Index]; set { Gameplay.Change(); Ram.projectile_damage[Index] = (ushort)value; } }
    public ShotKind Kind => (Ram.projectile_type[Index] >> 8 & 0xf) switch
    {
        0 => ShotKind.Beam, 1 => ShotKind.Missile, 2 => ShotKind.SuperMissile, 3 => ShotKind.PowerBomb, 5 => ShotKind.Bomb,
        7 or 8 => ShotKind.Explosion, _ => ShotKind.Other,
    };
    /// <summary>Of a beam: which it is made of.</summary>
    public Beams Beams => (Beams)(Ram.projectile_type[Index] & 0xf);
    public bool Charged => Kind == ShotKind.Beam && (Ram.projectile_type[Index] & 0x10) != 0;
}

/// <summary>One of the 18 places for what enemies and the room send out.</summary>
public readonly unsafe record struct EnemyShot(int Index)
{
    internal const int Count = 18;

    public bool Exists => Ram.eproj_id[Index] != 0;
    /// <summary>What it is: where the ROM describes it.</summary>
    public int Id => Ram.eproj_id[Index];
    /// <summary>Energy or ammunition that an enemy left.</summary>
    public bool IsDrop => Id == 0xF337;
    /// <summary>It hurts Samus.</summary>
    public bool Hurts => (Ram.eproj_properties[Index] & 0x0fff) != 0 && (Ram.eproj_properties[Index] & 0x2000) == 0;
    public int X => Ram.eproj_x_pos[Index];
    public int Y => Ram.eproj_y_pos[Index];
}
