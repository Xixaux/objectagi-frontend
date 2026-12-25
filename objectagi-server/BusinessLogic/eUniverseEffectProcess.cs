using Npgsql;
using System;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class eUniverseEffectProcess
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor for seamless local/production environment splitting
        public eUniverseEffectProcess()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables() // 👈 Injects AWS configurations dynamically
                .Build();
        }

        // Keep this for Dependency Injection context compatibility if used elsewhere
        public eUniverseEffectProcess(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        // Property to store the latest value for other classes to use
        public int LatestIncrement { get; private set; } = -1;

        public void EnvironmentImpact()
        {
            int currentIncrement = -1;

            // Dynamically query your configuration hierarchy, fallback smoothly to local string
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();

                string sql = @"SELECT COALESCE(MAX(""CurrentIncrement""), 0) 
                               FROM engine.""eUniverseMain""";

                using var cmd = new NpgsqlCommand(sql, conn);
                var result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    currentIncrement = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EnvironmentImpact DB Error: {ex.Message}");
                currentIncrement = -1;
            }

            // Store the result in the class property
            this.LatestIncrement = currentIncrement;

            // Simple status reporting
            string impactNote = currentIncrement >= 0
                ? $"Current eUniverse increment: {currentIncrement} → moderate simulation activity detected"
                : "Failed to read current increment – possible DB connectivity or schema issue";

            Console.WriteLine($"[EnvironmentImpact] {impactNote}");
        }
    }
}