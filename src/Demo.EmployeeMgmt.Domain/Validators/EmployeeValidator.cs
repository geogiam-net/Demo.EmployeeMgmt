using System.Net.Mail;
using Demo.EmployeeMgmt.Domain.Entities;
using Demo.EmployeeMgmt.Domain.EntitySettings;

namespace Demo.EmployeeMgmt.Domain.Validators;

public static class EmployeeValidator
{
    public static string[] Validate(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        var errors = new List<string>();

        ValidatorHelper.ValidateRequired(errors, "Name", employee.Name);
        ValidatorHelper.ValidateRequired(errors, "Lastname", employee.Lastname);

        ValidatorHelper.ValidateMaxLength(errors, "Name", employee.Name, EmployeeSettings.NameMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "Lastname", employee.Lastname, EmployeeSettings.LastnameMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "Salutation", employee.Salutation, EmployeeSettings.SalutationMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "Street", employee.Street, EmployeeSettings.StreetMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "ZipCode", employee.ZipCode, EmployeeSettings.ZipCodeMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "City", employee.City, EmployeeSettings.CityMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "Email", employee.Email, EmployeeSettings.EmailMaxLength);
        ValidatorHelper.ValidateMaxLength(errors, "Telephone", employee.Telephone, EmployeeSettings.TelephoneMaxLength);

        if (!string.IsNullOrWhiteSpace(employee.Email) &&
            (!MailAddress.TryCreate(employee.Email, out var address) ||
             !string.Equals(address.Address, employee.Email, StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add("The 'Email' is not a valid email address");
        }

        if (employee.Birthday == default)
        {
            errors.Add("The 'Birthday' is required");
        }

        foreach (var bankAccount in employee.BankAccounts)
        {
            errors.AddRange(BankAccountValidator.Validate(bankAccount));
        }

        return errors.ToArray();
    }
}