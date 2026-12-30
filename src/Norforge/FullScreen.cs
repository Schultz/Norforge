using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

namespace Norforge;

/// <summary>
/// The whole screen, in the desktop's own video mode. On Windows it is a window without a border, over all of the screen and one row
/// more: the graphics card's driver gives the screen to an OpenGL window of exactly its size (MonoGame's borderless one too), Windows
/// then no longer puts the picture there itself, and an HDR screen shows it too dark. Elsewhere it is SDL's.
/// </summary>
internal sealed class FullScreen
{
    private const uint Maximized = 0x80;

    private readonly GraphicsDeviceManager _graphics;
    private readonly GameWindow _window;
    private (int X, int Y, int Width, int Height, bool Maximized) _before;   // the window, to come back to

    public FullScreen(GraphicsDeviceManager graphics, GameWindow window)
    {
        (_graphics, _window) = (graphics, window);
        _graphics.HardwareModeSwitch = false;
    }

    /// <summary>The rows of the window under the screen's foot, which nobody sees.</summary>
    public int RowsBelow { get; private set; }

    /// <summary>As the game starts: its window was not shown yet, nor given its size.</summary>
    public void Start()
    {
        if (OperatingSystem.IsWindows())
        {
            const int Centered = 0x2FFF0000;   // SDL_WINDOWPOS_CENTERED
            SDL_SetWindowSize(_window.Handle, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            SDL_SetWindowPosition(_window.Handle, Centered, Centered);
        }
        Toggle();
    }

    public void Toggle()
    {
        if (!OperatingSystem.IsWindows())
            _graphics.ToggleFullScreen();
        else if (RowsBelow == 0)
            Cover();
        else
            PutBack();
    }

    private void Cover()
    {
        nint window = _window.Handle;
        int screen = Math.Max(0, SDL_GetWindowDisplayIndex(window));   // the one the window is on
        if (SDL_GetDisplayBounds(screen, out Bounds all) != 0)
            return;
        bool maximized = (SDL_GetWindowFlags(window) & Maximized) != 0;
        if (maximized)
            SDL_RestoreWindow(window);
        SDL_GetWindowPosition(window, out int x, out int y);
        SDL_GetWindowSize(window, out int width, out int height);
        _before = (x, y, width, height, maximized);
        RowsBelow = 1;
        _window.IsBorderless = true;
        Resize(all.Width, all.Height + RowsBelow);
        // After MonoGame, which puts a window it resizes in the middle
        SDL_SetWindowPosition(window, all.X, all.Y);
        SDL_SetWindowSize(window, all.Width, all.Height + RowsBelow);
    }

    private void PutBack()
    {
        RowsBelow = 0;
        _window.IsBorderless = false;
        Resize(_before.Width, _before.Height);
        SDL_SetWindowPosition(_window.Handle, _before.X, _before.Y);
        if (_before.Maximized)
            SDL_MaximizeWindow(_window.Handle);
    }

    private void Resize(int width, int height)
    {
        _graphics.PreferredBackBufferWidth = width;
        _graphics.PreferredBackBufferHeight = height;
        _graphics.ApplyChanges();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Bounds
    {
        public int X, Y, Width, Height;
    }

    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern int SDL_GetWindowDisplayIndex(nint window);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern int SDL_GetDisplayBounds(int display, out Bounds bounds);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern uint SDL_GetWindowFlags(nint window);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern void SDL_GetWindowPosition(nint window, out int x, out int y);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern void SDL_SetWindowPosition(nint window, int x, int y);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern void SDL_GetWindowSize(nint window, out int width, out int height);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern void SDL_SetWindowSize(nint window, int width, int height);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern void SDL_RestoreWindow(nint window);
    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)] private static extern void SDL_MaximizeWindow(nint window);
}
