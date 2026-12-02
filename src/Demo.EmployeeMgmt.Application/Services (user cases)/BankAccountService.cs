using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Dtos.BankAccount;
using Demo.EmployeeMgmt.Application.Interfaces.Application;
using Demo.EmployeeMgmt.Application.Interfaces.Repositories;
using Demo.EmployeeMgmt.Domain.Entities;
using Demo.EmployeeMgmt.Domain.Enums;
using Demo.EmployeeMgmt.Domain.Validators;

namespace Demo.EmployeeMgmt.Application.Services;

public class BankAccountService(IBankAccountRepository bankAccountRepository) : IBankAccountService
{
    public async Task<ResultDto<BankAccount?>> GetBankAccountAsync(Guid id, CancellationToken ct) 
    {
        var existingBankAccount = await bankAccountRepository.GetBankAccountAsync(id, ct);
        if (existingBankAccount is null)
        {
            return new ResultDto<BankAccount?>(
                null,
                Error.NotFound,
                new List<string> { "Bank account not found" });
        }

        return new ResultDto<BankAccount?>(existingBankAccount);
    }

    public async Task<ResultDto<Guid>> CreateBankAccountAsync(
        NewBankAccountDto bankAccountDto,
        CancellationToken ct)
    {
        var newBankAccount = new BankAccount
        {
            Id = Guid.NewGuid(),
            EmployeeId = bankAccountDto.EmployeeId,
            BankName = bankAccountDto.BankName.Trim(),
            Iban = bankAccountDto.Iban.Trim(),
            Bic = bankAccountDto.Bic?.Trim()
        };

        var errorMessages = BankAccountValidator.Validate(newBankAccount);

        if (errorMessages.Any())
        {
            return new ResultDto<Guid>(Guid.Empty, Error.ValidationError, errorMessages);
        }

        return await bankAccountRepository.CreateBankAccountAsync(newBankAccount, ct);
    }

    public async Task<ResultDto<bool>> UpdateBankAccountAsync(
        UpdateBankAccountDto bankAccountDto,
        CancellationToken ct)
    {
        var updatedBankAccount = new BankAccount
        {
            Id = bankAccountDto.Id,
            EmployeeId = bankAccountDto.EmployeeId,
            BankName = bankAccountDto.BankName.Trim(),
            Iban = bankAccountDto.Iban.Trim(),
            Bic = bankAccountDto.Bic?.Trim()
        };

        var errorMessages = BankAccountValidator.Validate(updatedBankAccount);

        if (errorMessages.Any())
        {
            return new ResultDto<bool>(false, Error.ValidationError, errorMessages);
        }

        await bankAccountRepository.UpdateBankAccountAsync(updatedBankAccount, ct);
        return new ResultDto<bool>(true);
    }

    public async Task<ResultDto<bool>> DeleteBankAccountAsync(
        Guid id,
        CancellationToken ct)
    {
        return await bankAccountRepository.DeleteBankAccountAsync(id, ct);
    }
}