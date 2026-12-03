namespace Demo.EmployeeMgmt.Web.Client.Employees;

public sealed class EmployeeListItem
{
    public Guid Id { get; set; }

    public string? Salutation { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Lastname { get; set; } = string.Empty;
}

public sealed record EmployeePageResult(IReadOnlyList<EmployeeListItem> Items, long TotalCount, int PageNumber, int PageSize);

public sealed class EmployeeDetailsDto
{
    public Guid Id { get; set; }
    public string? Salutation { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string? Street { get; set; }
    public string? ZipCode { get; set; }
    public string? City { get; set; }
    public string? Email { get; set; }
    public string? Telephone { get; set; }
    public DateOnly Birthday { get; set; }
    public List<EmployeeBankAccount> BankAccounts { get; set; } = [];
}

public sealed class EmployeeBankAccount
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string Iban { get; set; } = string.Empty;
    public string? Bic { get; set; }
    public string BankName { get; set; } = string.Empty;
}

public sealed record UpdateEmployeeRequest(
    Guid Id,
    string? Salutation,
    string Name,
    string Lastname,
    string? Street,
    string? ZipCode,
    string? City,
    string? Email,
    string? Telephone,
    DateOnly Birthday);

public sealed record NewBankAccountRequest(Guid EmployeeId, string Iban, string? Bic, string BankName);

public sealed record UpdateBankAccountRequest(
    Guid Id,
    Guid EmployeeId,
    string Iban,
    string? Bic,
    string BankName);

public static class BankAccountFieldLimits
{
    public const int Iban = 34;
    public const int Bic = 11;
    public const int BankName = 50;
}

public sealed class NewBankAccountModel
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(BankAccountFieldLimits.Iban)]
    public string Iban { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(BankAccountFieldLimits.Bic)]
    public string? Bic { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(BankAccountFieldLimits.BankName)]
    public string BankName { get; set; } = string.Empty;
}

public sealed class EmployeeEditModel
{
    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string? Salutation { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string Lastname { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string? Street { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(6)]
    public string? ZipCode { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string? City { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(50)]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    public string? Email { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string? Telephone { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    public DateOnly? Birthday { get; set; }
}
