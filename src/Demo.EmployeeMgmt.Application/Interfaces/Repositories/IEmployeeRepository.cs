using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Domain.Entities;

namespace Demo.EmployeeMgmt.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetEmployeeAsync(Guid id, CancellationToken ct);

    Task<PagedResult<Employee>> GetEmployeesAsync(
        int pageSize = EmployeePageLimits.DefaultPageSize,
        int pageNum = 0,
        string? likeNameOrLastname = null,
        CancellationToken ct = default);

    Task<ResultDto<bool>> UpdateEmployeeAsync(Employee employee, CancellationToken ct);
}