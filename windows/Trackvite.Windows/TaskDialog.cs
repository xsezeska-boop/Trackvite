using System.Globalization;

namespace Trackvite.Windows;

internal sealed class TaskDialog : Window
{
    private readonly TextBox title = new() { MaxLength = 120 };
    private readonly TextBox minutes = new() { Text = "25", MaxLength = 4 };
    private readonly DatePicker date = new() { SelectedDate = DateTime.Today, Margin = new Thickness(0, 5, 0, 12) };
    private readonly TextBox time = new() { Text = DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture), MaxLength = 5 };
    private readonly CheckBox daily = new() { Content = "Repeat daily at this local time" };
    private readonly TextBox work = new() { ToolTip = "Executable names separated by commas, e.g. code.exe, devenv.exe" };
    private readonly TextBox blocked = new() { ToolTip = "Executable names separated by commas, e.g. discord.exe" };
    private readonly TextBlock error = new() { Foreground = Brushes.LightSalmon, Margin = new Thickness(0, 8, 0, 0) };
    public FocusTask? Result { get; private set; }
    public TaskDialog(Window owner)
    {
        Style = (Style)FindResource(typeof(Window)); Owner = owner;
        System.Windows.Automation.AutomationProperties.SetAutomationId(title, "TaskTitle");
        System.Windows.Automation.AutomationProperties.SetAutomationId(minutes, "TaskMinutes");
        Title = "New focus task"; Width = 540; Height = 730; MinHeight = 550; ResizeMode = ResizeMode.CanResize; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(26, 20, 26, 8) };
        var footer = new StackPanel { Margin = new Thickness(26, 8, 26, 20) };
        var layout = new DockPanel();
        DockPanel.SetDock(footer, Dock.Bottom); layout.Children.Add(footer);
        layout.Children.Add(new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = layout;
        panel.Children.Add(new TextBlock { Text = "One task, a little more focus.", FontSize = 23, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 20) });
        Field(panel, "Task name", title); Field(panel, "Duration · 1–1440 minutes", minutes);
        Field(panel, "Start date", date); Field(panel, "Start time · HH:mm", time); panel.Children.Add(daily);
        Field(panel, "Work apps · executable names, comma separated", work); panel.Children.Add(PickButton(work));
        Field(panel, "Distracting apps · executable names, comma separated", blocked); panel.Children.Add(PickButton(blocked));
        panel.Children.Add(new TextBlock { Text = "Work apps take priority over task distractions. Global app limits still apply. Website rules are not available in this alpha.", Foreground = (Brush)FindResource("Muted"), FontSize = 12, Margin = new Thickness(0, 10, 0, 10) });
        var save = new Button { Content = "Create task", IsDefault = true, Background = (Brush)FindResource("Accent"), Foreground = Brushes.Black };
        System.Windows.Automation.AutomationProperties.SetAutomationId(save, "SaveTask");
        save.Click += (_, _) => Save(); footer.Children.Add(save); footer.Children.Add(error);
        Loaded += (_, _) => title.Focus();
    }
    private Button PickButton(TextBox target)
    {
        var button = new Button { Content = "Choose running apps…", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 12 };
        button.Click += (_, _) =>
        {
            var picker = new Window { Style = (Style)FindResource(typeof(Window)), Owner = this, Title = "Running applications", Width = 400, Height = 440, WindowStartupLocation = WindowStartupLocation.CenterOwner };
            var dock = new DockPanel { Margin = new Thickness(20) };
            var add = new Button { Content = "Use selected apps" }; DockPanel.SetDock(add, Dock.Bottom); dock.Children.Add(add);
            var list = new ListBox { SelectionMode = SelectionMode.Multiple, ItemsSource = NativeActivity.RunningApps() }; dock.Children.Add(list); picker.Content = dock;
            add.Click += (_, _) => { target.Text = string.Join(", ", list.SelectedItems.Cast<string>()); picker.Close(); }; picker.ShowDialog();
        };
        return button;
    }
    private static void Field(Panel panel, string label, UIElement element) { panel.Children.Add(new TextBlock { Text = label }); panel.Children.Add(element); }
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(title.Text)) { error.Text = "Give your task a name."; return; }
        if (!int.TryParse(minutes.Text, out var duration) || duration is < 1 or > 1440) { error.Text = "Choose a duration from 1 to 1440 minutes."; return; }
        if (date.SelectedDate is not { } day || !TimeOnly.TryParseExact(time.Text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var clock)) { error.Text = "Choose a date and use HH:mm for the time."; return; }
        var start = DateTime.SpecifyKind(day.Date + clock.ToTimeSpan(), DateTimeKind.Unspecified);
        if (TimeZoneInfo.Local.IsInvalidTime(start)) { error.Text = "This local time is skipped by daylight saving time. Choose another time."; return; }
        if (start.Year is < 2000 or > 9998) { error.Text = "Choose a year from 2000 to 9998."; return; }
        var workApps = ParseApps(work.Text); var blockedApps = ParseApps(blocked.Text);
        if (workApps.Count > 20 || blockedApps.Count > 64 || workApps.Concat(blockedApps).Any(a => !SavedState.ValidApp(a))) { error.Text = "Use executable names such as code.exe. Maximum 20 work apps and 64 distractions."; return; }
        Result = new FocusTask { Title = title.Text.Trim(), Minutes = duration, Start = new DateTimeOffset(start), Daily = daily.IsChecked == true, WorkApps = workApps, BlockedApps = blockedApps.Except(workApps, StringComparer.OrdinalIgnoreCase).ToList() };
        DialogResult = true;
    }
    internal static List<string> ParseApps(string text) => text.Split([',', ';', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(s => s.ToLowerInvariant()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
}
