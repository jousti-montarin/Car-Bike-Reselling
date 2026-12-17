using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Car___Bike_Reselling.DAL
{
    public static class DbHelper
    {
        private const string ExpectedDatabaseName = "CarBikeFranchiseDB";
        private static readonly object ConfigLock = new();
        private static IConfigurationRoot? _configuration;

        private static IConfigurationRoot Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    lock (ConfigLock)
                    {
                        _configuration ??= new ConfigurationBuilder()
                            .SetBasePath(AppContext.BaseDirectory)
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .Build();
                    }
                }

                return _configuration;
            }
        }

        /// <summary>
        /// Reads the DefaultConnection string from appsettings.json.
        /// </summary>
        public static string GetConnectionString()
        {
            string? connectionString = Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' is missing in appsettings.json.");
            }

            return connectionString;
        }

        /// <summary>
        /// Returns a non-sensitive summary of the configured Server and Database for diagnostics.
        /// </summary>
        public static string GetConnectionTargetSummary()
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(GetConnectionString());
                string server = string.IsNullOrWhiteSpace(builder.DataSource) ? "(not set)" : builder.DataSource;
                string database = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "(not set)" : builder.InitialCatalog;
                string authMode = builder.IntegratedSecurity ? "Windows Authentication" : "SQL Server Authentication";
                return $"Server: {server} | Database: {database} | Auth: {authMode}";
            }
            catch (Exception ex)
            {
                return $"Invalid connection string configuration: {ex.Message}";
            }
        }

        /// <summary>
        /// Creates a new SqlConnection using the configured connection string.
        /// Caller is responsible for disposing via a using statement.
        /// </summary>
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        /// <summary>
        /// Creates and opens a new SqlConnection.
        /// Caller is responsible for disposing via a using statement.
        /// </summary>
        public static SqlConnection OpenConnection()
        {
            var connection = CreateConnection();
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Executes a parameterized non-query SQL command (INSERT, UPDATE, DELETE).
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection connection = OpenConnection();
            using SqlCommand command = CreateCommand(connection, sql, parameters);
            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// Executes a parameterized SQL query and returns the first column of the first row.
        /// </summary>
        public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection connection = OpenConnection();
            using SqlCommand command = CreateCommand(connection, sql, parameters);
            return command.ExecuteScalar();
        }

        /// <summary>
        /// Executes a parameterized SQL query and fills a DataTable.
        /// </summary>
        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection connection = OpenConnection();
            using SqlCommand command = CreateCommand(connection, sql, parameters);
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        /// <summary>
        /// Tests SQL Server connectivity by opening a connection, executing SELECT DB_NAME(),
        /// and verifying the connected database is CarBikeFranchiseDB.
        /// </summary>
        public static bool TestConnection(out string connectedDatabase, out string message)
        {
            connectedDatabase = string.Empty;

            try
            {
                string connStr = GetConnectionString();
                if (connStr.Contains("YOUR_SERVER_NAME", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Connection string still contains 'YOUR_SERVER_NAME'. " +
                              "Update appsettings.json with your actual SQL Server instance name from SSMS.";
                    return false;
                }

                using SqlConnection connection = OpenConnection();
                using var command = new SqlCommand("SELECT DB_NAME();", connection);
                object? result = command.ExecuteScalar();
                connectedDatabase = result?.ToString() ?? string.Empty;

                if (string.Equals(connectedDatabase, ExpectedDatabaseName, StringComparison.OrdinalIgnoreCase))
                {
                    message = $"Successfully connected to database '{connectedDatabase}' on server '{connection.DataSource}'.";
                    return true;
                }

                message = $"Connected to server '{connection.DataSource}', but the active database is '{connectedDatabase}' " +
                          $"instead of '{ExpectedDatabaseName}'.";
                return false;
            }
            catch (SqlException ex)
            {
                message = FormatSqlExceptionMessage(ex);
                return false;
            }
            catch (Exception ex)
            {
                message = $"Connection test failed: {ex.Message}";
                return false;
            }
        }

        private static SqlCommand CreateCommand(SqlConnection connection, string sql, SqlParameter[] parameters)
        {
            var command = new SqlCommand(sql, connection);
            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }
            return command;
        }

        private static string FormatSqlExceptionMessage(SqlException ex)
        {
            return ex.Number switch
            {
                4060 => $"Cannot open database '{ExpectedDatabaseName}'. Verify that you executed Database/CarBikeFranchiseDB.sql in SSMS. (SQL Error 4060)",
                18456 => $"Login failed for the configured SQL Server credentials. Check Windows Authentication or SQL Server Authentication settings. (SQL Error 18456)",
                -1 or 2 or 53 => $"Could not reach SQL Server. Verify the server/instance name in appsettings.json and ensure the SQL Server service is running. (SQL Error {ex.Number})",
                _ => $"SQL Server error ({ex.Number}): {ex.Message}"
            };
        }
    }
}
