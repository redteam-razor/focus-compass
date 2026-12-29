using System.Text.Json;
using Microsoft.JSInterop;

namespace FocusCompass.Services;

/// <summary>What Reid changes on the page: ticks, his own tasks and the show/hide choice.
/// Kept in this browser only, so nothing typed here reaches the public site.</summary>
public sealed class LocalState
{
    /// <summary>Task key to done or not done, only where it differs from the JSON files.</summary>
    public Dictionary<string, bool> Ticks { get; set; } = [];
    public List<LocalTask> Added { get; set; } = [];
    public bool HideDone { get; set; }
}

public sealed class LocalTask
{
    public string Id { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Title { get; set; } = "";
    public bool Done { get; set; }
}

public sealed class LocalStore(IJSRuntime js)
{
    private const string Key = "focus-compass.v1";
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>False when the browser refused the last save.</summary>
    public bool Saved { get; private set; } = true;

    public async Task<LocalState> LoadAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (!string.IsNullOrEmpty(json)) return JsonSerializer.Deserialize<LocalState>(json, Options) ?? new();
        }
        catch (JSException) { Saved = false; }
        catch (JsonException) { }
        return new();
    }

    public async Task SaveAsync(LocalState state)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(state, Options));
            Saved = true;
        }
        catch (JSException) { Saved = false; }
    }
}
