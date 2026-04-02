using DbHelper.Enums;
using Npgsql;
using System.Data;
using System.Data.OleDb;

namespace DbHelper.Factory
{
    public class DbConnectionFactory
    {
        public static IDbConnection Create(DatabaseType tipo, string connectionString)
        {
            switch (tipo)
            {
                case DatabaseType.Postgres:
                    return new NpgsqlConnection(connectionString);

                default:
                    return new OleDbConnection(connectionString);
            }
        }

        public static IDbConnection Create(string connectionString)
        {
            if (IsPostgres(connectionString))
            {
                return new NpgsqlConnection(ConvertToNpgsqlConnectionString(connectionString));
            }

            return new OleDbConnection(connectionString);
        }

        private static bool IsPostgres(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return false;
            }

            return connectionString.ToUpper().Contains("PROVIDER=PGNP.1");
        }

        // Converte OLEDB → Npgsql
        private static string ConvertToNpgsqlConnectionString(string connectionString)
        {
            var builder = new System.Data.OleDb.OleDbConnectionStringBuilder(connectionString);

            string host = builder.ContainsKey("Data Source") ? builder["Data Source"].ToString() : "";
            string database = builder.ContainsKey("Initial Catalog") ? builder["Initial Catalog"].ToString() : "";
            string user = builder.ContainsKey("User ID") ? builder["User ID"].ToString() : "";
            string password = builder.ContainsKey("Password") ? builder["Password"].ToString() : "";

            return "Host=" + host + ";Database=" + database + ";Username=" + user + ";Password=" + password;
        }
    }
}
