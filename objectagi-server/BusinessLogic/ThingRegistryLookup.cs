using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /* TODO:
    CoreDefinitionLookup() : Queries "CoreDefinition" from engine."ThingRegistry" for every entry in DefinitionLookupResults where Found == true, writes it to result.CustomDefinition, and also copies it into CustomDefinition if the word is "eagle" or FoxDefinition if the word is "fox".

    InitializeUnderstandingTriggers(): Resets understanding_trigger_items to a hardcoded 4-word list: "saw", "the", "ice", "melt".

    QuestionResolutionObjects(): Copies memory_aware_words into existing_string_sequence and checks if it equals ["it", "is"] (SequenceEqual, case-sensitive). If so, it appends "what" to unidentified_question_objects and appends "it", "is", "what" to active_outstanding_question.
    */

    // Relies on a PostgreSQL database table "ThingRegistry" as its source of truth, Lookup Column: "ThingName"

    // This class is the basic memory lookup + word-level comprehension engine for the AGI.
    // It checks the user’s query against the system’s long-term memory (PostgreSQL database) to determine what the system already “knows”.

    public class ThingRegistryLookup
    {
        // Static helper to cleanly resolve connection string for static methods
        private static string GetConnectionString()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables() // Dynamic AWS overrides
                .Build();

            return config.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";
        }

        public static string active_understanding_sets;

        // Static properties for individual word definitions
        public static string CustomDefinition { get; set; } // used for eagle
        public static string FoxDefinition { get; set; }   // used for fox

        public static List<string> understanding_trigger_items = new List<string>();
        public static List<string> existing_string_sequence = new List<string>();
        public static List<object> unidentified_question_objects = new List<object>();
        public static List<object> active_outstanding_question = new List<object>();
        public static List<string> memory_aware_words = new List<string>();
        public static List<string> not_found_in_memory_words = new List<string>();
        public static List<WordDefinitionResult> DefinitionLookupResults { get; private set; } = new List<WordDefinitionResult>();

        public static void InitializeUnderstandingTriggers()
        {
            understanding_trigger_items.Clear();
            understanding_trigger_items.Add("saw");
            understanding_trigger_items.Add("the");
            understanding_trigger_items.Add("ice");
            understanding_trigger_items.Add("melt");
        }

        public static void QuestionResolutionObjects()
        {
            existing_string_sequence.Clear();
            existing_string_sequence.AddRange(memory_aware_words);

            var targetMatch = new List<string> { "it", "is" };

            if (existing_string_sequence.SequenceEqual(targetMatch))
            {
                unidentified_question_objects.Add("what");
                active_outstanding_question.Add("it");
                active_outstanding_question.Add("is");
                active_outstanding_question.Add("what");
            }
        }

        public static void CoreDefinitionLookup()
        {
            string connectionString = GetConnectionString();

            string sql = @"
                SELECT ""CoreDefinition"" 
                FROM engine.""ThingRegistry"" 
                WHERE ""ThingName"" = @ThingName";

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();

                foreach (var result in DefinitionLookupResults.Where(r => r.Found))
                {
                    using var command = new NpgsqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@ThingName", result.Word);

                    var dbValue = command.ExecuteScalar();
                    if (dbValue != null && dbValue != DBNull.Value)
                    {
                        result.CustomDefinition = dbValue.ToString();

                        // Capture eagle definition
                        if (result.Word.Equals("eagle", StringComparison.OrdinalIgnoreCase))
                        {
                            CustomDefinition = result.CustomDefinition;
                        }

                        // Capture fox definition
                        if (result.Word.Equals("fox", StringComparison.OrdinalIgnoreCase))
                        {
                            
                            FoxDefinition = result.CustomDefinition;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LOOKUP ERROR] {ex.Message}");
            }
        }

        public static void ProcessComprehension()
        {
            DefinitionLookupResults.Clear();
            memory_aware_words.Clear();
            not_found_in_memory_words.Clear();

            if (Declarations.runtime_user_query == null) return;

            string connectionString = GetConnectionString();

            string sql = @"
                SELECT ""ThingRegistryID"" 
                FROM engine.""ThingRegistry"" 
                WHERE ""ThingName"" = @ThingName";

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();

                foreach (string word in Declarations.runtime_user_query)
                {
                    using var command = new NpgsqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@ThingName", word);
                    var result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        memory_aware_words.Add(word);
                        DefinitionLookupResults.Add(new WordDefinitionResult { Word = word, Found = true });
                    }
                    else
                    {
                        not_found_in_memory_words.Add(word);
                        DefinitionLookupResults.Add(new WordDefinitionResult { Word = word, Found = false });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] {ex.Message}");
            }
        }

        public class WordDefinitionResult
        {
            public string Word { get; set; }
            public string CustomDefinition { get; set; }
            public bool Found { get; set; }
        }
    }
}