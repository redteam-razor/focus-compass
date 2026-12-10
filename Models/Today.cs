namespace FocusCompass.Models;

/// <summary>Snapshot of the calendar and the to-do shortlist, from wwwroot/data/today.json.</summary>
public sealed record TodaySnapshot
{
    public DateTimeOffset Generated { get; init; }
    public List<CalendarDay> Days { get; init; } = [];
    public List<ShortlistItem> Shortlist { get; init; } = [];
}

public sealed record CalendarDay
{
    public DateOnly Date { get; init; }
    public List<CalendarEvent> Events { get; init; } = [];

    /// <summary>Opens Google Calendar on this day (works where Google isn't blocked).</summary>
    public string GoogleLink => $"https://calendar.google.com/calendar/r/day/{Date.Year}/{Date.Month}/{Date.Day}";
}

public sealed record CalendarEvent
{
    public string Title { get; init; } = "";
    public string? Start { get; init; }
    public string? End { get; init; }
    public bool AllDay { get; init; }
    /// <summary>A long background block (such as the work day) shown as a band, not a row.</summary>
    public bool Block { get; init; }
    /// <summary>Priority id or a general kind (work, family, health, deen, craft, consultancy, personal).</summary>
    public string Kind { get; init; } = "personal";
}

public sealed record ShortlistItem
{
    public string Title { get; init; } = "";
    public bool Done { get; init; }
    public string Priority { get; init; } = "";
    public DateOnly? Due { get; init; }
}
