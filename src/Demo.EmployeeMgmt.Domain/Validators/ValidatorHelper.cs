
namespace Demo.EmployeeMgmt.Domain.Validators;

public static class ValidatorHelper
{
    internal static void ValidateRequired(
        ICollection<string> errors,
        string fieldName,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"The '{fieldName}' is required");
        }
    }

    internal static void ValidateMaxLength(
        ICollection<string> errors,
        string fieldName,
        string? value,
        int maxLength)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > maxLength)
        {
            errors.Add($"The '{fieldName}' cannot be longer than {maxLength} characters");
        }
    }
}