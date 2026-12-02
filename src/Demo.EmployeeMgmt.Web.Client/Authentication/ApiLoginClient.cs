using System.Net;
using System.Net.Http.Json;

namespace Demo.EmployeeMgmt.Web.Client.Authentication;

public sealed record ApiLoginRequest(string Username, string Password);

public sealed record ApiLoginResponse(
    string Token,
    string Username,
    string Role,
    IReadOnlyList<string> Permissions,
    DateTime ExpiresAtUtc);

public sealed class ApiLoginClient(HttpClient httpClient)
{
    public async Task<string> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/auth/login",
            new ApiLoginRequest(username, password),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new InvalidOperationException("Invalid username or password.");
            }

            throw new HttpRequestException($"The authentication service returned {(int)response.StatusCode}.");
        }

        var result = await response.Content.ReadFromJsonAsync<ApiLoginResponse>(cancellationToken: cancellationToken);
        if (string.IsNullOrWhiteSpace(result?.Token))
        {
            throw new HttpRequestException("The authentication service returned no token.");
        }

        return result.Token;
    }
}