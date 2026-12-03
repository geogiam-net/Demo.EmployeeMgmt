using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Dtos.User;
using Demo.EmployeeMgmt.Application.Interfaces.Application;
using Demo.EmployeeMgmt.Application.Interfaces.Repositories;
using Demo.EmployeeMgmt.Domain.Entities;
using Demo.EmployeeMgmt.Domain.Enums;
using Demo.EmployeeMgmt.Domain.Validators;

namespace Demo.EmployeeMgmt.Application.Services;

public class EmployeeService(IEmployeeRepository employeeRepository) : IEmployeeService
{
    public async Task<ResultDto<Employee?>> GetEmployeeAsync(Guid id, CancellationToken ct) 
    {
        var existingUser = await employeeRepository.GetEmployeeAsync(id, ct);
        if (existingUser is null)
        {
            return new ResultDto<Employee?>(
                null,
                Error.NotFound,
                new List<string> { "Employee not found" });
        }

        return new ResultDto<Employee?>(existingUser);
    }

    public async Task<ResultDto<PagedResult<Employee>>> GetEmployeesAsync(
        int pageSize,
        int pageNum,
        string? likeNameOrLastname,
        CancellationToken ct)
    {
        if (pageSize is < 1 or > EmployeePageLimits.MaxPageSize || pageNum < 0)
        {
            return new ResultDto<PagedResult<Employee>>(
                new PagedResult<Employee>(Array.Empty<Employee>(), 0, pageNum, pageSize),
                Error.ValidationError,
                ["Page number must be non-negative and page size must be between 1 and 100."]);
        }

        var page = await employeeRepository.GetEmployeesAsync(
            pageSize,
            pageNum,
            string.IsNullOrWhiteSpace(likeNameOrLastname) ? null : likeNameOrLastname.Trim(),
            ct);

        return new ResultDto<PagedResult<Employee>>(page);
    }
    public async Task<ResultDto<bool>> UpdateEmployeeAsync(
        UpdateEmployeeDto employeeDto,
        CancellationToken ct)
    {
        var updatedEmployee = new Employee
        {
            Id = employeeDto.Id,
            Salutation = employeeDto.Salutation?.Trim(),
            Name = employeeDto.Name.Trim(),
            Lastname = employeeDto.Lastname.Trim(),
            Street = employeeDto.Street?.Trim(),
            ZipCode = employeeDto.ZipCode?.Trim(),
            City = employeeDto.City?.Trim(),
            Email = employeeDto.Email?.Trim(),
            Telephone = employeeDto.Telephone?.Trim(),
            Birthday = employeeDto.Birthday
        };

        var errorMessages = EmployeeValidator.Validate(updatedEmployee);

        if (errorMessages.Any())
        {
            return new ResultDto<bool>(false, Error.ValidationError, errorMessages);
        }

        await employeeRepository.UpdateEmployeeAsync(updatedEmployee, ct);
        return new ResultDto<bool>(true);
    }
}