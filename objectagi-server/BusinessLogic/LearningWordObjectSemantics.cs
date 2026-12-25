using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class LearningWordObjectSemantics
    {

        // TODO: Validate input integrity, truth/consistency, and prompt/instruction safety before inserting into LearnedItems.

        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor for seamless local/production environment splitting
        public LearningWordObjectSemantics()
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
        public LearningWordObjectSemantics(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static Dictionary<string, string> AcquiredIsARelationship = new Dictionary<string, string>();

        public void LearnedObjectDefinitions()
        {
            // Validation: Check the single string instead of the list
            if (string.IsNullOrWhiteSpace(Declarations.runtime_user_query_as_string))
            {
                return;
            }

            // This single value is used for BOTH columns in the single row
            int incrementValue = eUniverseProgression.nextIncrement;

            // Updated with engine schema and double quotes for PascalCase
            string insertSql = @"
                INSERT INTO engine.""LearnedItems"" (
                    ""LearnSequenceID"",
                    ""DefinitionObjectID"",
                    ""WordObjectText"",
                    ""Type"",
                    ""eUniverseIncrementLearned"",
                    ""SystemDateTime""
                ) VALUES (
                    @LearnSequenceID,
                    @DefinitionObjectID,
                    @WordObjectText,
                    @Type,
                    @eUniverseIncrementLearned,
                    @SystemDateTime
                )";

            // Dynamically query your configuration hierarchy, fallback smoothly to local string
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (var command = new NpgsqlCommand(insertSql, connection))
                    {
                        string fullString = Declarations.runtime_user_query_as_string;
                        string wordType = null;

                        // Determine type for the continuous string sequence
                        if (Declarations.core_words != null && 
                            Declarations.core_words.Contains(fullString, StringComparer.OrdinalIgnoreCase))
                        {
                            wordType = "Core Word";
                        }
                        else if (Declarations.runtime_query_noncore_words != null && 
                                 Declarations.runtime_query_noncore_words.Contains(fullString, StringComparer.OrdinalIgnoreCase))
                        {
                            wordType = "Non Core Word";
                        }

                        // Set all parameters for the single execution
                        command.Parameters.AddWithValue("@LearnSequenceID", incrementValue);
                        command.Parameters.AddWithValue("@DefinitionObjectID", Random.Shared.Next(1000000, 2000000000));
                        command.Parameters.AddWithValue("@WordObjectText", fullString);
                        command.Parameters.AddWithValue("@Type", (object)wordType ?? DBNull.Value);
                        command.Parameters.AddWithValue("@eUniverseIncrementLearned", incrementValue);
                        command.Parameters.AddWithValue("@SystemDateTime", DateTime.Now);

                        // Execute once instead of looping
                        command.ExecuteNonQuery();
                    }
                }
                catch (NpgsqlException)
                {
                    // Logging placeholder
                }
            }

            // DecisionSelection.increment_choice_set++;
        }
    }
}