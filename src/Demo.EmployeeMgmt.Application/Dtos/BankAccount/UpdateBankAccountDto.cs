namespace Demo.EmployeeMgmt.Application.Dtos.BankAccount;

public sealed record UpdateBankAccountDto(
        Guid Id,
        Guid EmployeeId,
        string Iban,
        string? Bic,
        string BankName
    );

