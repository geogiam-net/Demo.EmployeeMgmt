using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Demo.EmployeeMgmt.Api.Security;
using Demo.EmployeeMgmt.Api.Startup;
using Demo.EmployeeMgmt.Application.Security;
using System.Text;

namespace Demo.EmployeeMgmt.Api.Startup;

public static class Configuration
{
    public static void AddAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtSettings.EmployeeMgmtJwtConfiguration).Get<JwtSettings>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = settings!.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                    ClockSkew = TimeSpan.FromMinutes(2)
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("AnyModuleView", policy =>
                policy.RequireAnyPermission(
                    AppPermissions.EmployeeMgmtView));
        });
    }
}