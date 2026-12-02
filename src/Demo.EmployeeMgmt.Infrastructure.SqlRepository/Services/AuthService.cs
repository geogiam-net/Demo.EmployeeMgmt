using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Dtos.Auth;
using Demo.EmployeeMgmt.Application.Interfaces;
using Demo.EmployeeMgmt.Application.Interfaces.Infrastructure;
using Demo.EmployeeMgmt.Application.Security;
using Demo.EmployeeMgmt.Application.Settings;
using Demo.EmployeeMgmt.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Demo.EmployeeMgmt.Infrastructure.SqlRepository.Services;

public sealed class AuthService(
    IDateTimeService dateTimeProvider,
    IConfiguration configuration) : IAuthService
{
    public async Task<ResultDto<LoginResponseDto?>> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return new ResultDto<LoginResponseDto?>(
                null,
                Error.ParameterError,
                ["Username and password are required."]);
        }

        try
        {
            var connectionString = configuration.GetConnectionString(DatabaseSettings.DatabaseConnectionName);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return new ResultDto<LoginResponseDto?>(null, Error.InternalServerError, []);
            }

            const string query = """
                SELECT TOP (1) [Benutzer]
                FROM [dbo].[Benutzer]
                WHERE [Benutzer] = @Username
                  AND [Kennwort] = @Password;
                """;

            string? authenticatedUsername;
            await using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync(cancellationToken);
                await using var command = new SqlCommand(query, connection);
                command.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username.Trim();
                command.Parameters.Add("@Password", SqlDbType.VarChar, 50).Value = password.Trim();

                var result = await command.ExecuteScalarAsync(cancellationToken);
                authenticatedUsername = result is DBNull or null ? null : (string)result;
            }

            if (authenticatedUsername is null)
            {
                return new ResultDto<LoginResponseDto?>(null, Error.NotAuthorized, ["Invalid username or password."]);
            }

            var jwtSettings = configuration
                .GetSection(JwtSettings.EmployeeMgmtJwtConfiguration)
                .Get<JwtSettings>();

            if (jwtSettings is null ||
                string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
                string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
                string.IsNullOrWhiteSpace(jwtSettings.SigningKey))
            {
                return new ResultDto<LoginResponseDto?>(null, Error.InternalServerError, []);
            }

            var now = dateTimeProvider.UtcNowOffset;
            var expiration = now.AddMinutes(jwtSettings.ExpirationMinutes ?? 60);
            const string role = AppRoles.Viewer;
            var permissions = AppPermissionCatalog.GetPermissions(role);

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, authenticatedUsername),
                new(ClaimTypes.Role, role)
            };
            claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: jwtSettings.Issuer,
                audience: jwtSettings.Audience,
                claims: claims,
                notBefore: now.UtcDateTime,
                expires: expiration.UtcDateTime,
                signingCredentials: credentials);

            var response = new LoginResponseDto(
                new JwtSecurityTokenHandler().WriteToken(token),
                authenticatedUsername,
                role,
                permissions,
                expiration.UtcDateTime);

            return new ResultDto<LoginResponseDto?>(response);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return new ResultDto<LoginResponseDto?>(null, Error.InternalServerError, []);
        }
    }
}