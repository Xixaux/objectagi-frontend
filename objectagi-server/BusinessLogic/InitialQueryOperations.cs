using FrontEndObjectAGI.Server.BusinessLogic;
using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server
{
    public class InitialQueryOperations
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor (so your existing "new InitialQueryOperations()" calls continue to work)
        public InitialQueryOperations()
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
        public InitialQueryOperations(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void IUQ()
        {
            // Store cleaned input
            EnvironmentPipeline.InitialInput = EnvironmentPipeline.InitialInput?.Trim() ?? string.Empty;

            // Early exit for empty/whitespace-only input
            if (string.IsNullOrWhiteSpace(EnvironmentPipeline.InitialInput))
            {
                EnvironmentPipeline.FinalOutput = "No input provided.";
                return;
            }

            // ────────────────────────────────────────────────────────────────
            // Tokenization: split on whitespace (spaces, tabs, newlines)
            // ────────────────────────────────────────────────────────────────
            string[] words = EnvironmentPipeline.InitialInput.Split(
                new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries
            );

            // ────────────────────────────────────────────────────────────────
            // Normalize: detach trailing . ! ? from EVERY token
            // ────────────────────────────────────────────────────────────────
            var normalizedTokens = new List<string>();

            foreach (string token in words)
            {
                if (string.IsNullOrWhiteSpace(token)) continue;

                string current = token.TrimEnd();

                // Collect all trailing punctuation
                string trailingPunct = "";
                while (current.Length > 0 && ".!?".Contains(current[^1]))
                {
                    trailingPunct = current[^1] + trailingPunct;
                    current = current[..^1].TrimEnd();
                }

                // Add the cleaned word part only once
                if (!string.IsNullOrWhiteSpace(current))
                {
                    normalizedTokens.Add(current);
                }

                // Add each punctuation mark as separate token
                foreach (char p in trailingPunct)
                {
                    normalizedTokens.Add(p.ToString());
                }
            }

            // ────────────────────────────────────────────────────────────────
            // Reset all runtime state
            // ────────────────────────────────────────────────────────────────
            Declarations.runtime_user_query.Clear();
            Declarations.runtime_query_core_words.Clear();
            Declarations.runtime_query_noncore_words.Clear();
            Declarations.runtime_query_part_of_speech.Clear();
            Declarations.runtime_query_action_objects.Clear();
            Declarations.runtime_query_noun_objects.Clear();
            Declarations.runtime_query_descriptor_objects.Clear();
            Declarations.runtime_query_undefined_objects.Clear();
            Declarations.runtime_word_classification_report.Clear();

            // Populate main token list
            foreach (string tok in normalizedTokens)
            {
                Declarations.runtime_user_query.Add(tok);
            }

            // Concatenated string version
            Declarations.runtime_user_query_as_string = Declarations.runtime_user_query.Count > 0
                ? string.Join(" ", Declarations.runtime_user_query)
                : string.Empty;

            // ────────────────────────────────────────────────────────────────
            // Early intent/type detection
            // ────────────────────────────────────────────────────────────────
            Declarations.query_is_question = false;
            Declarations.query_is_command = false;
            Declarations.query_is_statement = false;

            if (Declarations.runtime_user_query.Count > 0)
            {
                string firstWord = Declarations.runtime_user_query[0];
                var comparison = StringComparison.OrdinalIgnoreCase;

                if (Declarations.question_precursor_word_objects != null &&
                    Declarations.question_precursor_word_objects.Any(q => string.Equals(q, firstWord, comparison)))
                {
                    Declarations.query_is_question = true;
                }

                if (Declarations.command_word_objects != null &&
                    Declarations.command_word_objects.Any(c => string.Equals(c, firstWord, comparison)))
                {
                    Declarations.query_is_command = true;
                }

                Declarations.query_is_statement = !Declarations.query_is_question && !Declarations.query_is_command;
            }

            // ────────────────────────────────────────────────────────────────
            // Core vs Non-Core classification
            // ────────────────────────────────────────────────────────────────
            var coreWordSet = Declarations.core_words
                .Select(w => w.ToLowerInvariant())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (string word in Declarations.runtime_user_query)
            {
                if (word.Any(char.IsLetter))
                {
                    if (coreWordSet.Contains(word.ToLowerInvariant()))
                        Declarations.runtime_query_core_words.Add(word);
                    else
                        Declarations.runtime_query_noncore_words.Add(word);
                }
            }

            // ────────────────────────────────────────────────────────────────
            // Database lookup – Part-of-Speech tagging
            // ────────────────────────────────────────────────────────────────
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? throw new InvalidOperationException("CoreDictionaryConnection string is missing from configuration!");

            string selectQuery = "SELECT \"PartOfSpeech\" FROM engine.\"MasterDictionaryLibrary\" WHERE \"Word\" = @Word;";

            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(selectQuery, con))
                    {
                        var param = cmd.Parameters.Add("@Word", NpgsqlDbType.Text);

                        foreach (string word in Declarations.runtime_user_query)
                        {
                            param.Value = word;
                            object result = cmd.ExecuteScalar();
                            string pos = result?.ToString() ?? string.Empty;
                            Declarations.runtime_query_part_of_speech.Add(pos);
                        }
                    }
                }
            }
            catch (NpgsqlException)
            {
                // Graceful fallback - fill with empty POS
                for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
                    Declarations.runtime_query_part_of_speech.Add(string.Empty);
            }

            // ────────────────────────────────────────────────────────────────
            // POS-based semantic categorization
            // ────────────────────────────────────────────────────────────────
            for (int i = 0; i < Declarations.runtime_query_part_of_speech.Count; i++)
            {
                string pos = Declarations.runtime_query_part_of_speech[i];
                string word = Declarations.runtime_user_query[i];

                switch (pos)
                {
                    case "ActionWord":
                        Declarations.runtime_query_action_objects.Add(word);
                        break;
                    case "NounObject":
                        Declarations.runtime_query_noun_objects.Add(word);
                        break;
                    case "DescriptorWord":
                        Declarations.runtime_query_descriptor_objects.Add(word);
                        break;
                    default:
                        Declarations.runtime_query_undefined_objects.Add(word);
                        break;
                }
            }

            // ────────────────────────────────────────────────────────────────
            // Build human-readable classification report
            // ────────────────────────────────────────────────────────────────
			Declarations.runtime_query_word_count = Declarations.runtime_user_query.Count;

			for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
			{
				string word = Declarations.runtime_user_query[i];
				var categories = new List<string>(5);

				if (Declarations.runtime_query_core_words.Contains(word))       categories.Add("Core");
				if (Declarations.runtime_query_noncore_words.Contains(word))    categories.Add("NonCore");
				if (Declarations.runtime_query_action_objects.Contains(word))   categories.Add("Action");
				if (Declarations.runtime_query_noun_objects.Contains(word))     categories.Add("Noun");
				if (Declarations.runtime_query_descriptor_objects.Contains(word)) categories.Add("Descriptor");

				string categoryLine = categories.Count > 0 ? string.Join(", ", categories) : "None";
				string reportLine = $"[{i,2}] {word,-24} → {categoryLine}";
				Declarations.runtime_word_classification_report.Add(reportLine);
			}
        }
    }
}