using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Domain.Entities;

namespace Demo.EmployeeMgmt.Application.Interfaces.Repositories;

public interface IBankAccountRepository
{
    Task<BankAccount?> GetBankAccountAsync(Guid id, CancellationToken ct);

    Task<ResultDto<Guid>> CreateBankAccountAsync(BankAccount bankAccount, CancellationToken ct);

    Task<ResultDto<bool>> UpdateBankAccountAsync(BankAccount bankAccount, CancellationToken ct);

    Task<ResultDto<bool>> DeleteBankAccountAsync(Guid id, CancellationToken ct);
}