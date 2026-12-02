namespace Demo.EmployeeMgmt.Domain.Entities;

/// <summary>
/// Name, Lastname and Birthday are used to avoid duplications, an European Union citizen id would improve uniqueness.
/// </summary>
public sealed class Employee
{
    public required Guid Id { get; set; }

    public string? Salutation { get; set; } = null;

    public string Name { get; set; } = "";

    public string Lastname { get; set; } = "";

    public string? Street { get; set; } = null;

    public string? ZipCode { get; set; } = null;

    public string? City { get; set; } = null;

    public string? Email { get; set; } = null;

    public string? Telephone { get; set; } = null;

    public DateOnly Birthday { get; set; }

    public List<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
}
