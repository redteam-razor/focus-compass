using System.Text.Json.Serialization;

namespace FocusCompass.Models;

public sealed record Plan
{
    public string Owner { get; init; } = "";
    public string Vision { get; init; } = "";
    public string Season { get; init; } = "";
    public DateOnly Updated { get; init; }
    public List<string> Principles { get; init; } = [];
    public List<Priority> Priorities { get; init; } = [];

    public IEnumerable<TaskItem> AllTasks => Priorities.SelectMany(p => p.Tasks);
    public double Progress => Ratio(AllTasks);

    public IEnumerable<(Priority Priority, Area Area, TaskItem Task)> FocusTasks =>
        from p in Priorities.OrderBy(p => p.Rank)
        from a in p.Areas
        from t in a.Tasks
        where t.Focus && t.Status != Status.Done
        select (p, a, t);

    public IEnumerable<(Priority Priority, Milestone Milestone)> UpcomingMilestones(DateOnly today) =>
        Priorities.SelectMany(p => p.Milestones.Select(m => (p, m)))
                  .Where(x => !x.m.Done && x.m.Date >= today.AddDays(-14))
                  .OrderBy(x => x.m.Date);

    internal static double Ratio(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.ToList();
        if (list.Count == 0) return 0;
        var score = list.Sum(t => t.Status switch { Status.Done => 1.0, Status.Doing => 0.4, _ => 0 });
        return score / list.Count;
    }
}

public sealed record Priority
{
    public string Id { get; init; } = "";
    public int Rank { get; init; }
    public string Name { get; init; } = "";
    public string Icon { get; init; } = "";
    public string Color { get; init; } = "#7c9cff";
    public string Why { get; init; } = "";
    public string Outcome { get; init; } = "";
    public List<Area> Areas { get; init; } = [];
    public List<Milestone> Milestones { get; init; } = [];

    public IEnumerable<TaskItem> Tasks => Areas.SelectMany(a => a.Tasks);
    public double Progress => Plan.Ratio(Tasks);
    public int Count(Status s) => Tasks.Count(t => t.Status == s);
    public Milestone? NextMilestone => Milestones.Where(m => !m.Done).OrderBy(m => m.Date).FirstOrDefault();
}

public sealed record Area
{
    public string Name { get; init; } = "";
    public string Note { get; init; } = "";
    public List<TaskItem> Tasks { get; init; } = [];
    public double Progress => Plan.Ratio(Tasks);
}

public sealed record TaskItem
{
    public string Title { get; init; } = "";
    public Status Status { get; set; }
    public DateOnly? Due { get; init; }
    public bool Focus { get; init; }
    /// <summary>A habit that repeats every day; shown with a "Daily" tag.</summary>
    public bool Daily { get; init; }
    public string Note { get; init; } = "";

    /// <summary>Set only on tasks added in the browser; those can be removed there too.</summary>
    [JsonIgnore] public string? LocalId { get; init; }
    /// <summary>The status in the JSON file, before any tick made in the browser.</summary>
    [JsonIgnore] public Status FileStatus { get; set; }
    [JsonIgnore] public bool IsDone => Status == Status.Done;
}

public sealed record Milestone
{
    public string Title { get; init; } = "";
    public DateOnly Date { get; init; }
    public bool Done { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<Status>))]
public enum Status { Todo, Doing, Blocked, Done }
