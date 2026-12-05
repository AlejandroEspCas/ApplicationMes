using System.Data;
using System.Data.Common;
using ApplicationMesApi.Data;
using ApplicationMesApi.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ApplicationMesApi.Repositories;

public interface IStoredProcedureExecutor
{
    Task<List<T>> QueryAsync<T>(
        string procedure,
        SpParameters parameters,
        Func<DbDataReader, T> map,
        CancellationToken cancellationToken = default);

    Task<T?> QuerySingleAsync<T>(
        string procedure,
        SpParameters parameters,
        Func<DbDataReader, T> map,
        CancellationToken cancellationToken = default);

    Task<int> ExecuteAsync(
        string procedure,
        SpParameters parameters,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Ordered parameter list for a stored procedure call. Decimal parameters are
/// sent with the precision/scale used by the schema (10,2); strings are sent as
/// varchar with the matching column length.
/// </summary>
public sealed class SpParameters
{
    private readonly List<SpParameter> _items = new();

    public SpParameters Add(string name, SqlDbType type, object? value, int size = 0)
    {
        _items.Add(new SpParameter(name, type, value, size));
        return this;
    }

    internal IReadOnlyList<SpParameter> Items => _items;

    internal sealed record SpParameter(string Name, SqlDbType Type, object? Value, int Size);
}

/// <summary>
/// Lightweight ADO.NET wrapper that runs stored procedures on the same
/// connection (and transaction) as the EF Core DbContext.
/// </summary>
public sealed class StoredProcedureExecutor : IStoredProcedureExecutor
{
    private readonly MesDbContext _db;

    public StoredProcedureExecutor(MesDbContext db)
    {
        _db = db;
    }

    public async Task<List<T>> QueryAsync<T>(
        string procedure,
        SpParameters parameters,
        Func<DbDataReader, T> map,
        CancellationToken cancellationToken = default)
    {
        return await ExecuteReaderAsync(
            procedure,
            parameters,
            async (reader, token) =>
            {
                var rows = new List<T>();

                while (await reader.ReadAsync(token))
                {
                    rows.Add(map(reader));
                }

                return rows;
            },
            cancellationToken);
    }

    public async Task<T?> QuerySingleAsync<T>(
        string procedure,
        SpParameters parameters,
        Func<DbDataReader, T> map,
        CancellationToken cancellationToken = default)
    {
        return await ExecuteReaderAsync(
            procedure,
            parameters,
            async (reader, token) =>
            {
                if (await reader.ReadAsync(token))
                {
                    return map(reader);
                }

                return default;
            },
            cancellationToken);
    }

    public async Task<int> ExecuteAsync(
        string procedure,
        SpParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var connection = (SqlConnection)_db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = CreateCommand(connection, procedure, parameters);
            return await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (SqlException ex) when (ShouldMap(ex))
        {
            throw MapException(ex);
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    private async Task<TResult> ExecuteReaderAsync<TResult>(
        string procedure,
        SpParameters parameters,
        Func<DbDataReader, CancellationToken, Task<TResult>> read,
        CancellationToken cancellationToken)
    {
        var connection = (SqlConnection)_db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = CreateCommand(connection, procedure, parameters);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            return await read(reader, cancellationToken);
        }
        catch (SqlException ex) when (ShouldMap(ex))
        {
            throw MapException(ex);
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    private SqlCommand CreateCommand(SqlConnection connection, string procedure, SpParameters parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = procedure;
        command.CommandType = CommandType.StoredProcedure;
        command.CommandTimeout = 30;

        if (_db.Database.CurrentTransaction?.GetDbTransaction() is SqlTransaction transaction)
        {
            command.Transaction = transaction;
        }

        foreach (var parameter in parameters.Items)
        {
            var sqlParameter = parameter.Size > 0
                ? command.Parameters.Add(parameter.Name, parameter.Type, parameter.Size)
                : command.Parameters.Add(parameter.Name, parameter.Type);

            if (parameter.Type == SqlDbType.Decimal)
            {
                sqlParameter.Precision = 10;
                sqlParameter.Scale = 2;
            }

            sqlParameter.Value = parameter.Value ?? DBNull.Value;
        }

        return command;
    }

    private static bool ShouldMap(SqlException exception) =>
        exception.Number is 50001 or 50002 or 50003 or 2601 or 2627 or 547;

    private static Exception MapException(SqlException exception) => exception.Number switch
    {
        50001 => new ConflictException(exception.Message),
        50002 => new BusinessRuleException(exception.Message),
        50003 => new NotFoundException(exception.Message),
        2601 or 2627 => new ConflictException(
            "A record with the same unique value already exists."),
        547 => new BusinessRuleException(
            "The operation violates a database constraint."),
        _ => exception
    };
}

internal static class DbReaderExtensions
{
    public static int GetInt32Value(this DbDataReader reader, string column) =>
        reader.GetInt32(reader.GetOrdinal(column));

    public static string GetStringValue(this DbDataReader reader, string column) =>
        reader.GetString(reader.GetOrdinal(column));

    public static decimal GetDecimalValue(this DbDataReader reader, string column) =>
        reader.GetDecimal(reader.GetOrdinal(column));

    public static bool GetBooleanValue(this DbDataReader reader, string column) =>
        reader.GetBoolean(reader.GetOrdinal(column));

    public static DateTime GetDateTimeValue(this DbDataReader reader, string column) =>
        reader.GetDateTime(reader.GetOrdinal(column));
}
