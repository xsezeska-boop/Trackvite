namespace Trackvite.Windows;

internal sealed class FocusShield : Window
{
    public FocusShield(string app, string reason, Action manage)
    {
        Style = (Style)FindResource(typeof(Window)); Title = "Trackvite · Focus reminder"; Width = 480; Height = 285; ResizeMode = ResizeMode.NoResize; Topmost = true; ShowInTaskbar = false; WindowStartupLocation = WindowStartupLocation.CenterScreen;
        var panel = new StackPanel { Margin = new Thickness(28) };
        panel.Children.Add(new TextBlock { Text = "A moment to refocus", FontSize = 26, FontWeight = FontWeights.SemiBold });
        panel.Children.Add(new TextBlock { Text = reason, Margin = new Thickness(0, 14, 0, 6) });
        panel.Children.Add(new TextBlock { Text = app + " · Switch to a work app to continue.", Foreground = (Brush)FindResource("Muted") });
        var row = new WrapPanel { Margin = new Thickness(0, 20, 0, 0) };
        var settings = new Button { Content = "Manage focus" }; settings.Click += (_, _) => { manage(); Close(); };
        var dismiss = new Button { Content = "Dismiss for 30 seconds" }; dismiss.Click += (_, _) => Close();
        row.Children.Add(settings); row.Children.Add(dismiss); panel.Children.Add(row); Content = panel;
    }
}
