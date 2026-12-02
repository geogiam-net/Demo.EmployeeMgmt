using Demo.EmployeeMgmt.Api.Services;
using Demo.EmployeeMgmt.Application.Interfaces;
using Demo.EmployeeMgmt.Application.Interfaces.Application;
using Demo.EmployeeMgmt.Application.Interfaces.Infrastructure;
using Demo.EmployeeMgmt.Application.Interfaces.Repositories;
using Demo.EmployeeMgmt.Application.Services;
using Demo.EmployeeMgmt.Infrastructure.SqlRepository.Repositories;
using Demo.EmployeeMgmt.Infrastructure.SqlRepository.Services;

namespace Demo.EmployeeMgmt.Api.Startup;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IBankAccountRepository, BankAccountRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IBankAccountService, BankAccountService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<IDateTimeService, DateTimeService>();

        return services;
    }

}
