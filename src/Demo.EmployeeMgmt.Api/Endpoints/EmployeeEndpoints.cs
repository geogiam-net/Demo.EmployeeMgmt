using Demo.EmployeeMgmt.Application.Dtos.User;
using Demo.EmployeeMgmt.Application.Interfaces.Application;

namespace Demo.EmployeeMgmt.Api.Endpoints;

public static class EmployeeEndpoints   
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetEmployee, GetEmployeeAsync).RequireAuthorization();
        app.MapGet(Routes.GetEmployees, GetEmployeesAsync).RequireAuthorization();
        app.MapPut(Routes.UpdateEmployee, UpdateEmployeeAsync).RequireAuthorization();

        return app;
    }

    private static async Task<IResult> GetEmployeeAsync(
        Guid id,
        IEmployeeService employeeService,
        CancellationToken ct)
    {
        var result = await employeeService.GetEmployeeAsync(id, ct);

        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Ok(result.Result));
    }

    private static async Task<IResult> GetEmployeesAsync(
        int pageSize,
        int pageNum,
        string? likeNameOrLastname,
        IEmployeeService employeeService,
        CancellationToken ct)
    {
        var result = await employeeService.GetEmployeesAsync(pageSize, pageNum, likeNameOrLastname, ct);

        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Ok(result.Result));
    }

    private static async Task<IResult> UpdateEmployeeAsync(
        UpdateEmployeeDto employeeDto,
        IEmployeeService employeeService,
        CancellationToken ct)
    {
        var result = await employeeService.UpdateEmployeeAsync(employeeDto, ct);

        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Ok());
    }
}