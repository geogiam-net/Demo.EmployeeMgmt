namespace Demo.EmployeeMgmt.Application.Security;

public class JwtSettings
{
    public const string EmployeeMgmtJwtConfiguration = "EmployeeMgmtJwt";

    public required string Issuer { get; set; }

    public required string Audience { get; set; }

    public required string SigningKey { get; set; }

    public required int? ExpirationMinutes { get; set; }
}
