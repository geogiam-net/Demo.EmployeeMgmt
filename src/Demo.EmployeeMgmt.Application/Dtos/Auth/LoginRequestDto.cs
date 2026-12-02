namespace Demo.EmployeeMgmt.Application.Dtos.Auth;

public sealed record LoginRequestDto(
    string Username,
    string Password);
