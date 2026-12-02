namespace Demo.EmployeeMgmt.Application.Dtos.User;

public sealed record UpdateEmployeeDto(
        Guid Id,
        string? Salutation,
        string Name,
        string Lastname,
        string? Street,
        string? ZipCode,
        string? City,
        string? Email,
        string? Telephone,
        DateOnly Birthday
    );