using Demo.EmployeeMgmt.Application.Security;
using Demo.EmployeeMgmt.Application.Settings;

namespace Demo.EmployeeMgmt.Api.StartUp;

internal static class SettingsTester
{
    // At start of application, we read all settings required, if any is missing then we throw an exception.
    public static void TestSettingsExist(IConfiguration configuration)
    {
        RequireConnectionString(configuration, DatabaseSettings.DatabaseConnectionName);

        TestArchiveroJwtConfiguration(configuration);
    }

    private static void TestArchiveroJwtConfiguration(IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtSettings.EmployeeMgmtJwtConfiguration).Get<JwtSettings>();
        if (settings == null)
        {
            throw new InvalidOperationException($"EmployeeMgmtJwt settings with name '{JwtSettings.EmployeeMgmtJwtConfiguration}' not found");
        }

        if (string.IsNullOrWhiteSpace(settings.SigningKey))
        {
            throw new InvalidOperationException("EmployeeMgmtJwt settings are missing SigningKey.");
        }

        if (string.IsNullOrWhiteSpace(settings.Issuer))
        {
            throw new InvalidOperationException("EmployeeMgmtJwt settings are missing Issuer.");
        }

        if (string.IsNullOrWhiteSpace(settings.Audience))
        {
            throw new InvalidOperationException("EmployeeMgmtJwt settings are missing Audience.");
        }
    }

    private static void RequireConnectionString(IConfiguration configuration, string name)
    {
        if (string.IsNullOrWhiteSpace(configuration.GetConnectionString(name)))
            throw new InvalidOperationException($"Connection string for '{name}' is missing.");
    }
}