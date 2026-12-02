using Microsoft.AspNetCore.Components;
using Demo.EmployeeMgmt.Web.Client.Employees;

namespace Demo.EmployeeMgmt.Web.Client.Pages;

public partial class BankAccountDetails
{
    [Inject]
    private EmployeesApiClient EmployeesApiClient { get; set; } = null!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = null!;

    [Parameter]
    public string employeeId { get; set; } = string.Empty;

    [Parameter]
    public string? accountId { get; set; }

    private Guid? _employeeId;
    private Guid? _accountId;
    private NewBankAccountModel _model = new();
    private bool _isLoading;
    private bool _isSaving;
    private bool _isSaved;
    private bool IsEditMode => !string.IsNullOrWhiteSpace(accountId);
    private bool IsFormDisabled => !IsEditMode && (_isSaving || _isSaved);
    private string PageTitleText => IsEditMode ? "Edit Bank Account" : "New Bank Account";
    private string? _successMessage;
    private string? _errorMessage;
    private string? _loadError;
    private string? _currentRoute;

    protected override async Task OnParametersSetAsync()
    {
        var currentRoute = $"{employeeId}/{accountId}";
        if (string.Equals(currentRoute, _currentRoute, StringComparison.Ordinal))
        {
            return;
        }

        _currentRoute = currentRoute;
        _employeeId = Guid.TryParse(employeeId, out var parsedEmployeeId)
            ? parsedEmployeeId
            : null;
        _accountId = null;
        _model = new NewBankAccountModel();
        _isSaving = false;
        _isSaved = false;
        _successMessage = null;
        _errorMessage = null;
        _loadError = null;

        if (_employeeId is null)
        {
            _loadError = "The employee ID in the address is invalid.";
            return;
        }

        if (!IsEditMode)
        {
            return;
        }

        if (!Guid.TryParse(accountId, out var parsedAccountId))
        {
            _loadError = "The bank account ID in the address is invalid.";
            return;
        }

        _accountId = parsedAccountId;
        _isLoading = true;
        try
        {
            var bankAccount = await EmployeesApiClient.GetBankAccountAsync(parsedAccountId);
            if (bankAccount is null || bankAccount.EmployeeId != _employeeId.Value)
            {
                _loadError = "Bank account not found for this employee.";
                return;
            }

            _model = new NewBankAccountModel
            {
                Iban = bankAccount.Iban,
                Bic = bankAccount.Bic,
                BankName = bankAccount.BankName
            };
        }
        catch (HttpRequestException)
        {
            _loadError = "Could not load this bank account from the API. Check that the API is running and try again.";
        }
        catch (Exception exception)
        {
            _loadError = exception.Message;
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Task SaveAsync()
    {
        if (_employeeId is null || _isSaving || _isSaved)
        {
            return;
        }

        _isSaving = true;
        _successMessage = null;
        _errorMessage = null;
        try
        {
            if (IsEditMode && _accountId is not null)
            {
                await EmployeesApiClient.UpdateBankAccountAsync(new UpdateBankAccountRequest(
                    _accountId.Value,
                    _employeeId.Value,
                    _model.Iban.Trim(),
                    TrimToNull(_model.Bic),
                    _model.BankName.Trim()));

                _successMessage = "Bank account updated successfully.";
            }
            else
            {
                await EmployeesApiClient.CreateBankAccountAsync(new NewBankAccountRequest(
                    _employeeId.Value,
                    _model.Iban.Trim(),
                    TrimToNull(_model.Bic),
                    _model.BankName.Trim()));

                _isSaved = true;
                _successMessage = "Bank account created successfully.";
            }
        }
        catch (HttpRequestException)
        {
            _errorMessage = "Could not save the bank account. Check that the API is running and try again.";
        }
        catch (Exception exception)
        {
            _errorMessage = exception.Message;
        }
        finally
        {
            _isSaving = false;
        }
    }

    private void GoBack() => NavigationManager.NavigateTo($"/employees/{employeeId}");

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
