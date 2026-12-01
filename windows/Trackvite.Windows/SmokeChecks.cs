using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Trackvite.Windows;

internal static class SmokeChecks
{
    public static async Task Run(MainWindow window, string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            if (window.Engine.State.Tasks.Count != 0) throw new InvalidOperationException("Smoke test requires a fresh data directory.");
            var now = DateTimeOffset.Now;
            var task = new FocusTask { Title = "Build something meaningful", Start = now, Minutes = 25, WorkApps = ["code.exe"], BlockedApps = ["discord.exe"] };
            window.Engine.State.Tasks.Add(task);
            window.Engine.State.Limits.Add(new AppLimit { App = "discord.exe", Minutes = 15 });
            window.Engine.TasksEnabled = true; window.Engine.ScreenTimeEnabled = true;
            for (var i = 0; i <= 120; i++) window.Engine.Sample(now.AddSeconds(i), "code.exe", false);
            if (task.AppSeconds.GetValueOrDefault("code.exe") != 120) throw new InvalidOperationException("Task integration failed.");
            if (window.Engine.BlockReason("discord.exe", now) is null) throw new InvalidOperationException("Task restriction failed.");
            foreach (var page in new[] { "tasks", "usage", "limits", "settings" })
            {
                window.Navigate(page);
                await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
                Capture(window, Path.Combine(folder, page + ".png"));
            }
            var dialog = new TaskDialog(window); dialog.Show();
            await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            Capture(dialog, Path.Combine(folder, "new-task.png")); dialog.Close();
            var shield = new FocusShield("discord.exe", "Stay with Build something meaningful", () => { }); shield.Show();
            await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            Capture(shield, Path.Combine(folder, "focus-reminder.png")); shield.Close();
            _ = NativeActivity.Read(); _ = NativeActivity.RunningApps();
            if (!window.Store.Save(window.Engine.State)) throw new InvalidOperationException(window.Store.Error);
            var restored = new StateStore(window.Store.FilePath).Load();
            if (restored.Tasks.Count != 1 || restored.AppSeconds.GetValueOrDefault("code.exe") != 120) throw new InvalidOperationException("Persistence integration failed.");
            window.PauseAll();
            if (window.Engine.TasksEnabled || window.Engine.ScreenTimeEnabled) throw new InvalidOperationException("Pause integration failed.");
            File.WriteAllText(Path.Combine(folder, "smoke-result.txt"), "PASS: WPF startup; all pages, task dialog and focus reminder rendered; native APIs; task accounting; app restriction; save/load; pause; clean shutdown.\n" + System.Runtime.InteropServices.RuntimeInformation.OSDescription + "\n" + System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
            Application.Current.Shutdown(0);
        }
        catch (Exception ex) { File.WriteAllText(Path.Combine(folder, "smoke-result.txt"), "FAIL: " + ex); Application.Current.Shutdown(1); }
    }
    private static void Capture(Window window, string path)
    {
        window.UpdateLayout();
        var image = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        image.Render(window);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(image));
        using var output = File.Create(path); encoder.Save(output);
    }
}
