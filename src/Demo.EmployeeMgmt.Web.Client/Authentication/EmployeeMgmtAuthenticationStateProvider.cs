using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace Demo.EmployeeMgmt.Web.Client.Authentication;

public sealed class EmployeeMgmtAuthenticationStateProvider(BrowserTokenStore tokenStore)
    : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
    private readonly SemaphoreSlim _initializationLock = new(1, 1);
    private AuthenticationState _currentState = new(Anonymous);

    public bool IsInitialized { get; private set; }

    public bool IsAuthenticated => _currentState.User.Identity?.IsAuthenticated == true;

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(_currentState);

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _initializationLock.WaitAsync(cancellationToken);
        try
        {
            if (IsInitialized)
            {
                return;
            }

            var token = await tokenStore.GetTokenAsync(cancellationToken);
            var principal = TryCreatePrincipal(token);
            if (principal is null && !string.IsNullOrWhiteSpace(token))
            {
                await tokenStore.RemoveTokenAsync(cancellationToken);
            }

            IsInitialized = true;
            SetPrincipal(principal ?? Anonymous);
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    public async Task SignInAsync(string token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        var principal = TryCreatePrincipal(token)
            ?? throw new InvalidOperationException("The API returned an invalid or expired token.");

        await tokenStore.SetTokenAsync(token, cancellationToken);
        IsInitialized = true;
        SetPrincipal(principal);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        await tokenStore.RemoveTokenAsync(cancellationToken);
        IsInitialized = true;
        SetPrincipal(Anonymous);
    }

    private static ClaimsPrincipal? TryCreatePrincipal(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        try
        {
            var segments = token.Split('.');
            if (segments.Length != 3)
            {
                return null;
            }

            var payload = segments[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + ((4 - payload.Length % 4) % 4), '=');
            using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
            var root = document.RootElement;

            if (root.TryGetProperty("exp", out var expiresAt) &&
                expiresAt.TryGetInt64(out var expirySeconds) &&
                DateTimeOffset.FromUnixTimeSeconds(expirySeconds) <= DateTimeOffset.UtcNow)
            {
                return null;
            }

            var claims = new List<Claim>();
            AddStringClaim(root, claims, "unique_name", ClaimTypes.Name);
            if (!claims.Any(claim => claim.Type == ClaimTypes.Name))
            {
                AddStringClaim(root, claims, "name", ClaimTypes.Name);
            }

            AddStringClaim(root, claims, "sub", ClaimTypes.NameIdentifier);
            AddStringClaim(root, claims, "role", ClaimTypes.Role);
            AddStringClaim(root, claims, "roles", ClaimTypes.Role);

            return new ClaimsPrincipal(new ClaimsIdentity(
                claims,
                authenticationType: "Bearer",
                nameType: ClaimTypes.Name,
                roleType: ClaimTypes.Role));
        }
        catch (Exception exception) when (
            exception is FormatException or JsonException or ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    private static void AddStringClaim(JsonElement root, ICollection<Claim> claims, string propertyName, string claimType)
    {
        if (root.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
        {
            var claimValue = value.GetString();
            if (!string.IsNullOrWhiteSpace(claimValue))
            {
                claims.Add(new Claim(claimType, claimValue));
            }
        }
        else if (root.TryGetProperty(propertyName, out value) && value.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in value.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(item.GetString()))
                {
                    claims.Add(new Claim(claimType, item.GetString()!));
                }
            }
        }
    }

    private void SetPrincipal(ClaimsPrincipal principal)
    {
        _currentState = new AuthenticationState(principal);
        NotifyAuthenticationStateChanged(Task.FromResult(_currentState));
    }
}