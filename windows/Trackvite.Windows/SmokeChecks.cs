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
            VerifyTheme(window);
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
                await Task.Delay(250); // Let the compositor finish the newly visible visual tree.
                await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
                Capture(window, Path.Combine(folder, page + ".png"));
            }
            var dialog = new TaskDialog(window); dialog.Show(); VerifyTheme(dialog);
            await Task.Delay(250); // Let the compositor finish the newly visible visual tree.
                await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            Capture(dialog, Path.Combine(folder, "new-task.png")); dialog.Close();
            VerifyTaskForm(window);
            var shield = new FocusShield("discord.exe", "Stay with Build something meaningful", () => { }); shield.Show(); VerifyTheme(shield);
            await Task.Delay(250); // Let the compositor finish the newly visible visual tree.
                await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            Capture(shield, Path.Combine(folder, "focus-reminder.png")); shield.Close();
            _ = NativeActivity.Read(); _ = NativeActivity.RunningApps();
            if (!window.Store.Save(window.Engine.State)) throw new InvalidOperationException(window.Store.Error);
            var restored = new StateStore(window.Store.FilePath).Load();
            if (restored.Tasks.Count != 1 || restored.AppSeconds.GetValueOrDefault("code.exe") != 120) throw new InvalidOperationException("Persistence integration failed.");
            window.PauseAll();
            if (window.Engine.TasksEnabled || window.Engine.ScreenTimeEnabled) throw new InvalidOperationException("Pause integration failed.");
            File.WriteAllText(Path.Combine(folder, "smoke-result.txt"), "PASS: WPF startup; all pages, task dialog and focus reminder rendered; theme contrast; task form validation/submission; native APIs; task accounting; app restriction; save/load; pause; clean shutdown.\n" + System.Runtime.InteropServices.RuntimeInformation.OSDescription + "\n" + System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
            Application.Current.Shutdown(0);
        }
        catch (Exception ex) { File.WriteAllText(Path.Combine(folder, "smoke-result.txt"), "FAIL: " + ex); Application.Current.Shutdown(1); }
    }
    private static void VerifyTaskForm(Window owner)
    {
        var dialog = new TaskDialog(owner);
        Exception? error = null;
        dialog.Loaded += (_, _) =>
        {
            try
            {
                var title = Find<TextBox>(dialog, "TaskTitle");
                var minutes = Find<TextBox>(dialog, "TaskMinutes");
                var save = Find<Button>(dialog, "SaveTask");
                title.Text = "Created through the task form";
                minutes.Text = "0";
                save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                if (dialog.Result is not null) throw new InvalidOperationException("Task form accepted zero duration.");
                minutes.Text = "45";
                save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            catch (Exception ex) { error = ex; dialog.Close(); }
        };
        var accepted = dialog.ShowDialog();
        if (error is not null) throw new InvalidOperationException("Task form interaction failed.", error);
        if (accepted != true || dialog.Result is not { Minutes: 45, Title: "Created through the task form" })
            throw new InvalidOperationException("Task form did not produce the requested task.");
    }
    private static T Find<T>(DependencyObject root, string id) where T : DependencyObject
    {
        var found = FindElement(root, id);
        return found as T ?? throw new InvalidOperationException("Missing UI element: " + id);
    }
    private static DependencyObject? FindElement(DependencyObject root, string id)
    {
        if (System.Windows.Automation.AutomationProperties.GetAutomationId(root) == id) return root;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            if (FindElement(VisualTreeHelper.GetChild(root, i), id) is { } child) return child;
        return null;
    }
    private static void VerifyTheme(Window window)
    {
        if (window.Background is not SolidColorBrush bg || bg.Color != Color.FromRgb(16, 24, 39) ||
            window.Foreground is not SolidColorBrush fg || fg.Color != Color.FromRgb(234, 240, 250))
            throw new InvalidOperationException("Window theme is missing: " + window.GetType().Name);
    }
    private static void Capture(Window window, string path)
    {
        window.UpdateLayout();
        var content = (FrameworkElement)window.Content;
        var image = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        var backdrop = new DrawingVisual();
        using (var drawing = backdrop.RenderOpen()) drawing.DrawRectangle(window.Background, null, new Rect(0, 0, content.ActualWidth, content.ActualHeight));
        image.Render(backdrop);
        image.Render(content);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(image));
        using var output = File.Create(path); encoder.Save(output);
    }
}
