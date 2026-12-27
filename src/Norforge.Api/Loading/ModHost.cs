using Norforge.SuperMetroid;

namespace Norforge.Api.Loading;

/// <summary>
/// Between the program and the mods, around each frame. What happened is seen by comparing the game's memory with what it
/// was: the game's own code knows nothing of mods.
/// </summary>
internal static class ModHost
{
    private static readonly FrameInput s_input = new();
    private static readonly (ushort Kind, int Health, int X, int Y)[] s_enemies = new (ushort, int, int, int)[Enemy.Count];
    private static readonly bool[] s_shots = new bool[Shot.Count];
    private static long s_frame;
    private static GameStep s_step;
    private static int s_health, s_killed, s_room = -1;
    private static Items s_items;
    private static Beams s_beams;
    private static bool s_wasInRoom;

    /// <summary>What the mods make of the buttons.</summary>
    public static int BeginFrame(int buttons)
    {
        s_input.Held = (Buttons)buttons;
        Game.Events.FrameStarting.Raise(s_input);
        // After the mods: what they change is not what the game did
        Remember();
        return (int)s_input.Held & 0xfff;
    }

    public static void EndFrame()
    {
        GameEvents events = Game.Events;
        GameStep step = Game.Step;
        if (step != s_step)
            events.StepChanged.Raise(new(s_step, step));
        bool inRoom = Game.InRoom, played = step is GameStep.Playing or GameStep.Demo;
        if (!inRoom && step != GameStep.Paused)
            s_room = -1;   // the next is another one, even with the same number
        if (played && Game.Room.Id != s_room)
        {
            s_room = Game.Room.Id;
            Game.Room.Forget();
            events.RoomEntered.Raise(Game.Room);
        }
        if (played && s_wasInRoom)
            Compare(events);
        s_wasInRoom = played;
        s_step = step;
        events.Frame.Raise(new(++s_frame));

        Game.Lights.Reset();
        if (inRoom)
            events.Lighting.Raise(Game.Lights);
        Game.Screen.All.Clear();
        events.Drawing.Raise(Game.Screen);
    }

    private static void Remember()
    {
        s_health = Game.Samus.Health;
        s_items = Game.Samus.Items;
        s_beams = Game.Samus.Beams;
        s_killed = Ram.num_enemies_killed_in_room;
        for (int i = 0; i < s_enemies.Length; i++)
        {
            var enemy = new Enemy(i);
            s_enemies[i] = (enemy.Kind.Id, enemy.Health, enemy.X, enemy.Y);
        }
        for (int i = 0; i < s_shots.Length; i++)
            s_shots[i] = new Shot(i).Exists;
    }

    private static void Compare(GameEvents events)
    {
        int health = Game.Samus.Health;
        if (health < s_health)
            events.SamusHurt.Raise(new(s_health - health));
        else if (health > s_health)
            events.SamusHealed.Raise(new(health - s_health));
        if ((Game.Samus.Items & ~s_items) is var items and not Items.None)
            events.ItemCollected.Raise(items);
        if ((Game.Samus.Beams & ~s_beams) is var beams and not Beams.None)
            events.BeamCollected.Raise(beams);

        for (int i = 0; i < s_shots.Length; i++)
            if (!s_shots[i] && new Shot(i) is { Exists: true } shot && shot.Kind != ShotKind.Explosion)
                events.ShotFired.Raise(shot);

        int killed = Ram.num_enemies_killed_in_room - s_killed;
        for (int i = 0; i < s_enemies.Length; i++)
        {
            var (kind, before, x, y) = s_enemies[i];
            var enemy = new Enemy(i);
            if (kind == 0)
                continue;
            if (enemy.Kind.Id == kind && enemy.Health < before)
                events.EnemyHurt.Raise(new(enemy, before - enemy.Health));
            // The game counts those that were killed: one that only left is not told
            else if (!enemy.Exists && killed-- > 0)
                events.EnemyKilled.Raise(new(new(kind), x, y));
        }
    }
}
