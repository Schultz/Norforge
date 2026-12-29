using Norforge.Api;

namespace DynamicLights;

/// <summary>
/// Zebes in the dark: Samus's lamp, her shots, explosions, lava, doors and the creatures that glow light the rooms, and the
/// walls stop their light. Made with the API alone; changes nothing in the game but what is seen.
/// </summary>
public sealed class DynamicLightsMod : Mod
{
    public override string Id => "DynamicLights";
    public override string Name => "Dynamic Lights";
    public override Version Version => new(1, 0, 0);
    public override string Author => "Norforge";
    public override string Description => "Dark rooms, lit by Samus's lamp, her shots, explosions, lava, doors and glowing creatures, with shadows.";

    private bool _on;
    private float _brightness, _strength, _haze;
    private bool _lamp, _shadows;

    private float _lampDirection;   // follows her aim, not at once
    private bool _lampKnown;
    private long _frame;
    private readonly List<Flash> _flashes = [];

    /// <summary>A light that dies down: what is left of a blow.</summary>
    private readonly record struct Flash(float X, float Y, float Radius, LightColor Color, long Begun, int Frames);

    public override void Load(ModContext ctx)
    {
        _on = ctx.Settings.Get("on", true);
        _brightness = ctx.Settings.Get("roomBrightness", 1f);   // of the rooms without a light: 0 black, 2 near the game's own
        _strength = ctx.Settings.Get("lightStrength", 1f);
        _haze = ctx.Settings.Get("haze", 1f);                   // the light seen in the air
        _lamp = ctx.Settings.Get("lamp", true);
        _shadows = ctx.Settings.Get("shadows", true);
        ctx.AddKey("F2", "lights on or off", () => ctx.Settings.Set("on", _on = !_on));

        Game.Events.Frame.Subscribe(e => _frame = e.Number);
        Game.Events.RoomEntered.Subscribe(_ => _flashes.Clear());
        Game.Events.EnemyKilled.Subscribe(e => _flashes.Add(new(e.X, e.Y, 90, Fire, _frame, 24)));
        Game.Events.Lighting.Subscribe(Light);
    }

    private static readonly LightColor
        Fire = LightColor.FromHex("#FFA050"), Lava = LightColor.FromHex("#FF6A20"), Acid = LightColor.FromHex("#A8E040"),
        Lamp = LightColor.FromHex("#B8E8F0"), DoorBlue = LightColor.FromHex("#70B0FF"), White = LightColor.FromHex("#FFF4E8");

    // What glows by itself. Those not here are only seen a little in the dark, as all sprites are.
    private static readonly Dictionary<string, (LightColor Color, float Radius)> s_glowing = new()
    {
        ["Fireflea"] = (LightColor.FromHex("#FFC060"), 80),
        ["Rinka"] = (LightColor.FromHex("#FFB040"), 60),
        ["Metroid"] = (LightColor.FromHex("#70FF90"), 80),
        ["Mochtroid"] = (LightColor.FromHex("#70FF90"), 60),
        ["Shitroid"] = (LightColor.FromHex("#70FF90"), 130),
        ["ShitroidInCutscene"] = (LightColor.FromHex("#70FF90"), 130),
        ["NorfairErraticFireball"] = (Fire, 70),
        ["NorfairSlowFireball"] = (Fire, 70),
        ["NorfairLavajumpingEnemy"] = (Fire, 70),
        ["NorfairLavaMan"] = (Fire, 70),
        ["FireZoomer"] = (Fire, 60),
        ["FireGeyser"] = (Fire, 80),
        ["NuclearWaffle"] = (Fire, 90),
        ["LavaSeahorse"] = (Fire, 60),
        ["WreckedShipOrbs"] = (LightColor.FromHex("#80C0FF"), 60),
        ["WreckedShipSpark"] = (LightColor.FromHex("#A0D0FF"), 70),
        ["WreckedShipGhost"] = (LightColor.FromHex("#90A0FF"), 70),
        ["Phantoon"] = (LightColor.FromHex("#80A0FF"), 150),
        ["Zebetites"] = (LightColor.FromHex("#FF9060"), 60),
    };

    private void Light(Lights lights)
    {
        if (!_on)
            return;
        Room room = Game.Room;
        LightColor walls = Ambient(room);
        lights.Walls = walls;
        lights.Background = walls * 0.72f;
        lights.Sprites = walls.MixedWith(LightColor.White, 0.42f);

        Doors(lights, room);
        Liquid(lights, room);
        foreach (Enemy enemy in Game.Enemies)
            if (!enemy.Invisible && s_glowing.TryGetValue(enemy.Kind.Name, out var glow))
                Add(lights, new(enemy.X, enemy.Y, glow.Radius * Flicker(enemy.Index), glow.Color) { Haze = 0.25f });
            else if (enemy.Kind.Name == "GunshipTop")   // its hull is made of walls: they would stop its light
                Add(lights, new(enemy.X, enemy.Y, 130, LightColor.FromHex("#FFE8B0") * 0.55f) { Haze = 0.1f, Shadows = false });
        foreach (EnemyShot shot in Game.EnemyShots)
        {
            if (shot.IsDrop)
                Add(lights, new(shot.X, shot.Y, 40, LightColor.FromHex("#FF80C0") * 0.7f) { Haze = 0.15f });
            else if (shot.Hurts)
                Add(lights, new(shot.X, shot.Y, 52, Fire * 0.8f) { Haze = 0.15f });
        }
        SamusLights(lights);
        foreach (Shot shot in Game.Shots)
            ShotLight(lights, shot);

        _flashes.RemoveAll(f => _frame - f.Begun >= f.Frames);
        foreach (Flash f in _flashes)
        {
            float left = 1 - (float)(_frame - f.Begun) / f.Frames;
            Add(lights, new(f.X, f.Y, f.Radius, f.Color * left) { Haze = 0.3f });
        }
        // Everything is lit when a power bomb goes off
        if (Game.Samus.PowerBombBlast is { } blast)
        {
            Add(lights, new(blast.X, blast.Y, 140 + blast.Radius * 2, LightColor.FromHex("#FFE0D8") * 1.2f) { Haze = 0.1f, Shadows = false });
        }
    }

    // The room's own light, by where it is
    private LightColor Ambient(Room room)
    {
        LightColor color = room.Area switch
        {
            Area.Crateria when room.Effect == RoomEffect.Rain || room.Id is 0x91F8 or 0x93FE => new(0.62f, 0.64f, 0.74f),   // outdoors
            Area.Crateria => new(0.34f, 0.36f, 0.44f),
            Area.Brinstar => new(0.31f, 0.36f, 0.35f),
            Area.Norfair => new(0.42f, 0.32f, 0.29f),
            Area.WreckedShip => new(0.29f, 0.33f, 0.41f),
            Area.Maridia => new(0.30f, 0.38f, 0.46f),
            Area.Tourian => new(0.38f, 0.36f, 0.40f),
            _ => new(0.55f, 0.57f, 0.62f),   // Ceres
        };
        return new(Math.Min(color.R * _brightness, 1), Math.Min(color.G * _brightness, 1), Math.Min(color.B * _brightness, 1));
    }

    private void Doors(Lights lights, Room room)
    {
        foreach (RoomDoor door in room.Doors)
        {
            if (door.Upright)
                Add(lights, new(door.X + (door.FacesLeft ? -22 : 22), door.Y, 76, DoorBlue * 0.75f) { Haze = 0.12f });
            else
                Add(lights, new(door.X, door.Y, 76, DoorBlue * 0.6f) { Shadows = false });
        }
    }

    // A row of lights along the surface, only where the screen is
    private void Liquid(Lights lights, Room room)
    {
        if (room.LiquidY is not { } y || room.Effect == RoomEffect.Water)
            return;
        LightColor color = room.Effect == RoomEffect.Lava ? Lava : Acid;
        const int Apart = 64;
        int first = (Game.Camera.X - 128) / Apart * Apart;
        for (int x = first; x < Game.Camera.X + Game.ScreenWidth + 128; x += Apart)
            Add(lights, new(x, y + 6, 120, color * (0.42f * Flicker(x / Apart))) { Haze = 0.12f, Shadows = false });
    }

    private void SamusLights(Lights lights)
    {
        Samus samus = Game.Samus;
        // So that she is never lost in the dark
        Add(lights, new(samus.X, samus.Y, 56, White * 0.32f) { Shadows = false });

        if (samus.XRay is { } ray)   // in the lamp's place, and seen to the picture's end
        {
            Add(lights, new(ray.X, ray.Y, 420, LightColor.White) { Direction = ray.Direction, Spread = Math.Max(ray.Spread, 2), Haze = 0.1f, Shadows = false });
            _lampKnown = false;
        }
        else if (samus.Aim is { } aim && !samus.InBall)
        {
            float turn = MathF.IEEERemainder(aim.Direction - _lampDirection, 360);
            _lampDirection = _lampKnown ? _lampDirection + turn * 0.3f : aim.Direction;
            _lampKnown = true;
            if (_lamp)
                Add(lights, new(aim.X, aim.Y, 190, Lamp * 0.8f) { Direction = _lampDirection, Spread = 50, Haze = 0.16f });
            if (samus.Charge > 0.1f)
                Add(lights, new(aim.X, aim.Y, 40 + 60 * samus.Charge, BeamColor(samus.EquippedBeams) * (samus.Charge * Flicker(3))) { Haze = 0.35f });
        }
        else
            _lampKnown = false;
        if (samus.Grapple is { } end)
        {
            LightColor color = LightColor.FromHex("#80F0E0");
            Add(lights, new(end.X, end.Y, 70, color * Flicker(5)) { Haze = 0.3f });
            Add(lights, new(samus.X + (end.X - samus.X) * 0.2f, samus.Y + (end.Y - samus.Y) * 0.2f, 60, color * (0.7f * Flicker(6))) { Haze = 0.3f });
        }
    }

    private void ShotLight(Lights lights, Shot shot)
    {
        var (radius, color, haze) = shot.Kind switch
        {
            ShotKind.Beam => (shot.Charged ? 120f : 84f, BeamColor(shot.Beams) * 0.75f, 0.35f),
            ShotKind.Missile => (70f, Fire, 0.25f),
            ShotKind.SuperMissile => (90f, LightColor.FromHex("#90FF90"), 0.3f),
            ShotKind.Bomb => (46f, LightColor.FromHex("#FFC080") * 0.7f, 0.15f),
            ShotKind.PowerBomb => (60f, LightColor.FromHex("#FFB0A0") * 0.8f, 0.2f),
            ShotKind.Explosion => (110f, Fire, 0.35f),
            _ => (60f, White, 0.2f),
        };
        Add(lights, new(shot.X, shot.Y, radius, color) { Haze = haze });
    }

    private static LightColor BeamColor(Beams beams) =>
        (beams & Beams.Plasma) != 0 ? LightColor.FromHex("#70FF80")
        : (beams & Beams.Wave) != 0 ? LightColor.FromHex("#D080FF")
        : (beams & Beams.Ice) != 0 ? LightColor.FromHex("#80C8FF")
        : (beams & Beams.Spazer) != 0 ? LightColor.FromHex("#80FFE0")
        : LightColor.FromHex("#FFE090");

    private void Add(Lights lights, Light light) =>
        lights.Add(light with { Color = light.Color * _strength, Haze = light.Haze * _haze, Shadows = light.Shadows && _shadows });

    // Fire is never still; each light in its own time
    private float Flicker(int which) => 1 + 0.05f * MathF.Sin(_frame * 0.31f + which * 2.1f) + 0.03f * MathF.Sin(_frame * 0.83f + which * 4.7f);
}
