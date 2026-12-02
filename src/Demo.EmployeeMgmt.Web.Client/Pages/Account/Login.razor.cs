using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
using Demo.EmployeeMgmt.Web.Client.Authentication;

namespace Demo.EmployeeMgmt.Web.Client.Pages.Account;

public partial class Login
{
    [Inject]
    private ApiLoginClient LoginClient { get; set; } = null!;

    [Inject]
    private EmployeeMgmtAuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = null!;

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    private readonly LoginInput _input = new();
    private string? _errorMessage;
    private bool _isSubmitting;
    private bool _sessionChecked;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || _sessionChecked)
        {
            return;
        }

        _sessionChecked = true;
        await AuthenticationStateProvider.InitializeAsync();
        if (AuthenticationStateProvider.IsAuthenticated)
        {
            NavigateAfterLogin();
        }
    }

    private async Task LoginAsync()
    {
        _isSubmitting = true;
        _errorMessage = null;

        try
        {
            var token = await LoginClient.LoginAsync(_input.Username, _input.Password);
            await AuthenticationStateProvider.SignInAsync(token);
            NavigateAfterLogin();
        }
        catch (InvalidOperationException exception)
        {
            _errorMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            _errorMessage = "The authentication service could not be reached. Please try again.";
        }
        finally
        {
            _isSubmitting = false;
        }
    }

    private void NavigateAfterLogin()
    {
        var destination = ReturnUrl;
        if (string.IsNullOrWhiteSpace(destination) ||
            destination.StartsWith("//", StringComparison.Ordinal) ||
            !Uri.IsWellFormedUriString(destination, UriKind.Relative))
        {
            destination = "/";
        }

        NavigationManager.NavigateTo(destination);
    }

    private sealed class LoginInput
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
