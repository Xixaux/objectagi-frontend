using Npgsql;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// Static class responsible for analyzing word relationships around logical/structural operators
    /// and quantifier/scope words, and saving per-word annotations to the database.
    /// </summary>
    public static class QueryParsing_WordObjectRelationships
    {
        private static readonly IConfiguration _configuration;

        // Static constructor to setup dynamic configuration architecture smoothly
        static QueryParsing_WordObjectRelationships()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }

        // ────────────────────────────────────────────────────────────────
        // Existing public lists — kept for compatibility
        // ────────────────────────────────────────────────────────────────
        
        public static string NounDescriptor;
        public static string Noun;
        public static string Verb; // Separated from Noun to prevent variable overwriting conflicts
        
        public static List<string> or_comparison_operators = new();
        public static List<string> and_addition_operators = new();
        public static List<string> if_conditional_operator = new();
        public static List<string> if_output_operator = new();
        public static List<string> not_negated_targeted_operator = new();
        public static List<string> not_negated_subject_operator = new();
        public static List<string> is_definition_operator = new();
        public static List<string> else_exception_operator = new();

        public static List<string> preceding_or    = new();
        public static List<string> preceding_and   = new();
        public static List<string> preceding_not   = new();
        public static List<string> preceding_if    = new();
        public static List<string> preceding_then  = new();
        public static List<string> preceding_is    = new();
        public static List<string> preceding_else  = new();
        public static List<string> preceding_some       = new();
        public static List<string> preceding_none       = new();
        public static List<string> preceding_all        = new();
        public static List<string> preceding_every      = new();
        public static List<string> preceding_either     = new();
        public static List<string> preceding_nothing    = new();
        public static List<string> preceding_something  = new();
        public static List<string> preceding_everything = new();
        public static List<string> preceding_about     = new();
        public static List<string> preceding_after     = new();
        public static List<string> preceding_also      = new();
        public static List<string> preceding_although  = new();
        public static List<string> preceding_am        = new();
        public static List<string> preceding_an        = new();
        public static List<string> preceding_any       = new();
        public static List<string> preceding_anything  = new();
        public static List<string> preceding_are       = new();
        public static List<string> preceding_as        = new();
        public static List<string> preceding_at        = new();
        public static List<string> preceding_back      = new();
        public static List<string> preceding_be        = new();
        public static List<string> preceding_because   = new();
        public static List<string> preceding_become    = new();
        public static List<string> preceding_both      = new();
        public static List<string> preceding_but       = new();
        public static List<string> preceding_by        = new();
        public static List<string> preceding_can       = new();
        public static List<string> preceding_come      = new();
        public static List<string> preceding_could     = new();
        public static List<string> preceding_did       = new();
        public static List<string> preceding_do        = new();
        public static List<string> preceding_does      = new();
        public static List<string> preceding_doing     = new();
        public static List<string> preceding_done      = new();
        public static List<string> preceding_even      = new();
        public static List<string> preceding_for       = new();
        public static List<string> preceding_forever   = new();
        public static List<string> preceding_from      = new();
        public static List<string> preceding_get       = new();
        public static List<string> preceding_go        = new();
        public static List<string> preceding_has       = new();
        public static List<string> preceding_have      = new();
        public static List<string> preceding_he        = new();
        public static List<string> preceding_here      = new();
        public static List<string> preceding_how       = new();
        public static List<string> preceding_i         = new();
        public static List<string> preceding_in        = new();
        public static List<string> preceding_into      = new();
        public static List<string> preceding_it        = new();
        public static List<string> preceding_its       = new();
        public static List<string> preceding_just      = new();
        public static List<string> preceding_make      = new();
        public static List<string> preceding_me        = new();
        public static List<string> preceding_neither   = new();
        public static List<string> preceding_never     = new();
        public static List<string> preceding_of        = new();
        public static List<string> preceding_on        = new();
        public static List<string> preceding_only      = new();
        public static List<string> preceding_other     = new();
        public static List<string> preceding_otherwise = new();
        public static List<string> preceding_our       = new();
        public static List<string> preceding_out       = new();
        public static List<string> preceding_over      = new();
        public static List<string> preceding_same      = new();
        public static List<string> preceding_self      = new();
        public static List<string> preceding_she       = new();
        public static List<string> preceding_should    = new();
        public static List<string> preceding_similar   = new();
        public static List<string> preceding_so        = new();
        public static List<string> preceding_than      = new();
        public static List<string> preceding_that      = new();
        public static List<string> preceding_the       = new();
        public static List<string> preceding_their     = new();
        public static List<string> preceding_them      = new();
        public static List<string> preceding_there     = new();
        public static List<string> preceding_therefore = new();
        public static List<string> preceding_these     = new();
        public static List<string> preceding_they      = new();
        public static List<string> preceding_this      = new();
        public static List<string> preceding_those     = new();
        public static List<string> preceding_though    = new();
        public static List<string> preceding_to        = new();
        public static List<string> preceding_under     = new();
        public static List<string> preceding_us        = new();
        public static List<string> preceding_was       = new();
        public static List<string> preceding_way       = new();
        public static List<string> preceding_we        = new();
        public static List<string> preceding_what      = new();
        public static List<string> preceding_when      = new();
        public static List<string> preceding_where     = new();
        public static List<string> preceding_which     = new();
        public static List<string> preceding_while     = new();
        public static List<string> preceding_who       = new();
        public static List<string> preceding_why       = new();
        public static List<string> preceding_will      = new();
        public static List<string> preceding_with      = new();
        public static List<string> preceding_would     = new();
        public static List<string> preceding_you       = new();
        public static List<string> preceding_your      = new();

        // ─── New quantifier / scope lists ─────────────────────────────────────
        public static List<string> some_quantifier_words       = new();
        public static List<string> none_quantifier_words       = new();
        public static List<string> all_quantifier_words        = new();
        public static List<string> every_quantifier_words      = new();
        public static List<string> either_quantifier_words     = new();
        public static List<string> nothing_quantifier_words    = new();
        public static List<string> something_quantifier_words  = new();
        public static List<string> everything_quantifier_words = new();

        // ────────────────────────────────────────────────────────────────
        // Configuration for all operators & quantifiers
        // ────────────────────────────────────────────────────────────────
        private static readonly IReadOnlyList<OperatorConfig> OperatorConfigs = new List<OperatorConfig>
        {
            // ─── Original logical operators ───
            new(
                Trigger: "or",
                Role: "comparison",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => or_comparison_operators,
                PrecedingList: () => preceding_or
            ),
            new(
                Trigger: "and",
                Role: "addition",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => and_addition_operators,
                PrecedingList: () => preceding_and
            ),
            new(
                Trigger: "not",
                Role: "negation",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: false,
                AfterGroupAsMain: true,
                MainList: () => not_negated_targeted_operator,
                PrecedingList: () => preceding_not,
                BeforeExtraList: () => not_negated_subject_operator
            ),
            new(
                Trigger: "if",
                Role: "condition",
                Preceding: true,
                After: false,
                BeforeGroupAsMain: false,
                AfterGroupAsMain: true,
                MainList: () => if_conditional_operator,
                PrecedingList: () => preceding_if
            ),
            new(
                Trigger: "then",
                Role: "consequence",
                Preceding: true,
                After: false,
                BeforeGroupAsMain: false,
                AfterGroupAsMain: true,
                MainList: () => if_output_operator,
                PrecedingList: () => preceding_then
            ),
            new(
                Trigger: "is",
                Role: "definition",
                Preceding: true,
                After: false,
                BeforeGroupAsMain: false,
                AfterGroupAsMain: true,
                MainList: () => is_definition_operator,
                PrecedingList: () => preceding_is
            ),
            new(
                Trigger: "else",
                Role: "fallback",
                Preceding: true,
                After: false,
                BeforeGroupAsMain: false,
                AfterGroupAsMain: true,
                MainList: () => else_exception_operator,
                PrecedingList: () => preceding_else
            ),

            // ─── New quantifiers / scope words ───
            new(
                Trigger: "some",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => some_quantifier_words,
                PrecedingList: () => preceding_some
            ),
            new(
                Trigger: "none",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => none_quantifier_words,
                PrecedingList: () => preceding_none
            ),
            new(
                Trigger: "all",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => all_quantifier_words,
                PrecedingList: () => preceding_all
            ),
            new(
                Trigger: "every",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => every_quantifier_words,
                PrecedingList: () => preceding_every
            ),
            new(
                Trigger: "either",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => either_quantifier_words,
                PrecedingList: () => preceding_either
            ),
            new(
                Trigger: "nothing",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => nothing_quantifier_words,
                PrecedingList: () => preceding_nothing
            ),
            new(
                Trigger: "something",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => something_quantifier_words,
                PrecedingList: () => preceding_something
            ),
            new(
                Trigger: "everything",
                Role: "quantifier",
                Preceding: true,
                After: true,
                BeforeGroupAsMain: true,
                AfterGroupAsMain: true,
                MainList: () => everything_quantifier_words,
                PrecedingList: () => preceding_everything
            ),
        };

        private record OperatorConfig(
            string Trigger,
            string Role,
            bool Preceding,
            bool After,
            bool BeforeGroupAsMain,
            bool AfterGroupAsMain,
            Func<List<string>> MainList,
            Func<List<string>> PrecedingList,
            Func<List<string>>? BeforeExtraList = null,
            Func<List<string>>? AfterExtraList = null
        );

        // ────────────────────────────────────────────────────────────────
        // Debug helper (unchanged)
        // ────────────────────────────────────────────────────────────────
        public static void AnalyzeWordNeighbors()
        {
            Declarations.runtime_word_position_relationships ??= new List<string>();
            Declarations.runtime_word_position_relationships.Clear();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                Declarations.runtime_word_position_relationships.Add("No words in runtime_user_query.");
                return;
            }

            Declarations.runtime_word_position_relationships.Add(
                $"Analyzing neighbors in query ({Declarations.runtime_user_query.Count} words):"
            );
            Declarations.runtime_word_position_relationships.Add("───────────────────────────────────────────────");

            for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
            {
                string current = Declarations.runtime_user_query[i];
                string before = i > 0 ? Declarations.runtime_user_query[i - 1] : "(start)";
                string after  = i < Declarations.runtime_user_query.Count - 1 ? Declarations.runtime_user_query[i + 1] : "(end)";

                Declarations.runtime_word_position_relationships.Add($"[{i,2}] '{current}'  ← '{before}'  → '{after}'");
            }

            Declarations.runtime_word_position_relationships.Add("───────────────────────────────────────────────");
        }

        // ────────────────────────────────────────────────────────────────
        // Unchanged helper
        // ────────────────────────────────────────────────────────────────
        private static bool TryGetMatchingSubjectAt(int startIndex, out List<string>? matchedGroup)
        {
            matchedGroup = null;
            var groups = Declarations.subject_of_sentence;

            if (groups == null || groups.Count == 0) return false;

            foreach (var group in groups)
            {
                if (group == null || group.Count == 0) continue;

                int requiredEnd = startIndex + group.Count;
                if (requiredEnd > Declarations.runtime_user_query.Count) continue;

                bool matches = true;
                for (int k = 0; k < group.Count; k++)
                {
                    if (!string.Equals(Declarations.runtime_user_query[startIndex + k], group[k], StringComparison.OrdinalIgnoreCase))
                    {
                        matches = false;
                        break;
                    }
                }

                if (matches)
                {
                    matchedGroup = new List<string>(group);
                    return true;
                }
            }

            return false;
        }

        // ────────────────────────────────────────────────────────────────
        // FIXED: Only objects, no operator words inserted
        // ────────────────────────────────────────────────────────────────
        public static void CollectWordsAroundLogicalOperators()
        {
            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
                return;

            // Clear all lists
            or_comparison_operators.Clear();
            and_addition_operators.Clear();
            if_conditional_operator.Clear();
            if_output_operator.Clear();
            not_negated_targeted_operator.Clear();
            not_negated_subject_operator.Clear();
            is_definition_operator.Clear();
            else_exception_operator.Clear();

            preceding_or.Clear();
            preceding_and.Clear();
            preceding_not.Clear();
            preceding_if.Clear();
            preceding_then.Clear();
            preceding_is.Clear();
            preceding_else.Clear();

            some_quantifier_words.Clear();
            none_quantifier_words.Clear();
            all_quantifier_words.Clear();
            every_quantifier_words.Clear();
            either_quantifier_words.Clear();
            nothing_quantifier_words.Clear();
            something_quantifier_words.Clear();
            everything_quantifier_words.Clear();

            preceding_some.Clear();
            preceding_none.Clear();
            preceding_all.Clear();
            preceding_every.Clear();
            preceding_either.Clear();
            preceding_nothing.Clear();
            preceding_something.Clear();
            preceding_everything.Clear();

            var query = Declarations.runtime_user_query;

            for (int i = 0; i < query.Count; i++)
            {
                string word = query[i];

                foreach (var cfg in OperatorConfigs)
                {
                    if (!string.Equals(word, cfg.Trigger, StringComparison.OrdinalIgnoreCase))
                        continue;

                    // ─── SIMPLE LOGIC FOR "or" ONLY ───────────────────────
                    if (string.Equals(cfg.Trigger, "or", StringComparison.OrdinalIgnoreCase))
                    {
                        string before = i > 0 ? query[i - 1] : "";
                        string after  = i < query.Count - 1 ? query[i + 1] : "";

                        if (!string.IsNullOrEmpty(before))
                            preceding_or.Add(before);

                        // Only add the actual objects, never the word "or"
                        if (!string.IsNullOrEmpty(before))
                            or_comparison_operators.Add(before);
                        if (!string.IsNullOrEmpty(after))
                            or_comparison_operators.Add(after);

                        continue; 
                    }

                    // ─── Original logic for all other operators ───────────
                    if (cfg.Preceding && i > 0)
                    {
                        string prev = query[i - 1];
                        cfg.PrecedingList().Add(prev);
                        cfg.MainList().Add(prev);

                        if (cfg.BeforeGroupAsMain)
                        {
                            int start = i - 1;
                            if (TryGetMatchingSubjectAt(start, out var group) && group != null)
                            {
                                cfg.MainList().AddRange(group);
                                cfg.BeforeExtraList?.Invoke().AddRange(group);
                            }
                        }
                    }

                    if (cfg.After && i < query.Count - 1)
                    {
                        string next = query[i + 1];
                        cfg.MainList().Add(next);

                        if (cfg.AfterGroupAsMain)
                        {
                            if (TryGetMatchingSubjectAt(i + 1, out var group) && group != null)
                            {
                                cfg.MainList().AddRange(group);
                                cfg.AfterExtraList?.Invoke().AddRange(group);
                            }
                        }
                    }
                }
            }
        }

        // ────────────────────────────────────────────────────────────────
        // Save method — still using only original columns
        // ────────────────────────────────────────────────────────────────
        public static void SaveOperatorDescriptorsToMemoryCategoryAllocation()
        {
            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
                return;

            string fullQuery = string.Join(" ", Declarations.runtime_user_query);

            // Dynamically query your configuration hierarchy, fallback smoothly to local string
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            // Updated to engine schema and added double quotes for PascalCase compatibility
            string sql = @"
                INSERT INTO engine.""MemoryCategoryAllocation"" (
                    ""TargetWordObjectName"",
                    ""FullUserQuery"",
                    ""OrDescriptor"",
                    ""AndDescriptor"",
                    ""IfDescriptor"",
                    ""ThenDescriptor"",
                    ""IsDescriptor"",
                    ""ElseDescriptor"",
                    ""SystemDateTime""
                ) VALUES (
                    @TargetWordObjectName,
                    @FullUserQuery,
                    @OrDescriptor,
                    @AndDescriptor,
                    @IfDescriptor,
                    @ThenDescriptor,
                    @IsDescriptor,
                    @ElseDescriptor,
                    NOW()
                )";

            // Fast lookup sets (only original ones for now)
            var orSet   = new HashSet<string>(or_comparison_operators,   StringComparer.OrdinalIgnoreCase);
            var andSet  = new HashSet<string>(and_addition_operators,    StringComparer.OrdinalIgnoreCase);
            var ifSet   = new HashSet<string>(if_conditional_operator,   StringComparer.OrdinalIgnoreCase);
            var thenSet = new HashSet<string>(if_output_operator,        StringComparer.OrdinalIgnoreCase);
            var isSet   = new HashSet<string>(is_definition_operator,    StringComparer.OrdinalIgnoreCase);
            var elseSet = new HashSet<string>(else_exception_operator,   StringComparer.OrdinalIgnoreCase);

            foreach (string word in Declarations.runtime_user_query)
            {
                string trimmed = word.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                using var cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@TargetWordObjectName", trimmed);
                cmd.Parameters.AddWithValue("@FullUserQuery", fullQuery);
                cmd.Parameters.AddWithValue("@OrDescriptor",   orSet.Contains(trimmed) ? trimmed : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AndDescriptor",  andSet.Contains(trimmed) ? trimmed : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IfDescriptor",   ifSet.Contains(trimmed) ? trimmed : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ThenDescriptor", thenSet.Contains(trimmed) ? trimmed : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IsDescriptor",   isSet.Contains(trimmed) ? trimmed : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ElseDescriptor", elseSet.Contains(trimmed) ? trimmed : (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        // TODO: Move this file to the right location
        // TODO: Locate the right file to fill the variables with. It should be the file that identifies noun, descriptor, and action words
        public static void NounDescriptorDetection() // i.e. an "adjective"
        {
            NounDescriptor = "stationary";
        }

        public static void NounDetection() // i.e. an "noun"
        {
            Noun = "object";
        }

        public static void VerbDetection() // i.e. a "verb"
        {
            Verb = "move"; // Populates the dedicated Verb variable safely
        }




    }
}