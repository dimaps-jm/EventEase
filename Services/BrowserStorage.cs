using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.JSInterop;

namespace EventEase.Services;

/// <summary>
/// Thin wrapper over the browser's localStorage. Failures (storage disabled,
/// quota exceeded, corrupt data) are swallowed so the app keeps working in memory.
/// </summary>
public class BrowserStorage(IJSRuntime js)
{
    public async Task<T?> GetAsync<T>(string key, JsonTypeInfo<T> typeInfo)
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize(json, typeInfo);
        }
        catch (Exception ex) when (ex is JSException or JsonException)
        {
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, JsonTypeInfo<T> typeInfo)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value, typeInfo));
        }
        catch (JSException)
        {
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.removeItem", key);
        }
        catch (JSException)
        {
        }
    }
}
