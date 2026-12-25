using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides
using Npgsql;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class MemoryCoreWordStorage
    {
        private readonly IConfiguration _configuration;

		// Scans the sentence picking out every occurrence of those predefined common words, then stores both the full sentence and the list of matches in the database.



        // Fallback parameterless constructor for seamless local/production environment splitting
        public MemoryCoreWordStorage()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }

        // Keep this for Dependency Injection context compatibility if used elsewhere
        public MemoryCoreWordStorage(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void SaveMemory(int agiLoggerOriginMarker = 0, int agiContextMarker = 0)
        {
            string fullSentence = string.Join(" ", Declarations.runtime_user_query);

            if (string.IsNullOrWhiteSpace(fullSentence))
                return;

            string[] keywordList = {
                "I", "by", "has", "under", "have", "of", "from", "at", "what", "in", "with", 
                "when", "where", "how", "who", "you", "your", "we", "our", "me", "he", "she", 
                "their", "they", "them", "than", "it", "is", "was", "nothing", "not", 
                "everything", "something", "anything", "some", "none", "all", "which", 
                "either", "neither", "there", "or", "this", "that", "could", "should", 
                "would", "did", "will", "do", "doing", "done", "am", "can", "be", "if", 
                "else", "then", "why", "otherwise", "though", "although", "therefore", 
                "but", "so", "because", "a", "an", "are", "the", "to", "those", "us", 
                "does", "and", "every", "only", "any", "here", "these", "just", "become", 
                "about", "after", "also", "as", "back", "come", "even", "for", "get", 
                "into", "its", "similar", "make", "on", "other", "out", "over", "way", 
                "never", "forever", "both", "self", "go", "while", "same"
            };

            string pattern = @"\b(" + string.Join("|", keywordList) + @")\b";

            // Dynamically query your configuration hierarchy, fallback smoothly to local string
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            using NpgsqlConnection conn = new NpgsqlConnection(connectionString);
            conn.Open();

            // ────────────────────────────────────────────────────────
            // Insert parent row -> RETURNING must be at the END
            // ────────────────────────────────────────────────────────
            string parentSql = @"
                INSERT INTO engine.""QueryCoreWordMap"" 
                    (""RawUtteranceText"", ""AgiContextMarker"", ""AgiLoggerOriginMarker"") 
                VALUES (@rawText, @contextMarker, @loggerOrigin)
                RETURNING ""UtteranceCaptureId""";

            int newCaptureId;

            using (NpgsqlCommand cmd = new NpgsqlCommand(parentSql, conn))
            {
                cmd.Parameters.AddWithValue("@rawText", fullSentence);
                cmd.Parameters.AddWithValue("@contextMarker", agiContextMarker);
                cmd.Parameters.AddWithValue("@loggerOrigin", agiLoggerOriginMarker > 0 ? agiLoggerOriginMarker : (object)DBNull.Value);

                // ExecuteScalar is correct for getting the RETURNING value
                newCaptureId = (int)cmd.ExecuteScalar();
            }

            // ────────────────────────────────────────────────────────
            // Insert child rows -> QueryCoreWordMapLogger
            // ────────────────────────────────────────────────────────
            var matches = Regex.Matches(fullSentence, pattern, RegexOptions.IgnoreCase);

            string childSql = @"
                INSERT INTO engine.""QueryCoreWordMapLogger"" 
                    (""UtteranceCaptureId"", ""DetectedToken"", ""CharStartIndex"") 
                VALUES (@captureId, @token, @charIndex)";

            foreach (Match match in matches)
            {
                using NpgsqlCommand cmd = new NpgsqlCommand(childSql, conn);
                cmd.Parameters.AddWithValue("@captureId", newCaptureId);
                cmd.Parameters.AddWithValue("@token", match.Value.ToLower());
                cmd.Parameters.AddWithValue("@charIndex", match.Index);

                cmd.ExecuteNonQuery();
            }
        }
    }
}