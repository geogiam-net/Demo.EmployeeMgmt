using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Dtos.Auth;

namespace Demo.EmployeeMgmt.Application.Interfaces.Infrastructure;

public interface IAuthService
{
    Task<ResultDto<LoginResponseDto?>> LoginAsync(string username, string password, CancellationToken ct);
}