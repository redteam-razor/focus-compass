using System.Net.Http.Json;
using System.Text.Json;
using FocusCompass.Models;

namespace FocusCompass.Services;

/// <summary>Loads the JSON files under wwwroot/data, the only files Chief edits, and lays the
/// ticks and tasks made in this browser over them.</summary>
public sealed class PlanService(HttpClient http, LocalStore store)
{
    private const string AddedArea = "Added by me";
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    private Plan? _plan;
    private TodaySnapshot? _today;
    private LocalState? _local;

    // Cache-bust so a fresh deploy of the JSON shows up straight away.
    private static string Bust => $"?v={DateTime.UtcNow.Ticks}";

    public bool HideDone => _local?.HideDone ?? false;
    public bool Saved => store.Saved;

    public async Task<Plan> GetAsync()
    {
        if (_plan is not null) return _plan;
        var plan = await http.GetFromJsonAsync<Plan>("data/priorities.json" + Bust, Options) ?? new Plan();
        var local = await LocalAsync();
        foreach (var p in plan.Priorities)
        {
            foreach (var a in p.Areas)
                foreach (var t in a.Tasks)
                {
                    t.FileStatus = t.Status;
                    if (local.Ticks.TryGetValue(Key(p, a, t), out var done)) t.Status = Resolve(t, done);
                }
            foreach (var mine in local.Added.Where(x => x.Priority == p.Id)) Show(p, mine);
        }
        return _plan = plan;
    }

    public async Task<TodaySnapshot> GetTodayAsync()
    {
        if (_today is not null) return _today;
        try
        {
            _today = await http.GetFromJsonAsync<TodaySnapshot>("data/today.json" + Bust, Options);
        }
        catch (HttpRequestException) { }
        _today ??= new TodaySnapshot();
        var local = await LocalAsync();
        foreach (var s in _today.Shortlist)
            if (local.Ticks.TryGetValue(Key(_today, s), out var done)) s.Done = done;
        return _today;
    }

    public async Task ToggleAsync(Priority p, Area a, TaskItem t)
    {
        var local = await LocalAsync();
        var done = !t.IsDone;
        t.Status = Resolve(t, done);
        if (t.LocalId is not null)
        {
            if (local.Added.FirstOrDefault(x => x.Id == t.LocalId) is { } mine) mine.Done = done;
        }
        else if (done == (t.FileStatus == Status.Done)) local.Ticks.Remove(Key(p, a, t));
        else local.Ticks[Key(p, a, t)] = done;
        await store.SaveAsync(local);
    }

    public async Task ToggleAsync(TodaySnapshot today, ShortlistItem s)
    {
        var local = await LocalAsync();
        s.Done = !s.Done;
        local.Ticks[Key(today, s)] = s.Done;
        await store.SaveAsync(local);
    }

    public async Task AddAsync(Priority p, string title)
    {
        title = title.Trim();
        if (title.Length == 0) return;
        var local = await LocalAsync();
        var mine = new LocalTask { Id = Guid.NewGuid().ToString("N"), Priority = p.Id, Title = title };
        local.Added.Add(mine);
        Show(p, mine);
        await store.SaveAsync(local);
    }

    public async Task RemoveAsync(Priority p, Area a, TaskItem t)
    {
        if (t.LocalId is null) return;
        var local = await LocalAsync();
        local.Added.RemoveAll(x => x.Id == t.LocalId);
        a.Tasks.RemoveAll(x => x.LocalId == t.LocalId);
        if (a.Tasks.Count == 0) p.Areas.Remove(a);
        await store.SaveAsync(local);
    }

    public async Task SetHideDoneAsync(bool hide)
    {
        var local = await LocalAsync();
        local.HideDone = hide;
        await store.SaveAsync(local);
    }

    private async Task<LocalState> LocalAsync() => _local ??= await store.LoadAsync();

    private static Status Resolve(TaskItem t, bool done) =>
        done ? Status.Done : t.FileStatus == Status.Done ? Status.Todo : t.FileStatus;

    private static void Show(Priority p, LocalTask mine)
    {
        var area = p.Areas.FirstOrDefault(a => a.Name == AddedArea);
        if (area is null) p.Areas.Insert(0, area = new Area { Name = AddedArea });
        area.Tasks.Add(new TaskItem { Title = mine.Title, LocalId = mine.Id, Status = mine.Done ? Status.Done : Status.Todo });
    }

    private static string Key(Priority p, Area a, TaskItem t) => $"{p.Id}|{a.Name}|{t.Title}";
    private static string Key(TodaySnapshot today, ShortlistItem s) => $"shortlist|{today.Generated:yyyy-MM-dd}|{s.Title}";
}
