using Microsoft.AspNetCore.Components;
using Demo.EmployeeMgmt.Web.Client.Authentication;

namespace Demo.EmployeeMgmt.Web.Client.Layout;

public partial class NavMenuBottom
{
    [Inject]
    private EmployeeMgmtAuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = null!;

    private async Task SignOutAsync()
    {
        await AuthenticationStateProvider.SignOutAsync();
        NavigationManager.NavigateTo("/Account/Login", replace: true);
    }
}
