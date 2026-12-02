namespace Demo.EmployeeMgmt.Application.Dtos.BankAccount;

public sealed record NewBankAccountDto(
        Guid EmployeeId,
        string Iban,
        string? Bic,
        string BankName
    );

