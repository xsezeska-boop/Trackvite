using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Trackvite.Windows;

internal static class NativeActivity
{
    [StructLayout(LayoutKind.Sequential)] private struct LastInput { public uint Size; public uint Tick; }
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GetLastInputInfo(ref LastInput input);
    [DllImport("kernel32.dll")] private static extern IntPtr OpenProcess(uint access, bool inherit, uint id);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool QueryFullProcessImageName(IntPtr process, int flags, StringBuilder name, ref int size);
    [DllImport("kernel32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool CloseHandle(IntPtr handle);
    public static (string? App, bool Idle) Read()
    {
        var input = new LastInput { Size = (uint)Marshal.SizeOf<LastInput>() };
        var idle = !GetLastInputInfo(ref input) || unchecked((uint)Environment.TickCount - input.Tick) >= 60_000;
        var window = GetForegroundWindow();
        if (window == IntPtr.Zero) return (null, idle);
        GetWindowThreadProcessId(window, out var pid);
        if (pid == Environment.ProcessId) return (null, idle);
        var handle = OpenProcess(0x1000, false, pid);
        if (handle == IntPtr.Zero) return (null, idle);
        try
        {
            var name = new StringBuilder(32768);
            var size = name.Capacity;
            if (!QueryFullProcessImageName(handle, 0, name, ref size)) return (null, idle);
            var app = Path.GetFileName(name.ToString()).ToLowerInvariant();
            return SavedState.ValidApp(app) ? (app, idle) : (null, idle);
        }
        finally { CloseHandle(handle); }
    }
    public static IReadOnlyList<string> RunningApps()
    {
        var apps = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in Process.GetProcesses())
        {
            using (p)
            {
                try
                {
                    var name = p.ProcessName.ToLowerInvariant() + ".exe";
                    if (p.Id != Environment.ProcessId && p.MainWindowHandle != IntPtr.Zero && SavedState.ValidApp(name)) apps.Add(name);
                }
                catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException) { }
            }
        }
        return apps.ToList();
    }
}
