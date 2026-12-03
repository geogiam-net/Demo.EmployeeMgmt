namespace Demo.EmployeeMgmt.Application.Dtos;

public static class EmployeePageLimits
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
}

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    long TotalCount,
    int PageNumber,
    int PageSize);