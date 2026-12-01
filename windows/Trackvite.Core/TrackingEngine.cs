namespace Trackvite.Core;

public sealed class TrackingEngine(SavedState state)
{
    public SavedState State { get; } = state;
    public bool ScreenTimeEnabled { get; set; }
    public bool TasksEnabled { get; set; }
    private DateTimeOffset? previousTime;
    private string? previousApp;
    private bool previousIdle;
    private Guid? previousTask;
    private bool previousScreenTime;
    public FocusTask? ActiveTask(DateTimeOffset now) => TasksEnabled ? State.Tasks.FirstOrDefault(t => t.WindowStart(now) is not null) : null;
    public void ResetSample() { previousTime = null; previousApp = null; previousTask = null; }
    public void Sample(DateTimeOffset now, string? app, bool idle)
    {
        var day = DateOnly.FromDateTime(now.LocalDateTime);
        if (State.UsageDay != day) { State.UsageDay = day; State.AppSeconds.Clear(); }
        var active = ActiveTask(now);
        if (previousTime is { } before)
        {
            var seconds = (now - before).TotalSeconds;
            // Discard suspension, stalled UI, clock changes, and the first sample after resume.
            if (seconds is > 0 and <= 3 && previousApp is not null)
            {
                var midnight = new DateTimeOffset(now.LocalDateTime.Date, now.Offset);
                var todaySeconds = Math.Max(0, (now - (before > midnight ? before : midnight)).TotalSeconds);
                if (ScreenTimeEnabled && previousScreenTime && !idle && !previousIdle) Add(State.AppSeconds, previousApp, todaySeconds);
                if (active is not null && active.Id == previousTask && active.WindowStart(now) is { } start)
                {
                    var focusSeconds = Math.Min(seconds, Math.Max(0, (now - start).TotalSeconds));
                    if (idle || previousIdle) active.IdleSeconds += focusSeconds;
                    else Add(active.AppSeconds, previousApp, focusSeconds);
                }
            }
        }
        previousTime = now;
        previousApp = SavedState.ValidApp(app) ? app!.ToLowerInvariant() : null;
        previousIdle = idle;
        previousTask = active?.Id;
        previousScreenTime = ScreenTimeEnabled;
    }
    public string? BlockReason(string app, DateTimeOffset now)
    {
        var task = ActiveTask(now);
        if (task is not null && !task.WorkApps.Contains(app, StringComparer.OrdinalIgnoreCase) && task.BlockedApps.Contains(app, StringComparer.OrdinalIgnoreCase))
            return $"Stay with {task.Title}";
        if (!ScreenTimeEnabled) return null;
        var rule = State.Limits.FirstOrDefault(l => l.Enabled && string.Equals(l.App, app, StringComparison.OrdinalIgnoreCase));
        if (rule is not null && State.AppSeconds.GetValueOrDefault(app) >= rule.Minutes * 60.0)
            return rule.Minutes == 0 ? "This app is blocked" : "Daily allowance reached";
        return null;
    }
    private static void Add(Dictionary<string, double> counters, string app, double seconds)
    {
        if (counters.ContainsKey(app) || counters.Count < 512) counters[app] = counters.GetValueOrDefault(app) + seconds;
    }
}
