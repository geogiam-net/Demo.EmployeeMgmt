namespace Demo.EmployeeMgmt.Domain.Entities;

public sealed class BankAccount
{
    public required Guid Id { get; set; }

    public required Guid EmployeeId { get; set; }

    public string Iban { get; set; } = "";

    public string? Bic { get; set; } = null;

    public string BankName { get; set; } = "";

}
