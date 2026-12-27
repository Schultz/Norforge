using System.Diagnostics;
using System.Runtime.InteropServices;
using Norforge.Api;
using Norforge.Api.Loading;
using Norforge.Snes;

/// <summary>The mods, run as the program does, with a count of what they were told and what their lights cost.</summary>
internal sealed class ModWatch
{
    private readonly LightMaps _maps = new(256);
    private readonly Ppu _ppu;
    private readonly SortedDictionary<string, int> _heard = [];
    private readonly HashSet<string> _killed = [];
    private long _ticks, _longest;
    private int _lit, _lights, _most;

    public ModWatch(Ppu ppu, string folder, string mods)
    {
        ModLoader.LoadAll([mods], folder, []);
        if (ModLoader.Loaded.Count == 0)
            throw new InvalidOperationException($"No mod runs from {mods}");
        _ppu = ppu;
        ppu.Layers = new byte[256 * Ppu.Height];
        GameEvents e = Game.Events;
        e.StepChanged.Subscribe(_ => Count("step"));
        e.RoomEntered.Subscribe(r => { Count("room"); Count($"doors {Math.Min(r.Doors.Count, 4)}"); });
        e.SamusHurt.Subscribe(_ => Count("hurt"));
        e.SamusHealed.Subscribe(_ => Count("healed"));
        e.ItemCollected.Subscribe(i => Count($"item {i}"));
        e.BeamCollected.Subscribe(b => Count($"beam {b}"));
        e.ShotFired.Subscribe(s => Count($"shot {s.Kind}"));
        e.EnemyHurt.Subscribe(_ => Count("enemy hurt"));
        e.EnemyKilled.Subscribe(k => { Count("enemy killed"); _killed.Add(k.Kind.Name); });
    }

    private void Count(string what) => _heard[what] = _heard.GetValueOrDefault(what) + 1;

    public int Begin(int buttons) => ModHost.BeginFrame(buttons);

    public void End(byte[] pixels)
    {
        ModHost.EndFrame();
        if (!Game.Lights.Used)
            return;
        long begun = Stopwatch.GetTimestamp();
        _maps.Make(MemoryMarshal.Cast<byte, uint>(pixels.AsSpan()), _ppu.Layers, Game.Lights, Game.Camera, Game.Room, Game.MessageShown);
        long took = Stopwatch.GetTimestamp() - begun;
        _ticks += took;
        _longest = Math.Max(_longest, took);
        _lit++;
        _lights += Game.Lights.All.Count;
        _most = Math.Max(_most, Game.Lights.All.Count);
    }

    public void Report()
    {
        double ms = 1000.0 / Stopwatch.Frequency;
        Console.WriteLine($"mods: {string.Join(", ", ModLoader.Loaded.Select(m => m.Id))}; told of {string.Join(", ", _heard.Select(h => $"{h.Key}: {h.Value}"))}");
        Console.WriteLine($"mods: killed {string.Join(' ', _killed.Order())}");
        Console.WriteLine($"mods: {_lit} frames lit, {(double)_lights / Math.Max(_lit, 1):0.0} lights each ({_most} at most), {_ticks * ms / Math.Max(_lit, 1):0.00} ms each ({_longest * ms:0.0} at most)");
    }
}
