using Demo.EmployeeMgmt.Domain.Entities;
using Demo.EmployeeMgmt.Domain.EntitySettings;

namespace Demo.EmployeeMgmt.Domain.Validators;

public static class BankAccountValidator
{
    public static string[] Validate(BankAccount bankAccount)
    {
        ArgumentNullException.ThrowIfNull(bankAccount);

        var errors = new List<string>();

        if (bankAccount.EmployeeId == Guid.Empty)
        {
            errors.Add($"The 'EmployeeId' is required");
        }

        ValidatorHelper.ValidateRequired(errors, "Iban", bankAccount.Iban);
        ValidatorHelper.ValidateRequired(errors, "BankName", bankAccount.BankName);

        ValidatorHelper.ValidateMaxLength(errors, "Iban", bankAccount.Iban, BankAccountSettings.IbanMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "BankName", bankAccount.BankName, BankAccountSettings.BankNameMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "Bic", bankAccount.Bic, BankAccountSettings.BicMaxLength);

        return errors.ToArray();
    }
}