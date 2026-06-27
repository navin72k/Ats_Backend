using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationGate.AdoConnection
{
    public class SqlConnectionFactory(IConfiguration config, ILogger<SqlConnectionFactory> logger) : IDbConnectionFactory
    {
        private readonly string _connectionString =
            config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'Default' not found.");

        public async Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
        {
            var connection = new SqlConnection(_connectionString);
            try
            {
                await connection.OpenAsync(ct);
                return connection;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to open SQL connection");
                await connection.DisposeAsync(); // dispose immediately if open failed
                throw;
            }
        }
    }
}
