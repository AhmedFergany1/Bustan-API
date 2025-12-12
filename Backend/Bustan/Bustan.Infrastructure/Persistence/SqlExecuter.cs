using Bustan.Application.AI.Analysis.IServices;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Bustan.Infrastructure.Persistence
{
    public class SqlExecutor : ISqlExecutor
    {
        private readonly string _connectionString;

        public SqlExecutor(IConfiguration config)
        {
            _connectionString = config
                .GetConnectionString("DefaultConnection")!;
        }

        public async Task<List<Dictionary<string, object>>> Execute(string sql)
        {
            var list = new List<Dictionary<string, object>>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }

                list.Add(row);
            }

            return list;
        }
    }
}
