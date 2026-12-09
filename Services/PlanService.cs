using System.Net.Http.Json;
using System.Text.Json;
using FocusCompass.Models;

namespace FocusCompass.Services;

/// <summary>Loads the plan from wwwroot/data/priorities.json, the single file Chief edits.</summary>
public sealed class PlanService(HttpClient http)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    private Plan? _plan;

    public async Task<Plan> GetAsync()
    {
        // Cache-bust so a fresh deploy of the JSON shows up straight away.
        return _plan ??= await http.GetFromJsonAsync<Plan>($"data/priorities.json?v={DateTime.UtcNow.Ticks}", Options)
                         ?? new Plan();
    }
}
