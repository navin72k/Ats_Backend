using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationGate.AdoConnection
{
    public interface IDbConnectionFactory
    {
        Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken ct = default);
    }
}
