using Microsoft.AspNetCore.Components;
using Demo.EmployeeMgmt.Web.Client.Authentication;

namespace Demo.EmployeeMgmt.Web.Client.Components.Account;

public partial class RedirectToLogin
{
    [Inject]
    private EmployeeMgmtAuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = null!;

    private bool _redirected;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await AuthenticationStateProvider.InitializeAsync();
        if (_redirected || !AuthenticationStateProvider.IsInitialized || AuthenticationStateProvider.IsAuthenticated)
        {
            return;
        }

        _redirected = true;
        var returnUrl = NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
        var target = string.IsNullOrWhiteSpace(returnUrl)
            ? "/"
            : $"/{returnUrl}";
        NavigationManager.NavigateTo($"/Account/Login?returnUrl={Uri.EscapeDataString(target)}");
    }
}
