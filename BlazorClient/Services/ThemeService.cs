using Microsoft.JSInterop;

namespace BlazorClient.Services;

public sealed class ThemeService(IJSRuntime js)
{
    public async ValueTask<string> ApplySavedAsync()
        => await js.InvokeAsync<string>("theme.applySaved");

    public async ValueTask<string> GetAsync()
        => await js.InvokeAsync<string>("theme.get");

    public async ValueTask SetAsync(string value)
        => await js.InvokeVoidAsync("theme.set", value);
}

