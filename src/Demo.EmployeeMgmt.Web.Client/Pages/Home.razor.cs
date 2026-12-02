using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Demo.EmployeeMgmt.Web.Client.Pages;

public partial class Home
{
    [Inject]
    private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    private string _username = "there";

    protected override async Task OnInitializedAsync()
    {
        var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        _username = authenticationState.User.Identity?.Name
            ?? authenticationState.User.FindFirst(ClaimTypes.Name)?.Value
            ?? "there";
    }
}
