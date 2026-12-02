using Microsoft.JSInterop;

namespace Demo.EmployeeMgmt.Web.Client.Authentication;

public sealed class BrowserTokenStore(IJSRuntime jsRuntime)
{
    private const string StorageKey = "demo-employee-mgmt.jwt";

    public ValueTask<string?> GetTokenAsync(CancellationToken cancellationToken = default) =>
        jsRuntime.InvokeAsync<string?>("localStorage.getItem", cancellationToken, StorageKey);

    public ValueTask SetTokenAsync(string token, CancellationToken cancellationToken = default) =>
        jsRuntime.InvokeVoidAsync("localStorage.setItem", cancellationToken, StorageKey, token);

    public ValueTask RemoveTokenAsync(CancellationToken cancellationToken = default) =>
        jsRuntime.InvokeVoidAsync("localStorage.removeItem", cancellationToken, StorageKey);
}