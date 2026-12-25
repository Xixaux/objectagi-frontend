using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

// (!) This class checks the database for previously learned text that matches
// the current user query, then compares those matches against ordered word
// patterns defined by question schema rules in PostgreSQL. When a matched
// learned item lines up with a rule's expected sequence of words, it grabs
// that rule's conclusion and saves it as the output answer so the rest of
// the pipeline can use it.

/*
 * Question as a lookup key (GetLearnedItem): It treats the incoming query
 * (Declarations.runtime_user_query_as_string) as a literal string to look up
 * in engine."LearnedItems". If a previously stored item matches it textually,
 * that matched string becomes candidate input for rule checking.
 *
 * Question schemas & rules as answer templates (QuestionSchemas, SchemaRules,
 * LearnedPositionRules): Instead of figuring out why an answer is true, the
 * code checks whether a candidate learned string matches a predefined fixed
 * word sequence (LearnedPos + SourceType = 'Fixed') tied to a rule (RuleID).
 *
 * Conclusion as pre-canned output (output_answer_variable /
 * core_logical_conclusion): When the learned string matches a rule's expected
 * sequence, it pulls the pre-stored Conclusion associated with that RuleID
 * and hands it over as the answer.
 */

/* TODO:
   * The class name and GetLearnedItem() point toward retrieving stored
     knowledge, while CoreStringMatching() quietly pivots into
     QuestionSchemas and SchemaRules and treats whatever came in as a
     question pattern with a conclusion attached—even though the input could
     just as easily be a statement, an answer, or something else entirely.

That mismatch between what the name promises and what the inner logic assumes
is real, and it makes complete sense that you want to trace the thread on your
own end. Ready whenever you want to pull up the next file.*/


// TODO: if Declarations.runtime_user_query_as_string (trimmed) matches
// WordObjectText in engine."LearnedItems", it pulls those rows into
// all_learned_items (then CoreStringMatching() checks if any match a Fixed
// rule sequence to grab a Conclusion). You need more filtering for it to
// discern what is "learned"


namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class LearnedItemRetrieval
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor (so your existing "new LearnedItemRetrieval()" calls continue to work)
        public LearnedItemRetrieval()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                // Support environment-specific settings (Production, Staging, etc.)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                // This is the critical line - allows AWS ECS environment variables / Secrets Manager to override
                .AddEnvironmentVariables();

            _configuration = builder.Build();
        }

        // Original constructor with IConfiguration (kept for DI compatibility)
        public LearnedItemRetrieval(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static List<string> all_learned_items = new List<string>();
        public static List<string> core_logical_conclusion = new List<string>();
        public static string output_answer_variable = "";

        public void GetLearnedItem()
        {
            all_learned_items.Clear();

            if (string.IsNullOrEmpty(Declarations.runtime_user_query_as_string)) return;

            string connectionString = _configuration.GetConnectionString("object_agi_local")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT ""WordObjectText""
                    FROM engine.""LearnedItems""
                    WHERE ""WordObjectText"" = @TargetQuery
                    ORDER BY ""MasterAIID"" ASC;";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TargetQuery", Declarations.runtime_user_query_as_string.Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fullString = reader.IsDBNull(0) ? null : reader.GetString(0)?.Trim();
                            if (!string.IsNullOrEmpty(fullString))
                            {
                                all_learned_items.Add(fullString);
                            }
                        }
                    }
                }
            }
        }

        public void CoreStringMatching()
        {
            output_answer_variable = "";
            core_logical_conclusion.Clear();

            if (all_learned_items.Count == 0) return;

            string connectionString = _configuration.GetConnectionString("object_agi_local")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                // FIX: Load SchemaIDs into a list first to close the reader and free the connection
                var schemaIds = new List<int>();
                string sqlSchemas = @"SELECT ""SchemaID"" FROM engine.""QuestionSchemas""";

                using (var cmd = new NpgsqlCommand(sqlSchemas, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        schemaIds.Add(reader.GetInt32(0));
                    }
                }

                foreach (var schemaId in schemaIds)
                {
                    // Connection is now free for this call
                    var rules = GetRulesForSchema(conn, schemaId);

                    foreach (var rule in rules)
                    {
                        // Connection is free for this call as well
                        var expectedList = BuildExpectedLearnedSequence(conn, rule.RuleID);
                        if (expectedList == null) continue;

                        string expectedFullString = string.Join(" ", expectedList);

                        if (all_learned_items.Any(item =>
                            string.Equals(item, expectedFullString, StringComparison.OrdinalIgnoreCase)))
                        {
                            output_answer_variable = rule.Conclusion;
                            core_logical_conclusion.Add(rule.Conclusion);
                            return;
                        }
                    }
                }
            }
        }

        private List<SchemaRule> GetRulesForSchema(NpgsqlConnection conn, int schemaId)
        {
            var rules = new List<SchemaRule>();
            string sql = @"
                SELECT ""RuleID"", ""Conclusion"", ""LearnedWordCount"" 
                FROM engine.""SchemaRules"" 
                WHERE ""SchemaID"" = @SchemaID 
                ORDER BY ""Priority"" DESC";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@SchemaID", schemaId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rules.Add(new SchemaRule
                        {
                            RuleID = reader.GetInt32(0),
                            Conclusion = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                            LearnedWordCount = reader.GetInt32(2)
                        });
                    }
                }
            }
            return rules;
        }

        private List<string> BuildExpectedLearnedSequence(NpgsqlConnection conn, int ruleId)
        {
            var expected = new List<string>();
            string sql = @"
                SELECT ""SourceValue"" 
                FROM engine.""LearnedPositionRules"" 
                WHERE ""RuleID"" = @RuleID AND ""SourceType"" = 'Fixed' 
                ORDER BY ""LearnedPos"" ASC";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@RuleID", ruleId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        expected.Add(reader.IsDBNull(0) ? string.Empty : reader.GetString(0));
                    }
                }
            }
            return expected.Count > 0 ? expected : null;
        }

        private class SchemaRule
        {
            public int RuleID { get; set; }
            public string Conclusion { get; set; }
            public int LearnedWordCount { get; set; }
        }
    }
}