using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // MemoryIndex Db ─► MemoryRecall.cs

    // TODO: Works with an inactivate table, modify table to score usable AI ID and User ID connected memory 

    /* Integrate these as the basis for Similarity Scoring.


    TODO: Also do actual spatial similar recall

     */

    public class Memory_Communication
    {
        private readonly IConfiguration _configuration;

        public Memory_Communication()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();
            _configuration = builder.Build();
        }

        public Memory_Communication(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// List of raw, unsplit strings pulled from the previous 10 CommunicationMemory entries.
        /// </summary>
        public List<string> LastLoadedRawInputs { get; private set; } = new List<string>();

        /// <summary>
        /// Combined list of tokens from all loaded previous memory entries.
        /// </summary>
        public static List<string> CommunicationComparisonObject = new List<string>();

        /// <summary>
        /// Space-delimited string representation of CommunicationComparisonObject.
        /// </summary>
        public static string CommunicationComparisonJoined =>
            CommunicationComparisonObject != null ? string.Join(" ", CommunicationComparisonObject) : string.Empty;

        /// <summary>
        /// Similarity score: number of words/tokens from Declarations.runtime_user_query 
        /// that appear across the previous 10 memory inputs.
        /// </summary>
        public int memory_similarity_score_string = 0;

        /// <summary>
        /// Loads up to 10 previous UserSecondPersonStringInput entries from CommunicationMemory,
        /// skipping the absolute latest entry to avoid self-matching.
        /// </summary>
        public bool LoadCommunicationComparisonFromLatestEntry()
        {
            string connectionString = _configuration.GetConnectionString("object_agi_local") ??
                "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            var rawInputs = new List<string>();

            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();

                // Fetch the latest 11 entries ordered by ID descending. 
                // This guarantees we get the most recent records regardless of timestamp collisions.
                string sql = @"
                    SELECT ""UserSecondPersonStringInput""
                    FROM engine.""CommunicationMemory""
                    ORDER BY ""CommunicationMemory_ID"" DESC
                    LIMIT 11;";

                using var cmd = new NpgsqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != DBNull.Value)
                    {
                        rawInputs.Add(reader[0].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load previous memory inputs: {ex.Message}");
                return false;
            }

            // Skip the very first record (index 0), which is the current running query, 
            // and take up to the next 10 historical entries.
            LastLoadedRawInputs = rawInputs.Skip(1).Take(10).ToList();

            if (LastLoadedRawInputs.Count == 0)
            {
                CommunicationComparisonObject.Clear();
                return false;
            }

            // Flatten tokens from all 10 previous queries into our comparison pool
            var allTokens = LastLoadedRawInputs
                .SelectMany(input => input.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .ToList();

            CommunicationComparisonObject.Clear();
            CommunicationComparisonObject.AddRange(allTokens);

            return true;
        }

        public void CalculateMemorySimilarityScore()
        {
            if (Declarations.runtime_user_query == null || CommunicationComparisonObject == null)
            {
                memory_similarity_score_string = 0;
                return;
            }

            if (Declarations.runtime_user_query.Count == 0)
            {
                memory_similarity_score_string = 0;
                return;
            }

            var memorySet = new HashSet<string>(
                CommunicationComparisonObject,
                StringComparer.OrdinalIgnoreCase
            );

            int matchCount = 0;

            foreach (var token in Declarations.runtime_user_query)
            {
                if (memorySet.Contains(token))
                {
                    matchCount++;
                }
            }

            memory_similarity_score_string = matchCount;
        }
    }
}
