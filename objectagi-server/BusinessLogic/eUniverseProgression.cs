using Npgsql;
using System;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public static class eUniverseProgression
    {
        public static int nextIncrement;

        private static string GetConnectionString()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables() // 👈 Pulls AWS task environment overrides
                .Build();

            return configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";
        }

        public static void IncrementCurrentIncrement()
        {
            string connectionString = GetConnectionString();

            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                // Updated to reference the 'engine' schema
                var selectCmd = new NpgsqlCommand(
                    "SELECT COALESCE(MAX(\"CurrentIncrement\"), 0) FROM engine.\"eUniverseMain\"", 
                    conn, transaction);

                object result = selectCmd.ExecuteScalar();
                int currentMax = Convert.ToInt32(result);

                nextIncrement = currentMax + 1;

                string insertSql = @"
                    INSERT INTO engine.""eUniverseMain"" 
                    (
                        ""UniverseEnvironmentName"",
                        ""CurrentIncrement"",
                        ""ActiveIncrement"",
                        ""SelectedIncrement"",
                        ""CreatedDate"",
                        ""Name"",
                        ""Value""
                    )
                    VALUES 
                    (
                        @UniverseEnvironmentName,
                        @CurrentIncrement,
                        @ActiveIncrement,
                        @SelectedIncrement,
                        NOW(),
                        @Name,
                        @Value
                    )";

                using var cmd = new NpgsqlCommand(insertSql, conn, transaction);
                cmd.Parameters.AddWithValue("@UniverseEnvironmentName", "A");
                cmd.Parameters.AddWithValue("@CurrentIncrement", nextIncrement);
                cmd.Parameters.AddWithValue("@ActiveIncrement", nextIncrement);
                cmd.Parameters.AddWithValue("@SelectedIncrement", nextIncrement);
                cmd.Parameters.AddWithValue("@Name", "Increment Update");
                cmd.Parameters.AddWithValue("@Value", nextIncrement);

                cmd.ExecuteNonQuery();

                transaction.Commit();
            }
            catch (PostgresException pgEx)
            {
                transaction.Rollback();
                // Error 42P01 will specifically mention engine.eUniverseMain if it's missing
                Console.WriteLine($"Postgres Error: {pgEx.SqlState} - {pgEx.MessageText}");
                throw;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Increment failed: {ex.Message}");
                throw;
            }
        }
    }
}