using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Demo.EmployeeMgmt.Web.Client.Authentication;

namespace Demo.EmployeeMgmt.Web.Client.Employees;

public sealed class EmployeesApiClient(HttpClient httpClient, BrowserTokenStore tokenStore)
{
    public async Task<EmployeeDetailsDto?> GetEmployeeAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Get,
            $"api/employees/{employeeId:D}",
            cancellationToken);
        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<EmployeeDetailsDto>(cancellationToken: cancellationToken);
    }

    public async Task UpdateEmployeeAsync(
        UpdateEmployeeRequest employee,
        CancellationToken cancellationToken = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Put,
            "api/employees",
            cancellationToken);
        request.Content = JsonContent.Create(employee);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task CreateBankAccountAsync(
        NewBankAccountRequest bankAccount,
        CancellationToken cancellationToken = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Post,
            "api/bankaccounts",
            cancellationToken);
        request.Content = JsonContent.Create(bankAccount);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<EmployeeBankAccount?> GetBankAccountAsync(
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Get,
            $"api/bankaccounts/{bankAccountId:D}",
            cancellationToken);
        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<EmployeeBankAccount>(cancellationToken: cancellationToken);
    }

    public async Task UpdateBankAccountAsync(
        UpdateBankAccountRequest bankAccount,
        CancellationToken cancellationToken = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Put,
            "api/bankaccounts",
            cancellationToken);
        request.Content = JsonContent.Create(bankAccount);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteBankAccountAsync(
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Delete,
            $"api/bankaccounts/{bankAccountId:D}",
            cancellationToken);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<EmployeePageResult> GetEmployeesAsync(
        int pageSize,
        int pageNum,
        string? likeNameOrLastname,
        CancellationToken cancellationToken = default)
    {
        var token = await tokenStore.GetTokenAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException("Your session has expired. Please sign in again.");
        }

        var items = await GetPageAsync(pageSize, pageNum, likeNameOrLastname, token, cancellationToken);

        var hasNextPage = false;
        if (items.Count == pageSize)
        {
            // The API returns a page but no total count. Probe the following page so the
            // table pager can distinguish a full last page from a page with more results.
            var nextPage = await GetPageAsync(
                pageSize: 1,
                pageNum: checked((pageNum + 1) * pageSize),
                likeNameOrLastname,
                token,
                cancellationToken);
            hasNextPage = nextPage.Count > 0;
        }

        return new EmployeePageResult(items, hasNextPage);
    }

    private async Task<List<EmployeeListItem>> GetPageAsync(
        int pageSize,
        int pageNum,
        string? likeNameOrLastname,
        string token,
        CancellationToken cancellationToken)
    {
        var query = $"pageSize={pageSize}&pageNum={pageNum}&likeNameOrLastname={Uri.EscapeDataString(likeNameOrLastname ?? string.Empty)}";
        using var request = new HttpRequestMessage(HttpMethod.Get, $"api/employees?{query}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException("Your session has expired. Please sign in again.");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException("You are not allowed to view employees.");
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<EmployeeListItem>>(cancellationToken: cancellationToken)
            ?? [];
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(
        HttpMethod method,
        string requestUri,
        CancellationToken cancellationToken)
    {
        var token = await tokenStore.GetTokenAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException("Your session has expired. Please sign in again.");
        }

        var request = new HttpRequestMessage(method, requestUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException("Your session has expired. Please sign in again.");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException("You are not allowed to perform this operation.");
        }

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var details = await response.Content.ReadAsStringAsync(cancellationToken);
        if (TryReadErrorMessages(details, out var errorMessage))
        {
            throw new InvalidOperationException(errorMessage);
        }

        throw new HttpRequestException(
            $"The API returned {(int)response.StatusCode} ({response.ReasonPhrase}). {details}",
            null,
            response.StatusCode);
    }

    private static bool TryReadErrorMessages(string json, out string message)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                var messages = document.RootElement.EnumerateArray()
                    .Where(item => item.ValueKind == JsonValueKind.String)
                    .Select(item => item.GetString())
                    .Where(item => !string.IsNullOrWhiteSpace(item));
                message = string.Join(" ", messages);
                return !string.IsNullOrWhiteSpace(message);
            }
        }
        catch (JsonException)
        {
        }

        message = string.Empty;
        return false;
    }
}
