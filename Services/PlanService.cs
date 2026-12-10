using System.Net.Http.Json;
using System.Text.Json;
using FocusCompass.Models;

namespace FocusCompass.Services;

/// <summary>Loads the JSON files under wwwroot/data, the only files Chief edits.</summary>
public sealed class PlanService(HttpClient http)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    private Plan? _plan;
    private TodaySnapshot? _today;

    // Cache-bust so a fresh deploy of the JSON shows up straight away.
    private static string Bust => $"?v={DateTime.UtcNow.Ticks}";

    public async Task<Plan> GetAsync() =>
        _plan ??= await http.GetFromJsonAsync<Plan>("data/priorities.json" + Bust, Options) ?? new Plan();

    public async Task<TodaySnapshot> GetTodayAsync()
    {
        if (_today is not null) return _today;
        try
        {
            _today = await http.GetFromJsonAsync<TodaySnapshot>("data/today.json" + Bust, Options);
        }
        catch (HttpRequestException) { }
        return _today ??= new TodaySnapshot();
    }
}
