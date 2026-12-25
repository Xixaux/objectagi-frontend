using Microsoft.Extensions.Configuration; // 👈 Added this for ConfigurationBuilder
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // TODO: This function needs to be reconciled with LearnedItemRetrieval

    /* TODO
- * AI believes
    + believes what
    ++ believes what from who
    + believes it why
    --possible reasons--
    ++ based on personal experience
    OR
    AI does not believes
    */

    // TODO: Belief vs. disbelief is currently binary (just checking DB existence); needs heavy cognitive upscaling.

    // TODO: Ensure engine."BeliefIndex"."BeliefItem" (and other string columns) are migrated to text, not bpchar(n).
    // Trailing space padding on bpchar causes silent traps in LIKE/ILIKE/regex checks, unique constraints,
    // and any future reader.GetString() reads (call .Trim() if legacy rows exist). Avoid TRIM() in
    // WHERE clauses unless backed by an expression index so B-tree lookups stay fast.

    public class BeliefSchemas
    {
        public static List<string> Learned_and_Believed_Items = new List<string>();
        public static List<string> Unknown_Belief_Pending_Items = new List<string>();
        public static List<string> belief_item = new List<string>();

        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor so existing calls keep working perfectly
        public BeliefSchemas()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables() // 👈 Dynamically reads AWS container environment variables
                .Build();
        }

        // Keep this for Dependency Injection compatibility if needed
        public BeliefSchemas(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void BeliefProcessing()
        {
            var nounObjects = Declarations.runtime_query_noun_objects;
            if (nounObjects == null || nounObjects.Count == 0)
            {
                return;
            }

            if (!Declarations.query_is_statement)
            {
                return;
            }

            // Normalize list: trim, drop empty entries, split multi-word entries if needed while keeping phrases
            List<string> cleanedTerms = nounObjects
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => item.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (cleanedTerms.Count == 0)
            {
                return;
            }

            // Individual words across all noun objects (for "any word" matching)
            List<string> allWords = cleanedTerms
                .SelectMany(term => term.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(w => w.Trim())
                .Where(w => w.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            Learned_and_Believed_Items.Clear();
            Unknown_Belief_Pending_Items.Clear();
            belief_item.Clear();

            // Matches rows where BeliefTopic contains ANY word from the list (OR)
            // OR contains ALL words from the list (AND) — parameterized to avoid SQL injection.
            string sql = @"
                SELECT DISTINCT ""BeliefItem"", ""BeliefTopic""
                FROM engine.""BeliefIndex""
                WHERE ""BeliefTopic"" IS NOT NULL
                  AND (
                        (
                            cardinality(@AnyWords::text[]) > 0
                            AND EXISTS (
                                SELECT 1
                                FROM unnest(@AnyWords::text[]) AS w
                                WHERE ""BeliefTopic"" ILIKE ('%' || w || '%')
                            )
                        )
                        OR
                        (
                            cardinality(@AllWords::text[]) > 0
                            AND NOT EXISTS (
                                SELECT 1
                                FROM unnest(@AllWords::text[]) AS w
                                WHERE ""BeliefTopic"" NOT ILIKE ('%' || w || '%')
                            )
                        )
                    );";

            // Dynamically fetch the connection string. Falls back to your local string if missing from appsettings.json
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            try
            {
                var matchedBeliefs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var matchedTopics = new List<string>();

                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    using (var command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@AnyWords", allWords.ToArray());
                        command.Parameters.AddWithValue("@AllWords", allWords.ToArray());

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string itemValue = reader.IsDBNull(0)
                                    ? string.Empty
                                    : reader.GetString(0).Trim();

                                string topicValue = reader.IsDBNull(1)
                                    ? string.Empty
                                    : reader.GetString(1).Trim();

                                if (!string.IsNullOrEmpty(itemValue))
                                {
                                    matchedBeliefs.Add(itemValue);
                                }

                                if (!string.IsNullOrEmpty(topicValue))
                                {
                                    matchedTopics.Add(topicValue);
                                }
                            }
                        }
                    }
                }

                Learned_and_Believed_Items.AddRange(matchedBeliefs);
                belief_item.AddRange(matchedBeliefs);

                // Track any noun object terms that did not match any returned BeliefTopic
                foreach (string term in cleanedTerms)
                {
                    bool found = matchedTopics.Any(t => t.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                        || matchedBeliefs.Any(b => b.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);

                    if (!found)
                    {
                        Unknown_Belief_Pending_Items.Add(term);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BeliefProcessing DB ERROR] {ex.Message}");
            }
        }
    }
}