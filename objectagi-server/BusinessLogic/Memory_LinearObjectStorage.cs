using Npgsql;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class MemoryLinearObjectStorage
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor for seamless local/production environment splitting
        public MemoryLinearObjectStorage()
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
        public MemoryLinearObjectStorage(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static Dictionary<string, string> AcquiredIsARelationship = new Dictionary<string, string>();

            // IMPORTANT COMMENT - DO NOT REMOVE
            // 
            // Reasoning for InQueryID column and deduplication logic:
            // 
            // - RegisteredObjectID (IDENTITY) remains globally unique and auto-incrementing per row — every token insertion creates a new row 
            //   with its own permanent ID. This preserves universal object identity across all queries and time.
            // 
            // - InQueryID is a per-query, sequential position identifier (starting from 0) that tracks the **first occurrence** of each unique 
            //   word/string in the current user query.
            // 
            // - When the same word appears multiple times in one query (e.g. "X" in "if X or Y and not X"), it reuses the InQueryID of its 
            //   **first appearance** (e.g. both "X"s get InQueryID = 1).
            // 
            // - This allows downstream logic (e.g. LogicFramework's ApplyRule_IfXorYAndNotX_SameObject) to treat repeated identical strings 
            //   as references to the **same conceptual object** within the current query context, without relying on string equality alone.
            // 
            // - Goal: Enable rules that check if two positions refer to the "same thing" (same first-occurrence position via InQueryID), 
            //   even though each has its own row and global RegisteredObjectID.
            // 
            // - Example: Query "japan today and japan tomorrow"
            //   - Positions: 0:japan, 1:today, 2:and, 3:japan, 4:tomorrow
            //   - InQueryID values: 0, 1, 2, 0, 3  ← "japan" repeats → reuses first InQueryID (0)
            // 
            // - This solves the logical error where repeated placeholders (like "X") were treated as distinct objects due to unique IDs.
            //   Now, duplicates share a common "first position" marker (InQueryID) for same-object detection.
            // 
            // - Note: Case-insensitive deduplication (via StringComparer.OrdinalIgnoreCase) — change to case-sensitive if needed.

        public void TextObjectsExperienced()
        {
            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return; // nothing to insert
            }

            const string fixedAIID = "c674b6e1-b846-4bba-824b-0b4df0cdec48";

            // Map: word → its FIRST InQueryID (position of first appearance in this query)
            var wordToFirstInQueryIdMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Next sequential InQueryID — only increments for NEW unique words
            int nextInQueryId = 0;

            // Updated with engine schema and double-double quotes for verbatim string identifiers
            string insertSql = @"
                INSERT INTO engine.""MemoryRegistry"" (
                    ""AIID"",
                    ""RegisteredObjectName"",
                    ""InQueryID"",
                    ""SystemDateTime""
                ) VALUES (
                    @AIID,
                    @RegisteredObjectName,
                    @InQueryID,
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
                        // Fixed values for all rows
                        command.Parameters.AddWithValue("@AIID", fixedAIID);

                        // Per-row parameters
                        var pName      = command.Parameters.Add("@RegisteredObjectName", NpgsqlTypes.NpgsqlDbType.Text);
                        var pInQueryId = command.Parameters.Add("@InQueryID",           NpgsqlTypes.NpgsqlDbType.Integer);
                        var pDate      = command.Parameters.Add("@SystemDateTime",      NpgsqlTypes.NpgsqlDbType.Timestamp);

                        foreach (string item in Declarations.runtime_user_query)
                        {
                            string trimmed = (item ?? "").Trim();
                            if (string.IsNullOrEmpty(trimmed))
                            {
                                continue; // skip empty tokens, no ID increment
                            }

                            int inQueryIdToUse;

                            if (wordToFirstInQueryIdMap.TryGetValue(trimmed, out int firstId))
                            {
                                // Duplicate word → reuse the FIRST InQueryID
                                inQueryIdToUse = firstId;
                            }
                            else
                            {
                                // First occurrence of this word → assign new sequential InQueryID
                                inQueryIdToUse = nextInQueryId;
                                wordToFirstInQueryIdMap[trimmed] = nextInQueryId;
                                nextInQueryId++;
                            }

                            // Always insert a new row for this token position
                            pName.Value = trimmed;
                            pInQueryId.Value = inQueryIdToUse;
                            pDate.Value = DateTime.Now;

                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (NpgsqlException ex)
                {
                    Console.WriteLine($"Insert into MemoryRegistry failed: {ex.Message}");
                }
            }
        }
    }
}