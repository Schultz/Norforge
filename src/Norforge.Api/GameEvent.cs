using Norforge.Api.Loading;

namespace Norforge.Api;

/// <summary>Something that happens in the game. A mod whose handler fails is told so in mods.log, and that handler is not called again.</summary>
public sealed class GameEvent<T>(string name)
{
    private Action<T>[] _handlers = [];

    public void Subscribe(Action<T> handler) => _handlers = [.. _handlers, handler];
    public void Unsubscribe(Action<T> handler) => _handlers = [.. _handlers.Where(h => h != handler)];

    internal bool Heard => _handlers.Length > 0;

    internal void Raise(T what)
    {
        Delegate? before = Gameplay.Running;   // one event may be raised in another
        foreach (Action<T> handler in _handlers)
        {
            try
            {
                Gameplay.Running = handler;
                handler(what);
            }
            catch (Exception e)
            {
                Unsubscribe(handler);
                ModLog.Write(ModLoader.OwnerOf(handler), $"error in {name}, no longer called:\n{e}");
            }
        }
        Gameplay.Running = before;
    }

    internal void Clear() => _handlers = [];
}

/// <summary>What happens in the game, frame by frame (60 a second).</summary>
public sealed class GameEvents
{
    internal GameEvents() { }

    /// <summary>Before each frame: the buttons can be changed, and what is written to the game is there for all of the frame.</summary>
    public GameEvent<FrameInput> FrameStarting { get; } = new(nameof(FrameStarting));
    /// <summary>After each frame, once the others were raised.</summary>
    public GameEvent<FrameInfo> Frame { get; } = new(nameof(Frame));
    /// <summary>After each frame: time to set <see cref="Game.Lights"/>, which start again from nothing each time.</summary>
    public GameEvent<Lights> Lighting { get; } = new(nameof(Lighting));
    /// <summary>After each frame: time to draw over the picture, which starts again from nothing each time.</summary>
    public GameEvent<ScreenPictures> Drawing { get; } = new(nameof(Drawing));
    /// <summary>The game went from one step to another: title, playing, door, paused...</summary>
    public GameEvent<StepChange> StepChanged { get; } = new(nameof(StepChanged));

    /// <summary>A room is there and is played: by a door, from a save, or in a demo.</summary>
    public GameEvent<Room> RoomEntered { get; } = new(nameof(RoomEntered));
    public GameEvent<AmountEvent> SamusHurt { get; } = new(nameof(SamusHurt));
    public GameEvent<AmountEvent> SamusHealed { get; } = new(nameof(SamusHealed));
    public GameEvent<Items> ItemCollected { get; } = new(nameof(ItemCollected));
    public GameEvent<Beams> BeamCollected { get; } = new(nameof(BeamCollected));
    /// <summary>A beam, a missile or a bomb of Samus's.</summary>
    public GameEvent<Shot> ShotFired { get; } = new(nameof(ShotFired));
    public GameEvent<EnemyHurt> EnemyHurt { get; } = new(nameof(EnemyHurt));
    public GameEvent<EnemyKilled> EnemyKilled { get; } = new(nameof(EnemyKilled));

    /// <summary>The player earned one: Norforge's own, a mod's, or one of RetroAchievements'.</summary>
    public GameEvent<Achievement> AchievementEarned { get; } = new(nameof(AchievementEarned));

    internal void Clear()
    {
        AchievementEarned.Clear();
        FrameStarting.Clear(); Frame.Clear(); Lighting.Clear(); Drawing.Clear(); StepChanged.Clear(); RoomEntered.Clear(); SamusHurt.Clear();
        SamusHealed.Clear(); ItemCollected.Clear(); BeamCollected.Clear(); ShotFired.Clear(); EnemyHurt.Clear(); EnemyKilled.Clear();
    }
}

/// <summary>The buttons of the frame about to be played.</summary>
public sealed class FrameInput
{
    public Buttons Buttons { get => Held; set { Gameplay.Change(); Held = value; } }
    internal Buttons Held;
}

/// <param name="Number">How many frames were played since the game was started.</param>
public readonly record struct FrameInfo(long Number);
public readonly record struct StepChange(GameStep From, GameStep To);
public readonly record struct AmountEvent(int Amount);
public readonly record struct EnemyHurt(Enemy Enemy, int Amount);
/// <param name="Id">"kraid"; "MyMod.first" for a mod's; or "retro." and RetroAchievements' number.</param>
public readonly record struct Achievement(string Id, string Title, string Description, bool OfRetroAchievements);
/// <summary>It is gone: what it was, and where.</summary>
public readonly record struct EnemyKilled(EnemyKind Kind, int X, int Y);
