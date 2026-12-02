using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Demo.EmployeeMgmt.Web.Client.Employees;

namespace Demo.EmployeeMgmt.Web.Client.Pages;

public partial class Employees
{
    [Inject]
    private EmployeesApiClient EmployeesApiClient { get; set; } = null!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = null!;

    private const int PageSize = 10;

    private MudTable<EmployeeListItem> _employeesTable = null!;
    private string _filterText = string.Empty;
    private string _appliedFilter = string.Empty;
    private int _currentPage;
    private string? _loadError;
    private bool _isLoading;

    private async Task<TableData<EmployeeListItem>> LoadEmployeesAsync(
        TableState state,
        CancellationToken cancellationToken)
    {
        _isLoading = true;
        _loadError = null;
        try
        {
            var result = await EmployeesApiClient.GetEmployeesAsync(
                PageSize,
                state.Page,
                _appliedFilter,
                cancellationToken);

            var firstItemIndex = state.Page * PageSize;
            var totalItems = firstItemIndex + result.Items.Count + (result.HasNextPage ? 1 : 0);

            return new TableData<EmployeeListItem>
            {
                Items = result.Items,
                TotalItems = totalItems
            };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _loadError = exception is HttpRequestException
                ? "Could not load employees from the API. Check that the API is running and try again."
                : exception.Message;

            return new TableData<EmployeeListItem>
            {
                Items = [],
                TotalItems = 0
            };
        }
        finally
        {
            _isLoading = false;
        }
    }

    private Task OnFilterTextChanged(string? value)
    {
        _filterText = value ?? string.Empty;
        return Task.CompletedTask;
    }

    private Task OnFilterBlurred(FocusEventArgs _) => ApplyFilterAsync();

    private Task OnFilterKeyDown(KeyboardEventArgs args) =>
        args.Key == "Enter" ? ApplyFilterAsync() : Task.CompletedTask;

    private async Task ApplyFilterAsync()
    {
        var filter = _filterText.Trim();
        if (string.Equals(filter, _appliedFilter, StringComparison.Ordinal))
        {
            return;
        }

        _appliedFilter = filter;
        if (_employeesTable is not null)
        {
            _currentPage = 0;
            await _employeesTable.ReloadServerData();
        }
    }

    private static string GetDisplayName(EmployeeListItem employee) =>
        string.Join(' ', new[] { employee.Salutation, employee.Name, employee.Lastname }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    private void OpenEmployee(EmployeeListItem employee) =>
        NavigationManager.NavigateTo($"/employees/{employee.Id:D}");
}
