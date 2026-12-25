using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class Memory_Conversation
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor for standalone instantiation
        public Memory_Conversation()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            _configuration = builder.Build();
        }

        // Constructor with Dependency Injection support
        public Memory_Conversation(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static List<Dictionary<string, object>> recent_communications = new List<Dictionary<string, object>>();

        public void CommunicationHistoryRecollection()
        {
            recent_communications.Clear();

            string connectionString = _configuration?.GetConnectionString("object_agi_local")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                // TODO: You need to build a function that searches previous messages for a given match, and only searches further in increments (row by row) if one is not found, or some more "intelligence" search system like that

                // Pulls the 6 most recent records from the CommunicationMemory table based on creation timestamp
                string sql = @"
                    SELECT id, ""chatId"", ""AI_ID"", value, ""createdAt"", ""User_ID""
                    FROM engine.""CommunicationMemory""
                    ORDER BY ""createdAt"" DESC
                    LIMIT 6;
                ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var messageRecord = new Dictionary<string, object>
                            {
                                { "Id", reader.IsDBNull(0) ? null : reader.GetString(0) },
                                { "ChatId", reader.IsDBNull(1) ? null : reader.GetString(1) },
                                { "AI_ID", reader.IsDBNull(2) ? null : reader.GetString(2) },
                                { "Value", reader.IsDBNull(3) ? null : reader.GetString(3) },
                                { "CreatedAt", reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4) },
                                { "User_ID", reader.IsDBNull(5) ? null : reader.GetString(5) }
                            };

                            recent_communications.Add(messageRecord);
                        }
                    }
                }
            }
        }
    }
}