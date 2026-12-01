namespace Trackvite.Core;

public sealed class FocusTask
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public int Minutes { get; set; } = 25;
    public DateTimeOffset Start { get; set; } = DateTimeOffset.Now;
    public bool Daily { get; set; }
    public bool Enabled { get; set; } = true;
    public bool Completed { get; set; }
    public DateOnly? SkippedDay { get; set; }
    public List<string> WorkApps { get; set; } = [];
    public List<string> BlockedApps { get; set; } = [];
    public Dictionary<string, double> AppSeconds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public double IdleSeconds { get; set; }
    public DateTimeOffset? WindowStart(DateTimeOffset now)
    {
        if (!Enabled || Completed) return null;
        if (!Daily) return Start <= now && now < Start.AddMinutes(Minutes) ? Start : null;
        var localNow = TimeZoneInfo.ConvertTime(now, TimeZoneInfo.Local);
        var localStart = TimeZoneInfo.ConvertTime(Start, TimeZoneInfo.Local);
        foreach (var day in new[] { localNow.Date.AddDays(-1), localNow.Date })
        {
            var wall = DateTime.SpecifyKind(day + localStart.TimeOfDay, DateTimeKind.Unspecified);
            if (TimeZoneInfo.Local.IsInvalidTime(wall)) continue;
            var begin = new DateTimeOffset(wall, TimeZoneInfo.Local.GetUtcOffset(wall));
            if (begin >= Start && begin <= now && now < begin.AddMinutes(Minutes) && SkippedDay != DateOnly.FromDateTime(day)) return begin;
        }
        return null;
    }
    public void Finish(DateTimeOffset now)
    {
        var start = WindowStart(now);
        if (Daily && start is not null) SkippedDay = DateOnly.FromDateTime(start.Value.LocalDateTime);
        else Completed = true;
    }
}

public sealed class AppLimit
{
    public string App { get; set; } = "";
    public int Minutes { get; set; }
    public bool Enabled { get; set; } = true;
}

public sealed class SavedState
{
    public int Version { get; set; } = 1;
    public List<FocusTask> Tasks { get; set; } = [];
    public List<AppLimit> Limits { get; set; } = [];
    public DateOnly UsageDay { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public Dictionary<string, double> AppSeconds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public bool MinimizeToTray { get; set; } = true;
    public bool IsValid() => Version == 1 && Tasks is { Count: <= 100 } && Limits is { Count: <= 64 } &&
        ValidCounters(AppSeconds) && Tasks.All(t => t is not null && t.Title is { Length: > 0 and <= 120 } &&
        t.Minutes is >= 1 and <= 1440 && t.Start.Year is >= 2000 and <= 9998 &&
        t.WorkApps is { Count: <= 20 } && t.WorkApps.All(ValidApp) && t.BlockedApps is { Count: <= 64 } && t.BlockedApps.All(ValidApp) &&
        ValidCounters(t.AppSeconds) && double.IsFinite(t.IdleSeconds) && t.IdleSeconds >= 0) &&
        Tasks.Select(t => t.Id).Distinct().Count() == Tasks.Count &&
        Limits.All(l => l is not null && ValidApp(l.App) && l.Minutes is >= 0 and <= 1440) &&
        Limits.Select(l => l.App).Distinct(StringComparer.OrdinalIgnoreCase).Count() == Limits.Count;
    public static bool ValidApp(string? value) => value is { Length: > 4 and <= 260 } && value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
        !value.Any(c => char.IsControl(c) || "\\/:*?\"<>|".Contains(c)) && value != ".exe";
    private static bool ValidCounters(Dictionary<string, double>? counters) => counters is { Count: <= 512 } &&
        counters.All(p => ValidApp(p.Key) && double.IsFinite(p.Value) && p.Value >= 0);
}
