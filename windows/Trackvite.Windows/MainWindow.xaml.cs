using System.Diagnostics;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Trackvite.Windows;

public partial class MainWindow : Window
{
    internal readonly StateStore Store;
    internal readonly TrackingEngine Engine;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly System.Windows.Forms.NotifyIcon tray;
    private readonly bool smoke;
    private string page = "tasks";
    private int ticks;
    private bool exitRequested;
    private bool locked;
    private bool suspended;
    private FocusShield? shield;
    private DateTimeOffset nextShield;
    private Guid? lastActive;
    private bool hadActive;
    public MainWindow(StateStore store, bool smokeTest = false)
    {
        InitializeComponent(); Store = store; Engine = new(store.Load()); smoke = smokeTest;
        tray = new System.Windows.Forms.NotifyIcon { Text = "Trackvite · Tracking off", Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!) ?? System.Drawing.SystemIcons.Application, Visible = !smoke };
        var menu = new System.Windows.Forms.ContextMenuStrip();
        menu.Items.Add("Open Trackvite", null, (_, _) => Dispatcher.Invoke(Reveal));
        menu.Items.Add("Pause all tracking", null, (_, _) => Dispatcher.Invoke(PauseAll));
        menu.Items.Add("Exit", null, (_, _) => Dispatcher.Invoke(() => { exitRequested = true; Close(); }));
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += (_, _) => Dispatcher.Invoke(Reveal);
        timer.Tick += (_, _) => Tick();
        Closing += OnClosing;
        SystemEvents.SessionSwitch += OnSessionSwitch;
        SystemEvents.PowerModeChanged += OnPower;
        Closed += (_, _) => { timer.Stop(); SystemEvents.SessionSwitch -= OnSessionSwitch; SystemEvents.PowerModeChanged -= OnPower; shield?.Close(); tray.Visible = false; tray.Dispose(); Store.Save(Engine.State); };
        RenderPage(); RefreshHeader();
        if (!smoke) timer.Start();
        Loaded += (_, _) => { if (Store.Error is { } error) MessageBox.Show(this, error, "Saved data needs attention", MessageBoxButton.OK, MessageBoxImage.Warning); };
    }
    internal void Reveal() { Show(); WindowState = WindowState.Normal; Activate(); }
    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!exitRequested && !smoke && Engine.State.MinimizeToTray)
        { e.Cancel = true; Hide(); tray.ShowBalloonTip(2500, "Trackvite is in the tray", "Tracking keeps its current state. Use the tray menu to pause or exit.", System.Windows.Forms.ToolTipIcon.Info); }
    }
    private void OnSessionSwitch(object sender, SessionSwitchEventArgs e) => Dispatcher.Invoke(() =>
    {
        if (e.Reason is SessionSwitchReason.SessionLock or SessionSwitchReason.SessionLogoff or SessionSwitchReason.RemoteDisconnect or SessionSwitchReason.ConsoleDisconnect) locked = true;
        if (e.Reason is SessionSwitchReason.SessionUnlock or SessionSwitchReason.SessionLogon or SessionSwitchReason.RemoteConnect or SessionSwitchReason.ConsoleConnect) locked = false;
        Engine.ResetSample(); Store.Save(Engine.State); if (locked) shield?.Close();
    });
    private void OnPower(object sender, PowerModeChangedEventArgs e) => Dispatcher.Invoke(() => { if (e.Mode == PowerModes.Suspend) suspended = true; if (e.Mode == PowerModes.Resume) suspended = false; Engine.ResetSample(); Store.Save(Engine.State); });
    private void Tick()
    {
        var now = DateTimeOffset.Now;
        if (locked || suspended) Engine.ResetSample();
        else
        {
            var (app, idle) = NativeActivity.Read();
            Engine.Sample(now, app, idle);
            if (app is not null && !idle && Engine.BlockReason(app, now) is { } reason && shield is null && now >= nextShield)
            {
                shield = new FocusShield(app, reason, Reveal);
                shield.Closed += (_, _) => { shield = null; nextShield = DateTimeOffset.Now.AddSeconds(30); Engine.ResetSample(); };
                shield.Show();
            }
            else if (shield is not null && app is not null && Engine.BlockReason(app, now) is null) shield.Close();
        }
        var active = Engine.ActiveTask(now);
        if (active?.Id != lastActive)
        {
            if (active is null && hadActive && IsVisible) StatusText.Text = "Focus session ended. Take a moment to recharge.";
            lastActive = active?.Id; hadActive = active is not null;
            RenderPage();
        }
        RefreshHeader();
        if (++ticks % 5 == 0 && page == "usage") RenderPage();
        if (ticks % 15 == 0) Save();
    }
    private void RefreshHeader()
    {
        var task = Engine.ActiveTask(DateTimeOffset.Now);
        TrackingButton.Content = Engine.ScreenTimeEnabled ? "Pause tracking" : "Start tracking";
        FocusTitle.Text = task?.Title ?? "A clear space to begin";
        FocusDetail.Text = task is null ? (Engine.TasksEnabled ? "Schedules are armed while Trackvite is running." : "Create a task, start it, or resume your schedules.") : $"{task.WorkApps.Count} work apps · {task.BlockedApps.Count} distractions · {Duration(task.AppSeconds.Values.Sum())} active";
        Countdown.Text = task?.WindowStart(DateTimeOffset.Now) is { } begin ? Duration(Math.Max(0, (begin.AddMinutes(task.Minutes) - DateTimeOffset.Now).TotalSeconds)) : "—";
        FinishButton.Visibility = task is null ? Visibility.Collapsed : Visibility.Visible;
        tray.Text = Engine.ScreenTimeEnabled || task is not null ? "Trackvite · Tracking active" : "Trackvite · Tracking off";
        if (Store.Error is { } error) StatusText.Text = error;
        else StatusText.Text = $"Screen Time {(Engine.ScreenTimeEnabled ? "on" : "off")}  ·  Tasks {(Engine.TasksEnabled ? "armed" : "paused")}  ·  Idle after 60s  ·  Saved locally";
    }
    private void Save() { Store.Save(Engine.State); RefreshHeader(); }
    private void Tracking_Click(object sender, RoutedEventArgs e) { Engine.ScreenTimeEnabled = !Engine.ScreenTimeEnabled; Engine.ResetSample(); shield?.Close(); RefreshHeader(); RenderPage(); }
    private void Finish_Click(object sender, RoutedEventArgs e)
    {
        var task = Engine.ActiveTask(DateTimeOffset.Now);
        if (task is null) return;
        if (!Confirm($"Finish “{task.Title}” now?")) return;
        task.Finish(DateTimeOffset.Now); Engine.ResetSample(); shield?.Close(); Save(); RenderPage();
    }
    internal void PauseAll() { Engine.ScreenTimeEnabled = false; Engine.TasksEnabled = false; Engine.ResetSample(); shield?.Close(); Save(); RenderPage(); }
    private void Tasks_Click(object sender, RoutedEventArgs e) => Navigate("tasks");
    private void Usage_Click(object sender, RoutedEventArgs e) => Navigate("usage");
    private void Limits_Click(object sender, RoutedEventArgs e) => Navigate("limits");
    private void Settings_Click(object sender, RoutedEventArgs e) => Navigate("settings");
    internal void Navigate(string target) { page = target; RenderPage(); }
    private void RenderPage()
    {
        PageContent.Children.Clear();
        switch (page)
        {
            case "tasks": RenderTasks(); break;
            case "usage": RenderUsage(); break;
            case "limits": RenderLimits(); break;
            default: RenderSettings(); break;
        }
        RefreshHeader();
    }
    private void RenderTasks()
    {
        PageTitle.Text = "Make room for focus"; PageSubtitle.Text = "Choose one thing. Give it your attention.";
        var actions = new WrapPanel();
        actions.Children.Add(ActionButton("+ New task", () =>
        {
            if (Engine.State.Tasks.Count >= 100) { Info("You have 100 tasks. Delete an old task first."); return; }
            var dialog = new TaskDialog(this);
            if (dialog.ShowDialog() == true && dialog.Result is { } task) { Engine.State.Tasks.Add(task); Save(); RenderPage(); }
        }, true));
        actions.Children.Add(ActionButton(Engine.TasksEnabled ? "Pause tasks" : "Resume schedules", () => { Engine.TasksEnabled = !Engine.TasksEnabled; Engine.ResetSample(); shield?.Close(); Save(); RenderPage(); }));
        PageContent.Children.Add(actions);
        PageContent.Children.Add(Note("Schedules run while Trackvite is open and tasks are armed. After relaunch, resume them explicitly. Overlapping tasks run one at a time in list order."));
        if (Engine.State.Tasks.Count == 0) { PageContent.Children.Add(Card("Your next focused session starts here", "Add a name, a duration and the apps you need. You can start now or schedule for later.")); return; }
        foreach (var task in Engine.State.Tasks.OrderBy(t => t.Completed).ThenBy(t => t.Start))
        {
            var panel = new StackPanel();
            panel.Children.Add(Heading(task.Title));
            panel.Children.Add(Note($"{task.Minutes} min · {task.Start.LocalDateTime:g}{(task.Daily ? " · Daily" : "")} · {(task.Completed ? "Completed" : task.Enabled ? "Ready" : "Disabled")}"));
            var total = task.AppSeconds.Values.Sum();
            var work = task.AppSeconds.Where(p => task.WorkApps.Contains(p.Key, StringComparer.OrdinalIgnoreCase)).Sum(p => p.Value);
            panel.Children.Add(Note($"Active {Duration(total)} · Work {Duration(work)} · Other {Duration(total - work)} · Idle {Duration(task.IdleSeconds)}"));
            if (task.AppSeconds.Count > 0) panel.Children.Add(Note(string.Join("   ·   ", task.AppSeconds.OrderByDescending(p => p.Value).Take(5).Select(p => $"{p.Key} {Duration(p.Value)}"))));
            var row = new WrapPanel();
            row.Children.Add(ActionButton("Start now", () =>
            {
                var active = Engine.ActiveTask(DateTimeOffset.Now);
                if (active is not null && active.Id != task.Id) { Info("Finish the current task before starting another."); return; }
                if (task.Daily && !Confirm("Start this daily task now? Its daily start time will also change.")) return;
                task.Start = DateTimeOffset.Now; task.Completed = false; task.Enabled = true; task.SkippedDay = null;
                Engine.TasksEnabled = true; Engine.ResetSample(); Save(); RenderPage();
            }));
            row.Children.Add(ActionButton(task.Enabled ? "Disable" : "Enable", () => { task.Enabled = !task.Enabled; Engine.ResetSample(); Save(); RenderPage(); }));
            row.Children.Add(ActionButton("Delete", () => { if (!Confirm($"Delete “{task.Title}” and its task statistics?")) return; Engine.State.Tasks.Remove(task); Engine.ResetSample(); Save(); RenderPage(); }));
            panel.Children.Add(row); PageContent.Children.Add(WrapCard(panel));
        }
    }
    private void RenderUsage()
    {
        PageTitle.Text = "A little perspective"; PageSubtitle.Text = $"App activity · today, {Engine.State.UsageDay:dd MMM yyyy}";
        var total = Engine.State.AppSeconds.Values.Sum();
        PageContent.Children.Add(Card(Duration(total) + " active today", "Only foreground app time counts. Idle, locked, suspended and closed periods are excluded. Trackvite itself is excluded."));
        if (total == 0) PageContent.Children.Add(Note("Start tracking, then use another app. Your activity will appear here. Task activity is tracked separately."));
        foreach (var (app, seconds) in Engine.State.AppSeconds.OrderByDescending(p => p.Value))
        {
            var panel = new StackPanel();
            var row = new DockPanel(); var amount = new TextBlock { Text = Duration(seconds), Foreground = (Brush)FindResource("Accent") }; DockPanel.SetDock(amount, Dock.Right); row.Children.Add(amount); row.Children.Add(Heading(app)); panel.Children.Add(row);
            panel.Children.Add(new ProgressBar { Value = total > 0 ? seconds / total * 100 : 0, Maximum = 100, Height = 5, Margin = new Thickness(0, 12, 0, 0), Foreground = (Brush)FindResource("Accent"), Background = new SolidColorBrush(Color.FromRgb(44, 61, 86)), BorderThickness = new Thickness(0) });
            PageContent.Children.Add(WrapCard(panel));
        }
    }
    private void RenderLimits()
    {
        PageTitle.Text = "Protect your attention"; PageSubtitle.Text = "Daily app allowances, with room to change your mind.";
        PageContent.Children.Add(Note("Limits work while Screen Time is on. A focus reminder appears over the app; apps are never terminated. This is a voluntary aid. Website blocking is not included in this alpha."));
        var panel = new StackPanel();
        panel.Children.Add(Heading("Add or update an app limit"));
        panel.Children.Add(Note("Executable name, for example discord.exe. Set 0 minutes to block immediately."));
        var app = new TextBox { MaxLength = 260, ToolTip = "Executable name including .exe" };
        var minutes = new TextBox { Text = "30", MaxLength = 4, ToolTip = "Daily minutes (0–1440)" };
        panel.Children.Add(new TextBlock { Text = "Application (.exe)" }); panel.Children.Add(app);
        panel.Children.Add(new TextBlock { Text = "Daily minutes" }); panel.Children.Add(minutes);
        panel.Children.Add(ActionButton("Save limit", () =>
        {
            var name = app.Text.Trim().ToLowerInvariant();
            if (!SavedState.ValidApp(name) || name.Equals("trackvite.exe", StringComparison.OrdinalIgnoreCase)) { Info("Enter an executable name such as discord.exe. Trackvite cannot limit itself."); return; }
            if (!int.TryParse(minutes.Text, out var value) || value is < 0 or > 1440) { Info("Use 0–1440 minutes."); return; }
            var limit = Engine.State.Limits.FirstOrDefault(l => l.App.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (limit is null) { if (Engine.State.Limits.Count >= 64) { Info("Remove an old limit before adding another (maximum 64)."); return; } limit = new AppLimit { App = name }; Engine.State.Limits.Add(limit); }
            limit.Minutes = value; limit.Enabled = true; Save(); RenderPage();
        }, true));
        PageContent.Children.Add(WrapCard(panel));
        foreach (var limit in Engine.State.Limits.ToList())
        {
            var item = new StackPanel(); item.Children.Add(Heading(limit.App));
            item.Children.Add(Note($"{(limit.Minutes == 0 ? "Block now" : limit.Minutes + " min / day")} · Used {Duration(Engine.State.AppSeconds.GetValueOrDefault(limit.App))} · {(limit.Enabled ? "Enabled" : "Paused")}"));
            var row = new WrapPanel();
            row.Children.Add(ActionButton(limit.Enabled ? "Pause" : "Enable", () => { limit.Enabled = !limit.Enabled; shield?.Close(); Save(); RenderPage(); }));
            row.Children.Add(ActionButton("Remove", () => { Engine.State.Limits.Remove(limit); shield?.Close(); Save(); RenderPage(); }));
            item.Children.Add(row); PageContent.Children.Add(WrapCard(item));
        }
    }
    private void RenderSettings()
    {
        PageTitle.Text = "Your space, your rules"; PageSubtitle.Text = "Trackvite Windows · 0.1.0-alpha.1";
        PageContent.Children.Add(Card("Private by default", "No accounts, analytics, network requests, screenshots, keystrokes or window titles. Only executable names, durations, tasks and app rules are stored locally. Data is not encrypted by Trackvite."));
        var panel = new StackPanel(); panel.Children.Add(Heading("Behaviour & local data"));
        var checkbox = new CheckBox { Content = "Keep running in the system tray when I close the window", IsChecked = Engine.State.MinimizeToTray };
        checkbox.Click += (_, _) => { Engine.State.MinimizeToTray = checkbox.IsChecked == true; Save(); }; panel.Children.Add(checkbox);
        panel.Children.Add(Note("Tracking is always off after launch. Start tracking or resume task schedules explicitly. Closing to tray preserves the current state; use Exit to stop completely."));
        panel.Children.Add(Note("Data: " + Store.FilePath));
        panel.Children.Add(Note("Saved every 15 seconds, on changes, lock, suspend and exit. A crash can lose the last unsaved interval. state.json.bak holds the previous save. Back up both before troubleshooting."));
        var row = new WrapPanel();
        row.Children.Add(ActionButton("Open data folder", () => { Directory.CreateDirectory(Path.GetDirectoryName(Store.FilePath)!); Process.Start(new ProcessStartInfo("explorer.exe", Path.GetDirectoryName(Store.FilePath)!) { UseShellExecute = true }); }));
        row.Children.Add(ActionButton("Pause everything", PauseAll));
        row.Children.Add(ActionButton("Exit Trackvite", () => { exitRequested = true; Close(); })); panel.Children.Add(row); PageContent.Children.Add(WrapCard(panel));
        PageContent.Children.Add(Card("What this alpha includes", "Focus tasks, daily schedules, app activity, idle detection, daily app limits, focus reminders and local persistence. Browser tabs, website rules, OCR, attached materials, cloud sync, auto-start and an installer are not available yet. macOS data is not imported."));
        PageContent.Children.Add(Card("Early testing build", "Unsigned portable build for Windows 11 x64 / ARM64. SmartScreen may warn. No administrator access is required. Automated Windows checks cover startup and rendering, but do not replace manual testing on a physical computer."));
    }
    private bool Confirm(string message) => MessageBox.Show(this, message, "Trackvite", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    private void Info(string message) => MessageBox.Show(this, message, "Trackvite", MessageBoxButton.OK, MessageBoxImage.Information);
    private static TextBlock Heading(string text) => new() { Text = text, FontSize = 18, FontWeight = FontWeights.SemiBold };
    private TextBlock Note(string text) => new() { Text = text, Foreground = (Brush)FindResource("Muted"), Margin = new Thickness(0, 8, 0, 12), FontSize = 13 };
    private Border WrapCard(UIElement child) => new() { Style = (Style)FindResource("Card"), Child = child };
    private Border Card(string title, string detail) { var p = new StackPanel(); p.Children.Add(Heading(title)); p.Children.Add(Note(detail)); return WrapCard(p); }
    private Button ActionButton(string label, Action action, bool primary = false)
    {
        var button = new Button { Content = label };
        if (primary) { button.Background = (Brush)FindResource("Accent"); button.Foreground = new SolidColorBrush(Color.FromRgb(16, 37, 29)); }
        button.Click += (_, _) => action(); return button;
    }
    internal static string Duration(double seconds) { var t = TimeSpan.FromSeconds(Math.Min(seconds, TimeSpan.MaxValue.TotalSeconds / 2)); return t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes:00}m" : $"{t.Minutes:00}:{t.Seconds:00}"; }
}
