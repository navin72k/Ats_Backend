using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
namespace ApplicationGate.AdoConnection
{
    public interface ISpExecutor
    {
        Task<DataTable> ExecuteParametrizeCommandAsync(SpCommand command, CancellationToken ct = default);
        Task<DataSet> ExecuteParametrizeCommandMultipleAsync(SpCommand command, CancellationToken ct = default);
        Task<int> ExecuteNonQueryAsync(SpCommand command, CancellationToken ct = default);
        Task<T?> ExecuteScalarAsync<T>(SpCommand command, CancellationToken ct = default);
    }
}
