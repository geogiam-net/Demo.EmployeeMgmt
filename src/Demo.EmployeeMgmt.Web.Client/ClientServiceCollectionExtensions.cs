using Demo.EmployeeMgmt.Web.Client.Authentication;
using Demo.EmployeeMgmt.Web.Client.Employees;
using Microsoft.AspNetCore.Components.Authorization;

namespace Demo.EmployeeMgmt.Web.Client;

public static class ClientServiceCollectionExtensions
{
    public static IServiceCollection AddEmployeeMgmtClientServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var apiBaseAddress = configuration["Api:BaseAddress"];
        if (!Uri.TryCreate(apiBaseAddress, UriKind.Absolute, out var apiUri))
        {
            throw new InvalidOperationException("Configuration value 'Api:BaseAddress' must be an absolute URI.");
        }

        services.AddAuthorizationCore();
        services.AddCascadingAuthenticationState();
        services.AddScoped(_ => new HttpClient { BaseAddress = apiUri });
        services.AddScoped<BrowserTokenStore>();
        services.AddScoped<EmployeeMgmtAuthenticationStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(provider =>
            provider.GetRequiredService<EmployeeMgmtAuthenticationStateProvider>());
        services.AddScoped<ApiLoginClient>();
        services.AddScoped<EmployeesApiClient>();

        return services;
    }
}
