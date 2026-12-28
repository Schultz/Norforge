using static Norforge.SuperMetroid.Ram;

namespace Norforge.Achievements;

/// <summary>Looks at the game after each frame, and says what is done that the book does not have.</summary>
/// <param name="earned">Each one; when several were already done in a save that was made before, it is told once with all of them.</param>
public sealed unsafe class GameWatch(AchievementBook book, Action<IReadOnlyList<GameAchievement>, bool> earned)
{
    private const int Areas = 8;

    private readonly byte[] _beaten = new byte[Areas];
    private bool _fromSave = true, _hurt;
    private int _room, _energy;

    /// <summary>Samus is in the game, not in a demo, a menu or a scene.</summary>
    internal bool Playing { get; private set; }
    internal bool Dying { get; private set; }
    /// <summary>The ship goes away from Zebes: the end.</summary>
    internal bool Leaving { get; private set; }

    internal bool BeatenUnhurt(int area, int bit) => !_fromSave && !_hurt && GameSet.Beaten(area, bit) && (_beaten[area] & bit) == 0;

    public void Frame()
    {
        int state = game_state;
        Playing = state is >= 7 and <= 18 or 27 or 35;
        Dying = state is >= 19 and <= 26;
        Leaving = state == 38;
        if (!Playing && !Dying && !Leaving)
        {
            // From the title and the menus a save is read; the scene after Ceres is of the same game
            _fromSave |= state is <= 5 or 40 or 42 or 0xffff;
            return;
        }
        if (_fromSave || room_ptr != _room)
            _hurt = false;
        else if (samus_health < _energy)
            _hurt = true;
        (_room, _energy) = (room_ptr, samus_health);

        List<GameAchievement>? done = null;
        foreach (GameAchievement a in GameSet.All)
            if (!book.Has(a.Id) && book.Reached(a.Id, a.Goal, a.Measure(this)))
                (done ??= []).Add(a);
        if (done != null)
        {
            book.Save();
            earned(done, _fromSave);
        }
        for (int i = 0; i < Areas; i++)
            _beaten[i] = boss_bits_for_area[i];
        _fromSave = false;
    }
}
