using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

	/// <summary>
	/// Evaluates database-driven sequence patterns to classify natural language inputs into specific structural categories:
	/// - Grammatical & Definitions: Identifies object naming and categorization (e.g., "this is a [noun]").
	/// - Attributes & States: Maps subjects to property assignments (e.g., "[noun] is [speed]", "is the cat [X]").
	/// - Conditionals & Mutually Exclusive Logic: Assesses conditional constraints and relationship rules.
	/// - Contradictions: Detects direct binary oppositions or conflicting states (e.g., "fast and slow").
	/// </summary>
	/// 

    // ────────────────────────────────────────────────────────────────
    // Variable & Category Registry
    // ────────────────────────────────────────────────────────────────
    public static class VariableRegistry
    {
        public static Dictionary<string, HashSet<string>> PhraseToCategories { get; set; } 
            = new(StringComparer.OrdinalIgnoreCase);

        private static readonly char[] TrimChars = new[] { ',', '.', '?', '!', ';', ':', '"', '\'' };

        public static void LoadVocabularyFromDatabase(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) return;

            var newMap = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            const string sql = @"
                SELECT ""CategoryName"", ""Phrase"" 
                FROM engine.""VariableVocabulary"" 
                WHERE ""IsActive"" = TRUE";

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();

                using var command = new NpgsqlCommand(sql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string category = reader.GetString(0).Trim();
                    string phrase = reader.GetString(1).Trim().Trim(TrimChars);

                    if (!newMap.TryGetValue(phrase, out var categorySet))
                    {
                        categorySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        newMap[phrase] = categorySet;
                    }
                    categorySet.Add(category);
                }

                PhraseToCategories = newMap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VariableRegistry] Vocabulary load notice: {ex.Message}");
            }
        }

        public static bool IsWordInVariable(string phrase, string targetCategory)
        {
            if (string.IsNullOrWhiteSpace(phrase) || string.IsNullOrWhiteSpace(targetCategory))
                return false;

            string cleanPhrase = phrase.Trim().Trim(TrimChars);
            string cleanTarget = targetCategory.Trim();

            return PhraseToCategories.TryGetValue(cleanPhrase, out var categories) 
                   && categories.Contains(cleanTarget);
        }
    }

    // ────────────────────────────────────────────────────────────────
    // InferenceRules Class - Logical Pattern Scanner & Basic Reasoner
    // ────────────────────────────────────────────────────────────────
    public class InferenceRules
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        private static readonly char[] TrimChars = new[] { ',', '.', '?', '!', ';', ':', '"', '\'' };

        public InferenceRules()
        {
            try
            {
                var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

                _configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables()
                    .Build();

                _connectionString = ResolveConnectionString();
            }
            catch
            {
                _connectionString = string.Empty;
            }
        }

        public InferenceRules(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = ResolveConnectionString();
        }

        private string ResolveConnectionString()
        {
            if (_configuration == null) return string.Empty;

            return _configuration.GetConnectionString("object_agi_local")
                ?? _configuration.GetConnectionString("DefaultConnection")
                ?? _configuration.GetConnectionString("ObjectAGI")
                ?? _configuration["ConnectionStrings:object_agi_local"]
                ?? string.Empty;
        }

        // Global Static State
        public static List<string> logic_premise = new();
        public static List<string> logic_statement = new();
        public static List<string> logic_rule = new();
        public static List<string> logic_conclusion = new();
        public static List<string> existing_logic_items = new();

        public static List<int> contradiction_indexes = new();
        public static string selected_value = null;
        public static string logic_rule_one = null;

        public static List<RegisteredObjectPair> LatestRegisteredObjects = new();
        public static List<SequencePatternRule> LoadedSequencePatterns = new();

        public record RegisteredObjectPair(int RegisteredObjectID, int InQueryID, string RegisteredObjectName);

        public class PatternToken
        {
            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("value")]
            public string Value { get; set; }

            [JsonPropertyName("max_words")]
            public int MaxWords { get; set; } = 3;
        }

        public class SequencePatternRule
        {
            public int PatternID { get; set; }
            public string PatternName { get; set; }
            public List<PatternToken> PatternTokens { get; set; }
            public string LogicRuleResult { get; set; }
            public string FirstLiteral { get; set; }
        }

        public class PatternMatchResult
        {
            public SequencePatternRule MatchedRule { get; set; }
            public int StartIndex { get; set; }
            public int EndIndex { get; set; }
            public Dictionary<string, string> CapturedVariables { get; set; } = new();
        }

        public void CognitiveGeneralLogic(List<string> runtimeUserQuery = null)
        {
            contradiction_indexes.Clear();
            selected_value = null;

            var query = runtimeUserQuery ?? Declarations.runtime_user_query;

            if (query == null || query.Count < 3) return;

            for (int i = 0; i <= query.Count - 3; i++)
            {
                string first = (query[i] ?? "").Trim().Trim(TrimChars).ToLower();
                string middle = (query[i + 1] ?? "").Trim().Trim(TrimChars).ToLower();
                string last = (query[i + 2] ?? "").Trim().Trim(TrimChars).ToLower();

                if (middle == "is" && IsContradiction(first, last))
                {
                    contradiction_indexes.Add(i);
                    contradiction_indexes.Add(i + 1);
                    contradiction_indexes.Add(i + 2);
                }
            }

            if (Declarations.runtime_query_noncore_words != null && 
                Declarations.runtime_query_noncore_words.Count >= 2)
            {
                string firstNonCore = Declarations.runtime_query_noncore_words[0].Trim().Trim(TrimChars);
                string secondNonCore = Declarations.runtime_query_noncore_words[1].Trim().Trim(TrimChars);

                if (!string.Equals(firstNonCore, secondNonCore, StringComparison.OrdinalIgnoreCase))
                {
                    int indexOfNot = query.FindIndex(w => string.Equals((w ?? "").Trim().Trim(TrimChars), "not", StringComparison.OrdinalIgnoreCase));

                    if (indexOfNot >= 0 && indexOfNot + 1 < query.Count)
                    {
                        string wordAfterNot = query[indexOfNot + 1].Trim().Trim(TrimChars);

                        if (string.Equals(firstNonCore, wordAfterNot, StringComparison.OrdinalIgnoreCase))
                        {
                            selected_value = secondNonCore;
                        }
                        else if (string.Equals(secondNonCore, wordAfterNot, StringComparison.OrdinalIgnoreCase))
                        {
                            selected_value = firstNonCore;
                        }
                    }
                }
            }
        }

        private bool IsContradiction(string a, string b)
        {
            return BinaryOpposites.Pairs.Any(pair =>
                (string.Equals(pair.Thesis, a, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(pair.Antithesis, b, StringComparison.OrdinalIgnoreCase)) ||
                (string.Equals(pair.Antithesis, a, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(pair.Thesis, b, StringComparison.OrdinalIgnoreCase))
            );
        }

        public void LoadSequencePatternsFromDatabase(List<string> queryTokens = null)
        {
            LoadedSequencePatterns.Clear();

            if (string.IsNullOrWhiteSpace(_connectionString)) return;

            VariableRegistry.LoadVocabularyFromDatabase(_connectionString);

            string selectSql;
            var distinctWords = new List<string>();

            if (queryTokens != null && queryTokens.Count > 0)
            {
                distinctWords = queryTokens
                    .Select(t => (t ?? "").Trim().Trim(TrimChars).ToLowerInvariant())
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .ToList();

                selectSql = @"
                    SELECT ""PatternID"", ""PatternName"", ""PatternTokens""::text, ""LogicRuleResult"", ""FirstLiteral""
                    FROM engine.""SequencePatterns""
                    WHERE ""IsActive"" = TRUE 
                      AND (""FirstLiteral"" IS NULL OR LOWER(""FirstLiteral"") = ANY(@QueryWords))
                    ORDER BY ""PatternID"" ASC";
            }
            else
            {
                selectSql = @"
                    SELECT ""PatternID"", ""PatternName"", ""PatternTokens""::text, ""LogicRuleResult"", ""FirstLiteral""
                    FROM engine.""SequencePatterns""
                    WHERE ""IsActive"" = TRUE
                    ORDER BY ""PatternID"" ASC";
            }

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                connection.Open();
                using var command = new NpgsqlCommand(selectSql, connection);

                if (distinctWords.Count > 0)
                {
                    command.Parameters.AddWithValue("@QueryWords", distinctWords);
                }

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int patternId = reader.GetInt32(0);
                    string name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                    string tokensJson = reader.IsDBNull(2) ? "[]" : reader.GetString(2);
                    string ruleResult = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                    string firstLiteral = reader.IsDBNull(4) ? null : reader.GetString(4);

                    var tokens = JsonSerializer.Deserialize<List<PatternToken>>(tokensJson) 
                                ?? new List<PatternToken>();

                    LoadedSequencePatterns.Add(new SequencePatternRule
                    {
                        PatternID = patternId,
                        PatternName = name,
                        PatternTokens = tokens,
                        LogicRuleResult = ruleResult,
                        FirstLiteral = firstLiteral
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[InferenceRules] SequencePatterns load notice: {ex.Message}");
            }
        }

        public List<PatternMatchResult> EvaluateDatabaseSequencePatterns(List<string> customQuery = null)
        {
            var rawQuery = customQuery ?? Declarations.runtime_user_query;
            var matchedResults = new List<PatternMatchResult>();

            if (rawQuery == null || rawQuery.Count == 0) return matchedResults;

            // Sanitize query tokens
            var query = rawQuery.Select(t => (t ?? "").Trim().Trim(TrimChars)).Where(t => !string.IsNullOrEmpty(t)).ToList();

            if (query.Count == 0) return matchedResults;

            // Load patterns dynamically optimized for incoming query tokens
            LoadSequencePatternsFromDatabase(query);

            foreach (var pattern in LoadedSequencePatterns)
            {
                if (pattern.PatternTokens == null || pattern.PatternTokens.Count == 0)
                    continue;

                for (int startIndex = 0; startIndex < query.Count; startIndex++)
                {
                    var capturedVars = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    
                    int matchEndIndex = MatchPatternTokensRecursive(query, startIndex, pattern.PatternTokens, 0, capturedVars);

                    if (matchEndIndex != -1)
                    {
                        matchedResults.Add(new PatternMatchResult
                        {
                            MatchedRule = pattern,
                            StartIndex = startIndex,
                            EndIndex = matchEndIndex,
                            CapturedVariables = capturedVars
                        });

                        if (!string.IsNullOrEmpty(pattern.LogicRuleResult))
                        {
                            logic_rule_one = pattern.LogicRuleResult;
                        }
                    }
                }
            }

            return matchedResults;
        }

        private int MatchPatternTokensRecursive(
            List<string> queryTokens,
            int wordIndex,
            List<PatternToken> patternTokens,
            int tokenIndex,
            Dictionary<string, string> capturedVars)
        {
            if (tokenIndex >= patternTokens.Count) return wordIndex - 1;
            if (wordIndex >= queryTokens.Count) return -1;

            var currentToken = patternTokens[tokenIndex];

            if (string.Equals(currentToken.Type, "literal", StringComparison.OrdinalIgnoreCase))
            {
                string cleanQueryWord = queryTokens[wordIndex];
                string cleanLiteralValue = (currentToken.Value ?? "").Trim().Trim(TrimChars);

                if (string.Equals(cleanQueryWord, cleanLiteralValue, StringComparison.OrdinalIgnoreCase))
                {
                    return MatchPatternTokensRecursive(queryTokens, wordIndex + 1, patternTokens, tokenIndex + 1, capturedVars);
                }
                return -1;
            }

            if (string.Equals(currentToken.Type, "variable", StringComparison.OrdinalIgnoreCase))
            {
                int maxWords = currentToken.MaxWords > 0 ? currentToken.MaxWords : 3;
                int maxSpanToTry = Math.Min(maxWords, queryTokens.Count - wordIndex);

                for (int span = 1; span <= maxSpanToTry; span++)
                {
                    string candidatePhrase = string.Join(" ", queryTokens.Skip(wordIndex).Take(span));

                    // Check vocabulary table match or treat as wild match if registry is unpopulated
                    bool isMatch = VariableRegistry.IsWordInVariable(candidatePhrase, currentToken.Value)
                                   || VariableRegistry.PhraseToCategories.Count == 0;

                    if (isMatch)
                    {
                        if (capturedVars.TryGetValue(currentToken.Value, out string existingCapture))
                        {
                            if (!string.Equals(existingCapture, candidatePhrase, StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }
                        }

                        capturedVars[currentToken.Value] = candidatePhrase;

                        int resultEnd = MatchPatternTokensRecursive(queryTokens, wordIndex + span, patternTokens, tokenIndex + 1, capturedVars);
                        if (resultEnd != -1)
                        {
                            return resultEnd;
                        }

                        capturedVars.Remove(currentToken.Value);
                    }
                }
            }

            return -1;
        }

        public void LoadLatestRegisteredObjectsFromQueryOrder()
        {
            LatestRegisteredObjects.Clear();

            if (string.IsNullOrWhiteSpace(_connectionString)) return;

            const string fixedAIID = "c674b6e1-b846-4bba-824b-0b4df0cdec48";

            const string selectSql = @"
                SELECT ""RegisteredObjectID"", ""InQueryID"", ""RegisteredObjectName""
                FROM engine.""MemoryRegistry""
                WHERE ""AIID"" = @AIID
                ORDER BY ""RegisteredObjectID"" ASC";

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                connection.Open();
                using var command = new NpgsqlCommand(selectSql, connection);
                command.Parameters.AddWithValue("@AIID", fixedAIID);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int regId = reader.GetInt32(0);
                    int inQueryId = reader.IsDBNull(1) ? -1 : reader.GetInt32(1);
                    string name = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);

                    LatestRegisteredObjects.Add(new RegisteredObjectPair(regId, inQueryId, name));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[InferenceRules] MemoryRegistry load notice: {ex.Message}");
            }
        }

        public IReadOnlyList<RegisteredObjectPair> GetLatestRegisteredObjects()
        {
            LoadLatestRegisteredObjectsFromQueryOrder();
            return LatestRegisteredObjects.AsReadOnly();
        }

        public bool ApplyRule_IfXorYAndNotX_SameObject()
        {
            logic_rule_one = null;

            var rawQuery = Declarations.runtime_user_query;
            if (rawQuery == null || rawQuery.Count < 7)
            {
                return false;
            }

            var query = rawQuery.Select(w => (w ?? "").Trim().Trim(TrimChars).ToLowerInvariant()).ToList();

            for (int i = 0; i <= query.Count - 7; i++)
            {
                if (string.Equals(query[i], "if", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(query[i + 2], "or", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(query[i + 4], "and", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(query[i + 5], "not", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(query[i + 1], query[i + 6], StringComparison.OrdinalIgnoreCase))
                {
                    int tokenPos1 = i + 1;
                    int tokenPos2 = i + 6;

                    var objectX1 = LatestRegisteredObjects.FirstOrDefault(o => o.InQueryID == tokenPos1);
                    var objectX2 = LatestRegisteredObjects.FirstOrDefault(o => o.InQueryID == tokenPos2);

                    if (objectX1 != null && objectX2 != null && objectX1.InQueryID == objectX2.InQueryID && objectX1.InQueryID >= 0)
                    {
                        logic_rule_one = "Y";
                        return true;
                    }
                }
            }

            return false;
        }
    }
}