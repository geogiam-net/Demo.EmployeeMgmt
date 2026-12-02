using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Dtos.BankAccount;
using Demo.EmployeeMgmt.Domain.Entities;

namespace Demo.EmployeeMgmt.Application.Interfaces.Application;

public interface IBankAccountService
{
    Task<ResultDto<BankAccount?>> GetBankAccountAsync(Guid id, CancellationToken ct);

    Task<ResultDto<Guid>> CreateBankAccountAsync(
        NewBankAccountDto bankAccountDto,
        CancellationToken ct);

    Task<ResultDto<bool>> UpdateBankAccountAsync(
        UpdateBankAccountDto bankAccountDto,
        CancellationToken ct);

    Task<ResultDto<bool>> DeleteBankAccountAsync(
        Guid id,
        CancellationToken ct);
}