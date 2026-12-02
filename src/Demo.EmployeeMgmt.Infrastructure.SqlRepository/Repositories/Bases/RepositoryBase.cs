using Demo.EmployeeMgmt.Application.Settings;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Demo.EmployeeMgmt.Infrastructure.SqlRepository.Repositories;

public class RepositoryBase(IConfiguration configuration) 
{
    protected string GetConnectionString()
    {
        var connectionString = configuration.GetConnectionString(DatabaseSettings.DatabaseConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"Connection string '{DatabaseSettings.DatabaseConnectionName}' is not configured.");
        }

        return connectionString;
    }

    internal static string? GetNullableString(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    internal static void AddNullableString(SqlCommand command, string name, int size, string? value)
    {
        command.Parameters.Add(name, SqlDbType.VarChar, size).Value = (object?)value ?? DBNull.Value;
    }
}