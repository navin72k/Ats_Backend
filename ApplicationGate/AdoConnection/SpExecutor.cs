// Data/SpExecutor.cs
using ApplicationGate.AdoConnection;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;

public class SpExecutor(IDbConnectionFactory connectionFactory, ILogger<SpExecutor> logger) : ISpExecutor
{
    public async Task<DataTable> ExecuteParametrizeCommandAsync(SpCommand command, CancellationToken ct = default)
    {
        var ds = await ExecuteParametrizeCommandMultipleAsync(command, ct);
        return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
    }

    public async Task<DataSet> ExecuteParametrizeCommandMultipleAsync(SpCommand command, CancellationToken ct = default)
    {
        SqlConnection? conn = null;
        SqlCommand? cmd = null;

        try
        {
            conn = await connectionFactory.CreateOpenConnectionAsync(ct);
            cmd = BuildCommand(command, conn);

            var ds = new DataSet();
            using var adapter = new SqlDataAdapter(cmd);
            await Task.Run(() => adapter.Fill(ds), ct);

            SyncOutputParameters(command, cmd);
            return ds;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error executing {Proc}", command.CommandText);
            throw;
        }
        finally
        {
            // Close explicitly first (returns to pool faster than waiting on GC/Dispose)
            if (cmd is not null) await cmd.DisposeAsync();
            if (conn is not null)
            {
                if (conn.State != ConnectionState.Closed)
                    await conn.CloseAsync();
                await conn.DisposeAsync();
            }
        }
    }

    public async Task<int> ExecuteNonQueryAsync(SpCommand command, CancellationToken ct = default)
    {
        SqlConnection? conn = null;
        SqlCommand? cmd = null;

        try
        {
            conn = await connectionFactory.CreateOpenConnectionAsync(ct);
            cmd = BuildCommand(command, conn);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            SyncOutputParameters(command, cmd);
            return rows;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error executing {Proc}", command.CommandText);
            throw;
        }
        finally
        {
            if (cmd is not null) await cmd.DisposeAsync();
            if (conn is not null)
            {
                if (conn.State != ConnectionState.Closed)
                    await conn.CloseAsync();
                await conn.DisposeAsync();
            }
        }
    }

    public async Task<T?> ExecuteScalarAsync<T>(SpCommand command, CancellationToken ct = default)
    {
        SqlConnection? conn = null;
        SqlCommand? cmd = null;

        try
        {
            conn = await connectionFactory.CreateOpenConnectionAsync(ct);
            cmd = BuildCommand(command, conn);

            var result = await cmd.ExecuteScalarAsync(ct);
            SyncOutputParameters(command, cmd);

            if (result is null || result == DBNull.Value) return default;
            return (T)Convert.ChangeType(result, typeof(T));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error executing {Proc}", command.CommandText);
            throw;
        }
        finally
        {
            if (cmd is not null) await cmd.DisposeAsync();
            if (conn is not null)
            {
                if (conn.State != ConnectionState.Closed)
                    await conn.CloseAsync();
                await conn.DisposeAsync();
            }
        }
    }

    // BuildCommand and SyncOutputParameters unchanged from before
    private static SqlCommand BuildCommand(SpCommand command, SqlConnection conn)
    {
        var cmd = new SqlCommand(command.CommandText, conn)
        {
            CommandType = command.CommandType
        };

        foreach (var p in command.Parameters)
        {
            var sqlParam = new SqlParameter(p.Name, p.Value ?? DBNull.Value)
            {
                Direction = p.Direction switch
                {
                    ParamDirection.Input => ParameterDirection.Input,
                    ParamDirection.Output => ParameterDirection.Output,
                    ParamDirection.InputOutput => ParameterDirection.InputOutput,
                    ParamDirection.ReturnValue => ParameterDirection.ReturnValue,
                    _ => ParameterDirection.Input
                }
            };

            if (p.DbType.HasValue) sqlParam.DbType = p.DbType.Value;
            if (p.Size > 0) sqlParam.Size = p.Size;

            if (sqlParam.Direction is ParameterDirection.Output or ParameterDirection.InputOutput
                && sqlParam.Value is null)
            {
                sqlParam.Value = DBNull.Value;
            }

            cmd.Parameters.Add(sqlParam);
        }

        return cmd;
    }

    private static void SyncOutputParameters(SpCommand command, SqlCommand cmd)
    {
        foreach (SqlParameter sqlParam in cmd.Parameters)
        {
            if (sqlParam.Direction is ParameterDirection.Output
                or ParameterDirection.InputOutput
                or ParameterDirection.ReturnValue)
            {
                var original = command.Parameters.First(p => p.Name == sqlParam.ParameterName);
                original.Value = sqlParam.Value == DBNull.Value ? null : sqlParam.Value;
            }
        }
    }
}