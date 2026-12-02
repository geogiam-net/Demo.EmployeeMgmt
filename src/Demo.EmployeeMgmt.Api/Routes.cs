namespace Demo.EmployeeMgmt.Api;
public static class Routes
{
    public const string Health = "/api/health";

    // AuthEndpoints
    public const string Login = "/api/auth/login";

    public const string Me = "/api/auth/me";


    // EmployeeEndpoints
    public const string GetEmployee = "/api/employees/{id:Guid}";

    public const string GetEmployees = "/api/employees";

    public const string UpdateEmployee = "/api/employees";


    // BankAccountEndpoints

    public const string GetBankAccount = "/api/bankaccounts/{id:Guid}";

    public const string CreateBankAccount = "/api/bankaccounts";

    public const string UpdateBankAccount = "/api/bankaccounts";

    public const string DeleteBankAccount = "/api/bankaccounts/{id:Guid}";

}