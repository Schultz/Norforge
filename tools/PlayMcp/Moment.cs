using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using Norforge;
using Norforge.SuperMetroid;

namespace PlayMcp;

/// <summary>
/// All that the game is at a moment, to go back to: its memory, and every field of the console, its chips and the game's classes, found
/// by reflection, so that a new one is not forgotten. For this process only: the sound player's memory has addresses in it.
/// </summary>
internal sealed unsafe class Moment
{
    private const BindingFlags Own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    private const BindingFlags Shared = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private readonly List<Action> _back = [];
    private readonly HashSet<object> _seen = new(ReferenceEqualityComparer.Instance);

    public Moment(SnesConsole console)
    {
        byte[] memory = console.Memory.ToArray(), save = console.Save.ToArray();
        _back.Add(() =>
        {
            memory.CopyTo(console.Memory);
            save.CopyTo(console.Save);
        });
        Keep(console);
        foreach (Type type in typeof(SnesConsole).Assembly.GetTypes().Where(t => !t.ContainsGenericParameters))
            foreach (FieldInfo field in type.GetFields(Shared).Where(f => !f.IsLiteral))
                Keep(field, null);
        _seen.Clear();
    }

    public void GoBack() => _back.ForEach(back => back());

    private void Keep(object of)
    {
        if (of is GameAssets || !_seen.Add(of))
            return;
        for (Type? type = of.GetType(); type != null && type != typeof(object); type = type.BaseType)
            foreach (FieldInfo field in type.GetFields(Own))
                Keep(field, of);
    }

    private void Keep(FieldInfo field, object? of)
    {
        Type type = field.FieldType;
        if (type.IsPointer)
        {
            // The sound's two: in memory of their own, never moved
            if (type == typeof(SpcPlayer*) && of != null && Pointer.Unbox(field.GetValue(of)!) is var player && player != null)
            {
                KeepMemory(player, sizeof(SpcPlayer));
                KeepMemory(((SpcPlayer*)player)->dsp, sizeof(Dsp));
            }
            return;
        }
        if (type.IsFunctionPointer || typeof(Delegate).IsAssignableFrom(type))
            return;
        object? value = field.GetValue(of);
        if (!field.IsInitOnly)
            _back.Add(() => field.SetValue(of, value));
        if (value is Array array)
            Keep(array);
        else if (value is Queue<byte[]> queue)
        {
            byte[][] all = [.. queue.Select(x => (byte[])x.Clone())];
            _back.Add(() =>
            {
                queue.Clear();
                foreach (byte[] one in all)
                    queue.Enqueue((byte[])one.Clone());
            });
        }
        else if (value != null && !type.IsValueType && type.Namespace?.StartsWith("Norforge", StringComparison.Ordinal) == true)
            Keep(value);
    }

    private void Keep(Array array)
    {
        if (!_seen.Add(array) || array.GetType().GetElementType() is not { IsPointer: false, IsFunctionPointer: false } element)
            return;
        var copy = (Array)array.Clone();
        _back.Add(() => Array.Copy(copy, array, copy.Length));
        if (!element.IsValueType && element != typeof(string))
            foreach (object? one in (IEnumerable)array)
            {
                if (one is Array inner)
                    Keep(inner);
                else if (one != null && one.GetType().Namespace?.StartsWith("Norforge", StringComparison.Ordinal) == true)
                    Keep(one);
            }
    }

    private void KeepMemory(void* at, int size)
    {
        byte[] copy = new Span<byte>(at, size).ToArray();
        nint place = (nint)at;
        _back.Add(() => Marshal.Copy(copy, 0, place, copy.Length));
    }
}
