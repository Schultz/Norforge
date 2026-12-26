using System.Runtime.InteropServices;

namespace Norforge.SuperMetroid;

/// <summary>
/// From the game to the sound chip: the game writes its four ports once a frame, and the sound of a frame is made when it
/// is asked for. What waits is kept in order, so that no music or sound is lost when the two are not in step.
/// </summary>
public sealed unsafe class SoundQueue
{
    private const byte Nothing = 255;
    private const int Most = 16, SamplesPerFrame = 534;   // the chip's: 32000 Hz

    private readonly SpcPlayer* _player;
    private readonly Queue<byte[]> _waiting = new();
    private byte[] _now = new byte[4];
    private int _busy;   // for how long something has been waiting

    public SoundQueue()
    {
        _player = (SpcPlayer*)NativeMemory.AllocZeroed((nuint)sizeof(SpcPlayer));   // both never freed: one game a process
        _player->dsp = (Dsp*)NativeMemory.AllocZeroed((nuint)sizeof(Dsp));
        _player->dsp->apu_ram = _player->ram;
        SoundPlayer.SpcPlayer_Initialize(_player);
    }

    public ReadOnlySpan<byte> Memory => new(_player->ram, 0x10000);
    public ReadOnlySpan<byte> Registers => new(_player->dsp->ram, 0x80);

    public void Write(int port, byte value) => _now[port] = value;

    /// <summary>A block of music or sounds, in the place of all that waited.</summary>
    public void Upload(byte* data)
    {
        _waiting.Clear();
        _busy = 0;
        _now.AsSpan().Fill(Nothing);
        SoundPlayer.SpcPlayer_Upload(_player, data);
    }

    /// <summary>The game's frame is over.</summary>
    public void EndFrame(bool uploading)
    {
        if (uploading)
        {
            _waiting.Clear();
            return;
        }
        if (_waiting.Count == 0)
            _busy = 0;
        else if (_busy >= 32 && _now.AsSpan().IndexOfAnyExcept(Nothing) < 0)
        {
            _busy -= 4;   // a frame with nothing is left out, until all has been heard
            return;
        }
        else
            _busy = (byte)(_busy + 1);
        if (_waiting.Count == Most)
        {
            byte[] oldest = _waiting.Dequeue(), next = _waiting.Peek();
            for (int i = 0; i < 4; i++)
                if (next[i] == Nothing)
                    next[i] = oldest[i];
        }
        _waiting.Enqueue(_now);
        _now = [Nothing, Nothing, Nothing, Nothing];
    }

    /// <summary>A frame's sound, left and right in turn, at the rate that the buffer's length makes.</summary>
    public void Render(Span<short> buffer, bool uploading)
    {
        if (!uploading && _waiting.TryDequeue(out byte[]? ports))
            for (int i = 0; i < 4; i++)
                if (ports[i] != Nothing)
                    _player->input_ports[i] = ports[i];
        SoundPlayer.SpcPlayer_GenerateSamples(_player);
        int samples = buffer.Length / 2;
        double at = 0, step = (double)SamplesPerFrame / samples;
        for (int i = 0; i < samples; i++, at += step)
        {
            buffer[i * 2] = _player->dsp->sampleBuffer[(int)at * 2];
            buffer[i * 2 + 1] = _player->dsp->sampleBuffer[(int)at * 2 + 1];
        }
        _player->dsp->sampleOffset = 0;
    }
}
