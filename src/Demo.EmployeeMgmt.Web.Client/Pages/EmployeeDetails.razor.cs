using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Demo.EmployeeMgmt.Web.Client.Employees;

namespace Demo.EmployeeMgmt.Web.Client.Pages;

public partial class EmployeeDetails
{
    [Inject]
    private EmployeesApiClient EmployeesApiClient { get; set; } = null!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = null!;

    [Parameter]
    public string employeeId { get; set; } = string.Empty;

    private EmployeeDetailsDto? _employee;
    private EmployeeEditModel _editModel = new();
    private EditContext? _editContext;
    private bool _isLoading = true;
    private bool _isSaving;
    private string? _loadError;
    private string? _saveError;
    private string? _successMessage;
    private Guid? _deletingBankAccountId;
    private string? _bankAccountMessage;
    private bool _bankAccountDeleteSucceeded;

    protected override async Task OnParametersSetAsync()
    {
        _isLoading = true;
        _loadError = null;
        _saveError = null;
        _successMessage = null;
        _employee = null;
        _editContext = null;

        try
        {
            if (!Guid.TryParse(employeeId, out var employeeGuid))
            {
                _loadError = "The employee ID in the address is invalid.";
                return;
            }

            _employee = await EmployeesApiClient.GetEmployeeAsync(employeeGuid);
            if (_employee is null)
            {
                _loadError = "Employee not found.";
                return;
            }

            _editModel = new EmployeeEditModel
            {
                Salutation = _employee.Salutation,
                Name = _employee.Name,
                Lastname = _employee.Lastname,
                Street = _employee.Street,
                ZipCode = _employee.ZipCode,
                City = _employee.City,
                Email = _employee.Email,
                Telephone = _employee.Telephone,
                Birthday = _employee.Birthday == default ? null : _employee.Birthday
            };
            _editContext = new EditContext(_editModel);
        }
        catch (HttpRequestException)
        {
            _loadError = "Could not load this employee from the API. Check that the API is running and try again.";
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
        if (_employee is null || _editModel.Birthday is null)
        {
            _saveError = "Birthday is required.";
            return;
        }

        _isSaving = true;
        _saveError = null;
        _successMessage = null;
        try
        {
            await EmployeesApiClient.UpdateEmployeeAsync(new UpdateEmployeeRequest(
                _employee.Id,
                TrimToNull(_editModel.Salutation),
                _editModel.Name.Trim(),
                _editModel.Lastname.Trim(),
                TrimToNull(_editModel.Street),
                TrimToNull(_editModel.ZipCode),
                TrimToNull(_editModel.City),
                TrimToNull(_editModel.Email),
                TrimToNull(_editModel.Telephone),
                _editModel.Birthday.Value));

            _successMessage = "Employee updated successfully.";
        }
        catch (HttpRequestException)
        {
            _saveError = "Could not save the employee. Check that the API is running and try again.";
        }
        catch (Exception exception)
        {
            _saveError = exception.Message;
        }
        finally
        {
            _isSaving = false;
        }
    }

    private void GoBack() => NavigationManager.NavigateTo("/employees");

    private void GoToNewBankAccount()
    {
        if (_employee is not null)
        {
            NavigationManager.NavigateTo($"/employees/{_employee.Id:D}/bank-accounts");
        }
    }

    private void GoToEditBankAccount(EmployeeBankAccount bankAccount) =>
        NavigationManager.NavigateTo($"/employees/{bankAccount.EmployeeId:D}/bank-accounts/{bankAccount.Id:D}");

    private async Task DeleteBankAccountAsync(EmployeeBankAccount bankAccount)
    {
        _deletingBankAccountId = bankAccount.Id;
        _bankAccountMessage = null;
        try
        {
            await EmployeesApiClient.DeleteBankAccountAsync(bankAccount.Id);
            _employee?.BankAccounts.RemoveAll(account => account.Id == bankAccount.Id);
            _bankAccountDeleteSucceeded = true;
            _bankAccountMessage = "Bank account deleted successfully.";
        }
        catch (Exception exception)
        {
            _bankAccountDeleteSucceeded = false;
            _bankAccountMessage = exception is HttpRequestException
                ? "Could not delete the bank account. Check that the API is running and try again."
                : exception.Message;
        }
        finally
        {
            _deletingBankAccountId = null;
        }
    }

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
