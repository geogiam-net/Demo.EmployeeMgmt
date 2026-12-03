

using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Dtos.User;
using Demo.EmployeeMgmt.Domain.Entities;

namespace Demo.EmployeeMgmt.Application.Interfaces.Application;

public interface IEmployeeService
{
    Task<ResultDto<Employee?>> GetEmployeeAsync(Guid id, CancellationToken ct);

    Task<ResultDto<PagedResult<Employee>>> GetEmployeesAsync(
        int pageSize,
        int pageNum,
        string? likeNameOrLastname,
        CancellationToken ct);

    Task<ResultDto<bool>> UpdateEmployeeAsync(
        UpdateEmployeeDto employeeDto,
        CancellationToken ct);
}