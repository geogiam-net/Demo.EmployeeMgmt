using Demo.EmployeeMgmt.Web.Client;

namespace Demo.EmployeeMgmt.Web.Startup;

internal static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddEmployeeMgmtClientServices(configuration);
        return services;
    }
}