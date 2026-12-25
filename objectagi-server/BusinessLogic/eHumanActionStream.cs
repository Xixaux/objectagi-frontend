using System;
using System.Collections.Generic;
using Npgsql;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class eHumanActionStream
    {
        public static List<string> MyListName = new List<string>();
        public static List<string> eHumanRuntimeActions = new List<string>();
        public static bool IsRuntimeeHumanAction;

        // Replace with your actual PostgreSQL connection string / configuration lookup
        private static readonly string ConnectionString =
            Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
            ?? "Host=localhost;Database=your_db;Username=your_user;Password=your_password";

        public void RuntimeActions()
        {
            var queries = Declarations.runtime_user_query;
            bool sequenceMatched = false;

            if (queries != null && queries.Count >= 4)
            {
                for (int i = 0; i <= queries.Count - 4; i++)
                {
                    if (string.Equals(queries[i]?.Trim(), "what", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(queries[i + 1]?.Trim(), "are", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(queries[i + 2]?.Trim(), "you", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(queries[i + 3]?.Trim(), "doing", StringComparison.OrdinalIgnoreCase))
                    {
                        sequenceMatched = true;
                        break;
                    }
                }
            }

            if (sequenceMatched)
            {
                var foundActions = new List<string>();

                const string sql = @"
                    SELECT ""action""
                    FROM engine.""eHumanActions""
                    WHERE currentaction = TRUE;";

                try
                {
                    using var conn = new NpgsqlConnection(ConnectionString);
                    conn.Open();

                    using var cmd = new NpgsqlCommand(sql, conn);
                    using var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            foundActions.Add(reader.GetString(0).TrimEnd());
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error querying engine.\"eHumanActions\": {ex.Message}");
                    foundActions.Clear();
                }

                if (foundActions.Count > 0)
                {
                    eHumanRuntimeActions = foundActions;
                    IsRuntimeeHumanAction = true;
                }
                else
                {
                    // Backup when no rows with currentaction = TRUE are found
                    eHumanRuntimeActions = new List<string>();
                    IsRuntimeeHumanAction = false;
                }
            }

            _ = 1 + 1;
        }
    }
}