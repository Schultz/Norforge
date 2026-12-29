using Norforge.Api.Loading;
using Norforge.SuperMetroid;

namespace Norforge.Api;

[Flags]
public enum Items
{
    None = 0, VariaSuit = 1, SpringBall = 2, MorphBall = 4, ScrewAttack = 8, GravitySuit = 0x20, HiJumpBoots = 0x100,
    SpaceJump = 0x200, Bombs = 0x1000, SpeedBooster = 0x2000, GrappleBeam = 0x4000, XRayScope = 0x8000,
}

[Flags]
public enum Beams { None = 0, Wave = 1, Ice = 2, Spazer = 4, Plasma = 8, Charge = 0x1000 }

public sealed class Samus
{
    internal Samus() { }

    /// <summary>Her middle.</summary>
    public int X { get => Ram.samus_x_pos; set { Gameplay.Change(); Ram.samus_x_pos = (ushort)value; } }
    public int Y { get => Ram.samus_y_pos; set { Gameplay.Change(); Ram.samus_y_pos = (ushort)value; } }
    /// <summary>From her middle to her feet.</summary>
    public int HalfHeight => Ram.samus_y_radius;
    public bool FacesLeft => Ram.samus_pose_x_dir == 4;
    /// <summary>Rolled up.</summary>
    public bool InBall => Ram.samus_movement_type is 4 or 7 or 8 or 9 or 17 or 18 or 19;

    public int Health { get => Ram.samus_health; set { Gameplay.Change(); Ram.samus_health = Word(value, 0, MaxHealth); } }
    public int MaxHealth { get => Ram.samus_max_health; set { Gameplay.Change(); Ram.samus_max_health = Word(value, 99, 1499); } }
    public int Reserve { get => Ram.samus_reserve_health; set { Gameplay.Change(); Ram.samus_reserve_health = Word(value, 0, Ram.samus_max_reserve_health); } }
    public int Missiles { get => Ram.samus_missiles; set { Gameplay.Change(); Ram.samus_missiles = Word(value, 0, MaxMissiles); } }
    public int MaxMissiles { get => Ram.samus_max_missiles; set { Gameplay.Change(); Ram.samus_max_missiles = Word(value, 0, 999); } }
    public int SuperMissiles { get => Ram.samus_super_missiles; set { Gameplay.Change(); Ram.samus_super_missiles = Word(value, 0, MaxSuperMissiles); } }
    public int MaxSuperMissiles { get => Ram.samus_max_super_missiles; set { Gameplay.Change(); Ram.samus_max_super_missiles = Word(value, 0, 99); } }
    public int PowerBombs { get => Ram.samus_power_bombs; set { Gameplay.Change(); Ram.samus_power_bombs = Word(value, 0, MaxPowerBombs); } }
    public int MaxPowerBombs { get => Ram.samus_max_power_bombs; set { Gameplay.Change(); Ram.samus_max_power_bombs = Word(value, 0, 99); } }

    /// <summary>What she has found; <see cref="Equipped"/>: what of it is on.</summary>
    public Items Items { get => (Items)Ram.collected_items; set { Gameplay.Change(); Ram.collected_items = (ushort)value; } }
    public Items Equipped { get => (Items)Ram.equipped_items; set { Gameplay.Change(); Ram.equipped_items = (ushort)value; } }
    public Beams Beams { get => (Beams)Ram.collected_beams; set { Gameplay.Change(); Ram.collected_beams = (ushort)value; } }
    public Beams EquippedBeams { get => (Beams)Ram.equipped_beams; set { Gameplay.Change(); Ram.equipped_beams = (ushort)value; } }

    /// <summary>How far her beam is charged, from 0 to 1 (ready to be let go from a half).</summary>
    public float Charge => Math.Min((int)Ram.flare_counter, 120) / 120f;

    /// <summary>Where her shots leave her arm cannon, and which way: degrees, 0 to the right, 90 down. Null: she cannot shoot now.</summary>
    public (int X, int Y, float Direction)? Aim => GameCode.Muzzle() is { } m
        ? ((ushort)(X + m.X), (ushort)(Y + m.Y), s_directions[m.Direction]) : null;
    private static readonly float[] s_directions = [270, 315, 0, 45, 90, 90, 135, 180, 225, 270];

    /// <summary>The end of her grapple beam; null when she does not use it.</summary>
    public (int X, int Y)? Grapple =>
        Ram.grapple_beam_length != 0 && Ram.grapple_beam_function != Rtl.Low(Fn.GrappleBeamFunc_Inactive) ? (Ram.grapple_beam_end_x_pos, Ram.grapple_beam_end_y_pos) : null;

    /// <summary>Her X-ray's beam: where it begins, which way as in <see cref="Aim"/>, and how wide it is open, in degrees. Null when she does not use it.</summary>
    public (int X, int Y, float Direction, float Spread)? XRay
    {
        get
        {
            // (These two are the X-ray's while time stands still for it: 256 are a full turn, 0 is up)
            if (Ram.time_is_frozen_flag == 0 || (Ram.fx_layer_blending_config_c & 0x7000) == 0 || Ram.demo_input_pre_instr is 0 or > 2)
                return null;
            var (x, y) = View.XrayFrom();
            return (x, y, ((Ram.xray_angle * 360f / 256) + 270) % 360, Ram.demo_input * 720f / 256);
        }
    }

    /// <summary>The power bomb going off: its middle and how far it reaches. Null when there is none.</summary>
    public (int X, int Y, int Radius)? PowerBombBlast => (Ram.power_bomb_explosion_status & 0x8000) != 0
        ? (Ram.power_bomb_explosion_x_pos, Ram.power_bomb_explosion_y_pos, Math.Max(Ram.power_bomb_explosion_radius, Ram.power_bomb_pre_explosion_flash_radius) >> 8) : null;

    private static ushort Word(int value, int least, int most) => (ushort)Math.Clamp(value, least, Math.Max(least, most));
}
