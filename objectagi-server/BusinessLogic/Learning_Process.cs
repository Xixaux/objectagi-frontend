using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class Learning_Process
    {
        private readonly IConfiguration _configuration;

        public List<string> ProcessObjectSequenceMatches { get; private set; } = new List<string>();
        public string LastStatus { get; private set; } = "NotRun";
        public int LastLoggedCount { get; private set; }
        public IReadOnlyList<string> LastLoggedObjects { get; private set; } = Array.Empty<string>();

        public Learning_Process()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }

        public Learning_Process(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void ActionSignals()
        {
            ProcessObjectSequenceMatches = new List<string>();
            LastLoggedCount = 0;
            LastLoggedObjects = Array.Empty<string>();

            var queryItems = Declarations.runtime_user_query;
            var directionDescriptors = Declarations.Direction_Descriptor;

            if (queryItems == null || queryItems.Count == 0 ||
                directionDescriptors == null || directionDescriptors.Count == 0)
            {
                LastStatus = "NoMatch";
                return;
            }

            var descriptorSet = new HashSet<string>(
                directionDescriptors
                    .Where(d => !string.IsNullOrWhiteSpace(d))
                    .Select(d => d.Trim()),
                StringComparer.OrdinalIgnoreCase
            );

            if (descriptorSet.Count == 0)
            {
                LastStatus = "NoMatch";
                return;
            }

            var matchedObjects = queryItems
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => item.Trim())
                .Where(item => descriptorSet.Contains(item))
                .ToList();

            if (matchedObjects.Count == 0)
            {
                LastStatus = "NoMatch";
                return;
            }

            ProcessObjectSequenceMatches = matchedObjects;
            LastLoggedObjects = ProcessObjectSequenceMatches;

            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? _configuration.GetConnectionString("object_agi_local")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            const string insertSql = @"
                INSERT INTO engine.""CognitiveProcessLearning""
                    (""LoggedProcessObject"", ""ObjectIterations"")
                VALUES
                    (@LoggedProcessObject, @ObjectIterations);";

            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();

                using var tx = conn.BeginTransaction();

                foreach (string item in ProcessObjectSequenceMatches)
                {
                    using var cmd = new NpgsqlCommand(insertSql, conn, tx);
                    cmd.Parameters.AddWithValue("@LoggedProcessObject", item);
                    cmd.Parameters.AddWithValue("@ObjectIterations", 1);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();

                LastStatus = "Inserted";
                LastLoggedCount = ProcessObjectSequenceMatches.Count;
            }
            catch (Exception ex)
            {
                LastStatus = $"Error: {ex.Message}";
                LastLoggedCount = 0;
                Console.WriteLine($"[ActionSignals DB ERROR] {ex.Message}");
            }
        }
    }
}