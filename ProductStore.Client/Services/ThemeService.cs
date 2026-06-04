using Microsoft.JSInterop;

namespace ProductStore.Client.Services;

public class ThemeService
{
    private const string StorageKey = "theme";
    private readonly IJSRuntime _js;

    public string CurrentTheme { get; private set; } = "light";

    public event Action? OnThemeChanged;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task InitializeAsync()
    {
        var saved = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        CurrentTheme = saved == "dark" ? "dark" : "light";
        await ApplyThemeAsync();
    }

    public async Task ToggleAsync()
    {
        CurrentTheme = CurrentTheme == "light" ? "dark" : "light";
        await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, CurrentTheme);
        await ApplyThemeAsync();
        OnThemeChanged?.Invoke();
    }

    private async Task ApplyThemeAsync()
    {
        await _js.InvokeVoidAsync("document.documentElement.setAttribute", "data-theme", CurrentTheme);
    }
}
