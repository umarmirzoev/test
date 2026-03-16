using Microsoft.JSInterop;

namespace Volna.Storefront.Services;

public class BrowserStorageService
{
    private readonly IJSRuntime _js;

    public BrowserStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public ValueTask SetItemAsync(string key, string value) =>
        _js.InvokeVoidAsync("volnaStorage.set", key, value);

    public ValueTask<string?> GetItemAsync(string key) =>
        _js.InvokeAsync<string?>("volnaStorage.get", key);

    public ValueTask RemoveItemAsync(string key) =>
        _js.InvokeVoidAsync("volnaStorage.remove", key);
}
