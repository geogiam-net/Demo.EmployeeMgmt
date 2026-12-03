using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Interfaces.Repositories;
using Demo.EmployeeMgmt.Domain.Entities;
using Demo.EmployeeMgmt.Domain.EntitySettings;
using Demo.EmployeeMgmt.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Demo.EmployeeMgmt.Infrastructure.SqlRepository.Repositories;

public sealed class EmployeeRepository(IConfiguration configuration) : RepositoryBase(configuration), IEmployeeRepository
{
    private const string EmployeeColumns = """
        e.[Id],
        e.[Anrede] AS [Salutation],
        e.[Vorname] AS [Name],
        e.[Nachname] AS [Lastname],
        e.[Strasse] AS [Street],
        e.[PLZ] AS [ZipCode],
        e.[Stadt] AS [City],
        e.[EMail] AS [Email],
        e.[Rufnummer] AS [Telephone],
        e.[Geburtsdatum] AS [Birthday]
        """;

    public async Task<Employee?> GetEmployeeAsync(Guid id, CancellationToken ct)
    {
        var connectionString = GetConnectionString();
        var query = $"""
            SELECT {EmployeeColumns},
                b.[Id] AS [BankAccountId],
                b.[BenutzerId] AS [BankEmployeeId],
                b.[IBAN] AS [Iban],
                b.[BIC] AS [Bic],
                b.[Bank] AS [BankName]
            FROM [dbo].[Benutzer] AS e
            LEFT JOIN [dbo].[Bankverbindung] AS b ON b.[BenutzerId] = e.[Id]
            WHERE e.[Id] = @Id
              AND e.[Vorname] IS NOT NULL
              AND e.[Nachname] IS NOT NULL
              AND e.[Geburtsdatum] IS NOT NULL;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(ct);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;
        await using var reader = await command.ExecuteReaderAsync(ct);

        Employee? employee = null;
        while (await reader.ReadAsync(ct))
        {
            employee ??= MapEmployee(reader);

            if (!reader.IsDBNull(reader.GetOrdinal("BankAccountId")))
            {
                employee.BankAccounts.Add(new BankAccount
                {
                    Id = reader.GetGuid(reader.GetOrdinal("BankAccountId")),
                    EmployeeId = reader.GetGuid(reader.GetOrdinal("BankEmployeeId")),
                    Iban = reader.IsDBNull(reader.GetOrdinal("Iban"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("Iban")),
                    Bic = GetNullableString(reader, "Bic"),
                    BankName = reader.IsDBNull(reader.GetOrdinal("BankName"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("BankName"))
                });
            }
        }

        return employee;
    }

    public async Task<PagedResult<Employee>> GetEmployeesAsync(
        int pageSize = EmployeePageLimits.DefaultPageSize,
        int pageNum = 0,
        string? likeNameOrLastname = null,
        CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, EmployeePageLimits.MaxPageSize);
        ArgumentOutOfRangeException.ThrowIfNegative(pageNum);

        var offset = (long)pageNum * pageSize;
        var filter = string.IsNullOrWhiteSpace(likeNameOrLastname)
            ? null
            : $"%{EscapeLikePattern(likeNameOrLastname.Trim())}%";

        var query = $"""
            SELECT COUNT_BIG(*)
            FROM [dbo].[Benutzer] AS e
            WHERE e.[Vorname] IS NOT NULL
              AND e.[Nachname] IS NOT NULL
              AND e.[Geburtsdatum] IS NOT NULL
              AND (
                  @Filter IS NULL
                  OR e.[Vorname] COLLATE Latin1_General_100_CI_AS LIKE @Filter ESCAPE '\'
                  OR e.[Nachname] COLLATE Latin1_General_100_CI_AS LIKE @Filter ESCAPE '\'
              );

            SELECT {EmployeeColumns}
            FROM [dbo].[Benutzer] AS e
            WHERE e.[Vorname] IS NOT NULL
              AND e.[Nachname] IS NOT NULL
              AND e.[Geburtsdatum] IS NOT NULL
              AND (
                  @Filter IS NULL
                  OR e.[Vorname] COLLATE Latin1_General_100_CI_AS LIKE @Filter ESCAPE '\'
                  OR e.[Nachname] COLLATE Latin1_General_100_CI_AS LIKE @Filter ESCAPE '\'
              )
            ORDER BY e.[Nachname] DESC, e.[Vorname] DESC, e.[Id] ASC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var employees = new List<Employee>();
        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(ct);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Filter", SqlDbType.VarChar, 8000).Value = (object?)filter ?? DBNull.Value;
        command.Parameters.Add("@Offset", SqlDbType.BigInt).Value = offset;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
        await using var reader = await command.ExecuteReaderAsync(ct);

        if (!await reader.ReadAsync(ct))
        {
            throw new InvalidOperationException("The employee count query returned no result.");
        }

        var totalCount = reader.GetInt64(0);
        if (!await reader.NextResultAsync(ct))
        {
            throw new InvalidOperationException("The employee page query returned no result.");
        }

        while (await reader.ReadAsync(ct))
        {
            employees.Add(MapEmployee(reader));
        }

        return new PagedResult<Employee>(employees, totalCount, pageNum, pageSize);
    }
    private static string EscapeLikePattern(string value) => value
        .Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("%", "\\%", StringComparison.Ordinal)
        .Replace("_", "\\_", StringComparison.Ordinal)
        .Replace("[", "\\[", StringComparison.Ordinal);

    public async Task<ResultDto<bool>> UpdateEmployeeAsync(Employee employee, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(employee);

        var connectionString = GetConnectionString();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(ct);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
            IsolationLevel.Serializable,
            ct);

        const string duplicateCheck = """
            SELECT TOP (1) 1
            FROM [dbo].[Benutzer] WITH (UPDLOCK, HOLDLOCK)
            WHERE [Vorname] = @Name
              AND [Nachname] = @Lastname
              AND [Geburtsdatum] = @Birthday
              AND [Id] <> @Id;
            """;

        await using (var duplicateCommand = new SqlCommand(duplicateCheck, connection, transaction))
        {
            AddIdentityParameters(duplicateCommand, employee);
            var duplicate = await duplicateCommand.ExecuteScalarAsync(ct);
            if (duplicate is not null)
            {
                return new ResultDto<bool>(false, Error.Conflict, new List<string> { "User with this name, lastname and birthday already exists." });
            }
        }

        const string update = """
            UPDATE [dbo].[Benutzer]
            SET [Anrede] = @Salutation,
                [Vorname] = @Name,
                [Nachname] = @Lastname,
                [Strasse] = @Street,
                [PLZ] = @ZipCode,
                [Stadt] = @City,
                [EMail] = @Email,
                [Rufnummer] = @Telephone,
                [Geburtsdatum] = @Birthday
            WHERE [Id] = @Id;
            """;

        await using (var updateCommand = new SqlCommand(update, connection, transaction))
        {
            AddIdentityParameters(updateCommand, employee);
            AddNullableString(updateCommand, "@Salutation", EmployeeSettings.SalutationMaxLength, employee.Salutation);
            AddNullableString(updateCommand, "@Street", EmployeeSettings.StreetMaxLength, employee.Street);
            AddNullableString(updateCommand, "@ZipCode", EmployeeSettings.ZipCodeMaxLength, employee.ZipCode);
            AddNullableString(updateCommand, "@City", EmployeeSettings.CityMaxLength, employee.City);
            AddNullableString(updateCommand, "@Email", EmployeeSettings.EmailMaxLength, employee.Email);
            AddNullableString(updateCommand, "@Telephone", EmployeeSettings.TelephoneMaxLength, employee.Telephone);

            var affectedRows = await updateCommand.ExecuteNonQueryAsync(ct);
            if (affectedRows == 0)
            {
                return new ResultDto<bool>(false, Error.NotFound, new List<string> { $"Employee '{employee.Id}' was not found." });
            }
        }

        await transaction.CommitAsync(ct);

        return new ResultDto<bool>(true);
    }

    private static Employee MapEmployee(SqlDataReader reader) => new()
    {
        Id = reader.GetGuid(reader.GetOrdinal("Id")),
        Salutation = GetNullableString(reader, "Salutation"),
        Name = reader.GetString(reader.GetOrdinal("Name")),
        Lastname = reader.GetString(reader.GetOrdinal("Lastname")),
        Street = GetNullableString(reader, "Street"),
        ZipCode = GetNullableString(reader, "ZipCode"),
        City = GetNullableString(reader, "City"),
        Email = GetNullableString(reader, "Email"),
        Telephone = GetNullableString(reader, "Telephone"),
        Birthday = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("Birthday")))
    };

    private static void AddIdentityParameters(SqlCommand command, Employee employee)
    {
        command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = employee.Id;
        command.Parameters.Add("@Name", SqlDbType.VarChar, EmployeeSettings.NameMaxLength).Value = employee.Name;
        command.Parameters.Add("@Lastname", SqlDbType.VarChar, EmployeeSettings.LastnameMaxLength).Value = employee.Lastname;
        command.Parameters.Add("@Birthday", SqlDbType.Date).Value = employee.Birthday.ToDateTime(TimeOnly.MinValue);
    }
}