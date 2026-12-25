using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides
using Npgsql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    // This file defines CognitiveFoundationalUnderstanding, which checks a list of query
    // words(IssuedQueryObjects) against a PostgreSQL table(engine."MemoryRegistry") and
    // sorts them into found(with database IDs) versus missing items.
    /// </summary>
    /// 
    public class CognitiveFoundationalUnderstanding
    {
        public class DefinitionEntry
        {
            // Maps the validated word (Key) to its unique Database ID (Value)
            public Dictionary<string, int> Definition { get; set; } = new Dictionary<string, int>();
        }

        // List of all foundational object definitions registered in the system
        public static List<DefinitionEntry> RegisteredFoundationObjects = new List<DefinitionEntry>();
        
        // The raw list of strings received from the current user session
        public static List<string> IssuedQueryObjects = Declarations.runtime_user_query;

        // Result sets accessible by external functions after FoundationCheck() is executed
        public static Dictionary<string, int> FoundObjectsWithIds = new Dictionary<string, int>();
        public static List<string> MissingItems = new List<string>();

        static CognitiveFoundationalUnderstanding()
        {
            // On class initialization, populate the definition via a database lookup
            RegisteredFoundationObjects.Add(new DefinitionEntry
            {
                Definition = GetRegisteredObjectsFromDatabase()
            });
        }

        /// <summary>
        /// Queries the MemoryRegistry table to identify which IssuedQueryObjects already exist.
        /// Returns a dictionary of validated names and their associated IDs.
        /// </summary>
        private static Dictionary<string, int> GetRegisteredObjectsFromDatabase()
        {
            var existingFoundationalObjects = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // 1. Build a localized Configuration context to handle static initialization scope
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            // 2. Fetch the proper string dynamically, fallback to local if absent
            string connectionString = configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            string sql = @"
                SELECT ""RegisteredObjectName"", ""RegisteredObjectID""
                FROM engine.""MemoryRegistry""
                WHERE ""RegisteredObjectName"" = @TargetQuery";

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (var targetQuery in IssuedQueryObjects ?? Enumerable.Empty<string>())
                    {
                        using (var command = new NpgsqlCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@TargetQuery", targetQuery ?? string.Empty);

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string name = reader.GetString(0);
                                    int id = reader.GetInt32(1);

                                    existingFoundationalObjects[name] = id;   // Overwrite if duplicate key
                                }
                            }
                        }
                    }
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "42P01")
            {
                Console.WriteLine("[MemoryRegistry DB ERROR] Table 'MemoryRegistry' does not exist in schema 'engine'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MemoryRegistry DB ERROR] {ex.Message}");
            }

            return existingFoundationalObjects;
        }

        /// <summary>
        /// Compares the current user query against the database-validated objects.
        /// Separates items into 'Found' (with IDs) and 'Missing' collections for external use.
        /// </summary>
        public static void FoundationCheck()
        {
            FoundObjectsWithIds.Clear();
            MissingItems.Clear();

            foreach (var entry in RegisteredFoundationObjects)
            {
                foreach (var queryWord in IssuedQueryObjects ?? Enumerable.Empty<string>())
                {
                    if (entry.Definition.ContainsKey(queryWord))
                    {
                        // Match found: link the word to its DB ID
                        if (!FoundObjectsWithIds.ContainsKey(queryWord))
                        {
                            FoundObjectsWithIds.Add(queryWord, entry.Definition[queryWord]);
                        }
                    }
                    else
                    {
                        // No match: track as a missing item
                        if (!MissingItems.Contains(queryWord))
                        {
                            MissingItems.Add(queryWord);
                        }
                    }
                }
            }
        }

        public static void HierarchyKnowledgeObjects()
        {
            // Placeholder for future hierarchical logic
        }
    }
}