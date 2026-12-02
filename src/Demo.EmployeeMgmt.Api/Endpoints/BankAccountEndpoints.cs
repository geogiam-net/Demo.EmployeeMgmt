
using Demo.EmployeeMgmt.Application.Dtos.BankAccount;
using Demo.EmployeeMgmt.Application.Interfaces.Application;

namespace Demo.EmployeeMgmt.Api.Endpoints;

public static class BankAccountEndpoints
{
    public static IEndpointRouteBuilder MapBankAccountEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetBankAccount, GetBankAccountAsync).RequireAuthorization();
        app.MapPost(Routes.CreateBankAccount, CreateBankAccountAsync).RequireAuthorization();
        app.MapPut(Routes.UpdateBankAccount, UpdateBankAccountAsync).RequireAuthorization();
        app.MapDelete(Routes.DeleteBankAccount, DeleteBankAccountAsync).RequireAuthorization();

        return app;
    }

    private static async Task<IResult> GetBankAccountAsync(
        Guid id,
        IBankAccountService bankAccountService,
        CancellationToken ct)
    {
        var result = await bankAccountService.GetBankAccountAsync(id, ct);

        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Ok(result.Result));
    }

    private static async Task<IResult> CreateBankAccountAsync(
        NewBankAccountDto bankAccountDto,
        IBankAccountService bankAccountService,
        CancellationToken ct)
    {
        var result = await bankAccountService.CreateBankAccountAsync(bankAccountDto, ct);

        // return 201 with link to created resourcen
        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Created($"{Routes.CreateBankAccount}/{result.Result}", value: result.Result));
    }

    private static async Task<IResult> UpdateBankAccountAsync(
        UpdateBankAccountDto bankAccountDto,
        IBankAccountService bankAccountService,
        CancellationToken ct)
    {
        var result = await bankAccountService.UpdateBankAccountAsync(bankAccountDto, ct);

        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Ok());
    }

    private static async Task<IResult> DeleteBankAccountAsync(
        Guid id,
        IBankAccountService bankAccountService,
        CancellationToken ct)
    {
        var result = await bankAccountService.DeleteBankAccountAsync(id, ct);

        return ResultDtoResultMapper.ToHttpResult(
            result,
            _ => TypedResults.Ok());
    }
}