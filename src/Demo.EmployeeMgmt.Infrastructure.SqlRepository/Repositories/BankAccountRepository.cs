using Demo.EmployeeMgmt.Application.Dtos;
using Demo.EmployeeMgmt.Application.Interfaces.Repositories;
using Demo.EmployeeMgmt.Domain.Entities;
using Demo.EmployeeMgmt.Domain.EntitySettings;
using Demo.EmployeeMgmt.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Demo.EmployeeMgmt.Infrastructure.SqlRepository.Repositories;

public sealed class BankAccountRepository(IConfiguration configuration)
    : RepositoryBase(configuration), IBankAccountRepository
{
    public async Task<BankAccount?> GetBankAccountAsync(Guid id, CancellationToken ct)
    {
        const string query = """
            SELECT [Id], [BenutzerId] AS [EmployeeId], [IBAN], [BIC], [Bank] AS [BankName]
            FROM [dbo].[Bankverbindung]
            WHERE [Id] = @Id;
            """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(ct);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;
        await using var reader = await command.ExecuteReaderAsync(ct);

        if (!await reader.ReadAsync(ct))
        {
            return null;
        }

        return MapBankAccount(reader);
    }

    public async Task<ResultDto<Guid>> CreateBankAccountAsync(BankAccount bankAccount, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(bankAccount);
        if (bankAccount.Id == Guid.Empty)
        {
            return new ResultDto<Guid>(Guid.Empty, Error.ParameterError, new List<string> { "Bank account Id is required." });
        }

        const string query = """
            INSERT INTO [dbo].[Bankverbindung] ([Id], [BenutzerId], [IBAN], [BIC], [Bank])
            VALUES (@Id, @EmployeeId, @Iban, @Bic, @BankName);
            """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(ct);
        await using var command = new SqlCommand(query, connection);
        AddBankAccountParameters(command, bankAccount);
        await command.ExecuteNonQueryAsync(ct);

        return new ResultDto<Guid>(bankAccount.Id);
    }

    public async Task<ResultDto<bool>> UpdateBankAccountAsync(BankAccount bankAccount, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(bankAccount);
        if (bankAccount.Id == Guid.Empty)
        {
            return new ResultDto<bool>(false, Error.ParameterError, new List<string> { "Bank account Id is required." });
        }

        const string query = """
            UPDATE [dbo].[Bankverbindung]
            SET [BenutzerId] = @EmployeeId,
                [IBAN] = @Iban,
                [BIC] = @Bic,
                [Bank] = @BankName
            WHERE [Id] = @Id;
            """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(ct);
        await using var command = new SqlCommand(query, connection);
        AddBankAccountParameters(command, bankAccount);

        if (await command.ExecuteNonQueryAsync(ct) == 0)
        {
            return new ResultDto<bool>(false, Error.NotFound, new List<string> { $"Bank account '{bankAccount.Id}' was not found." });
        }

        return new ResultDto<bool>(true);
    }

    public async Task<ResultDto<bool>> DeleteBankAccountAsync(Guid id, CancellationToken ct)
    {
        if (id == Guid.Empty)
        {
            return new ResultDto<bool>(false, Error.ParameterError, new List<string> { "Bank account Id is required." });
        }

        const string query = "DELETE FROM [dbo].[Bankverbindung] WHERE [Id] = @Id;";

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(ct);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;

        if (await command.ExecuteNonQueryAsync(ct) == 0)
        {
            return new ResultDto<bool>(false, Error.NotFound, new List<string> { $"Bank account '{id}' was not found." });
        }

        return new ResultDto<bool>(true);
    }

    private static BankAccount MapBankAccount(SqlDataReader reader) => new()
    {
        Id = reader.GetGuid(reader.GetOrdinal("Id")),
        EmployeeId = reader.GetGuid(reader.GetOrdinal("EmployeeId")),
        Iban = GetNullableString(reader, "IBAN") ?? string.Empty,
        Bic = GetNullableString(reader, "BIC"),
        BankName = GetNullableString(reader, "BankName") ?? string.Empty
    };

    private static void AddBankAccountParameters(SqlCommand command, BankAccount bankAccount)
    {
        command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = bankAccount.Id;
        command.Parameters.Add("@EmployeeId", SqlDbType.UniqueIdentifier).Value = bankAccount.EmployeeId;
        command.Parameters.Add("@Iban", SqlDbType.VarChar, BankAccountSettings.IbanMaxLength).Value = bankAccount.Iban;
        AddNullableString(command, "@Bic", BankAccountSettings.BicMaxLength, bankAccount.Bic);
        command.Parameters.Add("@BankName", SqlDbType.VarChar, BankAccountSettings.BankNameMaxLength).Value = bankAccount.BankName;
    }
}