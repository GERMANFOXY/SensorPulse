using System.Runtime.InteropServices;
using System.Windows.Input;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class HotkeyService : IDisposable
{
    private const int HotkeyId = 0x5F50;
    private IntPtr _hwnd;
    private bool _registered;

    public event Action? HotkeyPressed;

    public void Register(IntPtr windowHandle, AppSettings settings)
    {
        _hwnd = windowHandle;
        Unregister();

        if (!settings.HotkeyEnabled)
            return;

        var modifiers = 0;
        if (settings.HotkeyCtrl) modifiers |= NativeMethods.MOD_CONTROL;
        if (settings.HotkeyShift) modifiers |= NativeMethods.MOD_SHIFT;
        if (settings.HotkeyAlt) modifiers |= NativeMethods.MOD_ALT;

        if (!Enum.TryParse<Key>(settings.HotkeyKey, out var key))
            key = Key.F;

        var vk = KeyInterop.VirtualKeyFromKey(key);
        _registered = NativeMethods.RegisterHotKey(_hwnd, HotkeyId, modifiers, vk);
    }

    public void Unregister()
    {
        if (_registered && _hwnd != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(_hwnd, HotkeyId);
            _registered = false;
        }
    }

    public bool ProcessMessage(int msg, IntPtr wParam)
    {
        if (msg == NativeMethods.WM_HOTKEY && wParam.ToInt32() == HotkeyId)
        {
            HotkeyPressed?.Invoke();
            return true;
        }
        return false;
    }

    public void Dispose() => Unregister();

    private static class NativeMethods
    {
        public const int WM_HOTKEY = 0x0312;
        public const int MOD_ALT = 0x0001;
        public const int MOD_CONTROL = 0x0002;
        public const int MOD_SHIFT = 0x0004;

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }
}
