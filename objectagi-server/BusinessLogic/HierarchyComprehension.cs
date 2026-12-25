using System;
using System.Collections.Generic;
using Npgsql;


/*
 * HierarchyComprehension.cs:
 *
 * Works with runtime_user_query and the engine."ThingHierarchy" table across three methods:
 * 1. CognitiveHierarchyBuilder(): Scans for "has a <non-core word>" patterns and stores
 *    matches in a local in-memory list only (no database writes, discarded when the method ends).
 * 2. CognitiveHierarchyIdentification(): Looks up existing ObjectName matches in
 *    engine."ThingHierarchy" and fills static ID lists (query_top_level_hierarchy_ID and
 *    query_hierarchy_ID).
 * 3. QueryBasedHierarchyInsert(): Checks query words against engine."ThingHierarchy" and
 *    inserts words not already found there (independent of "has a" matches).
 */



namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class HierarchyComprehension
    {
        // Public static int list to hold matching hierarchy IDs
        public static List<int> query_top_level_hierarchy_ID = new List<int>();

        // Public static int list to hold matching Hierarchy_ID values
        public static List<int> query_hierarchy_ID = new List<int>();

        public void CognitiveHierarchyBuilder()
        {
            var runtime_hierarchy_construct_has = new List<Dictionary<string, object>>();

            var nonCoreSet = new HashSet<string>(
                Declarations.runtime_query_noncore_words,
                StringComparer.OrdinalIgnoreCase
            );

            var words = Declarations.runtime_user_query;

            for (int i = 0; i < words.Count - 2; i++)
            {
                if (string.Equals(words[i], "has", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(words[i + 1], "a", StringComparison.OrdinalIgnoreCase) &&
                    nonCoreSet.Contains(words[i + 2]))
                {
                    runtime_hierarchy_construct_has.Add(new Dictionary<string, object>
                    {
                        ["word_object"] = words[i + 2],
                        ["hierarchy_level"] = 1
                    });
                }
            }
        }

        // Defines that for each object an eHuman cognitively looks for its parent/child is-a relationship
        public void CognitiveHierarchyIdentification()
        {
            // Clear out any previous search state
            query_top_level_hierarchy_ID.Clear();
            query_hierarchy_ID.Clear();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            string connectionString = "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";
            string[] queryWords = Declarations.runtime_user_query.ToArray();

            // 1. Existing query: select distinct ObjectHierarchy_ID
            string objectHierarchyQuery = @"
                SELECT DISTINCT ""ObjectHierarchy_ID""
                FROM engine.""ThingHierarchy""
                WHERE ""ObjectName"" = ANY(@queryWords);
            ";

            // 2. Additional query: same condition, selecting Hierarchy_ID
            string hierarchyIdQuery = @"
                SELECT DISTINCT ""Hierarchy_ID""
                FROM engine.""ThingHierarchy""
                WHERE ""ObjectName"" = ANY(@queryWords)
                  AND ""Hierarchy_ID"" IS NOT NULL;
            ";

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // Execute ObjectHierarchy_ID query
                    using (var command = new NpgsqlCommand(objectHierarchyQuery, connection))
                    {
                        command.Parameters.AddWithValue("@queryWords", queryWords);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int objectHierarchyId = reader.GetInt32(0);
                                if (!query_top_level_hierarchy_ID.Contains(objectHierarchyId))
                                {
                                    query_top_level_hierarchy_ID.Add(objectHierarchyId);
                                }
                            }
                        }
                    }

                    // Execute Hierarchy_ID query
                    using (var command = new NpgsqlCommand(hierarchyIdQuery, connection))
                    {
                        command.Parameters.AddWithValue("@queryWords", queryWords);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal rawHierarchyId = reader.GetDecimal(0);
                                int hierarchyId = Convert.ToInt32(rawHierarchyId);

                                if (!query_hierarchy_ID.Contains(hierarchyId))
                                {
                                    query_hierarchy_ID.Add(hierarchyId);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log connection/query exceptions depending on your logging framework
                Console.WriteLine($"Error in CognitiveHierarchyIdentification: {ex.Message}");
            }
        }

        // Public static list to track newly inserted items for UI reporting
        public static List<string> newly_inserted_hierarchy_objects = new List<string>();

        // Inserts each unique string item row by row from the runtime query into "ThingHierarchy" if it doesn't already exist
        public void QueryBasedHierarchyInsert()
        {
            newly_inserted_hierarchy_objects.Clear();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            string connectionString = "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            var existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string selectQuery = @"
                SELECT DISTINCT TRIM(""ObjectName"") 
                FROM engine.""ThingHierarchy"" 
                WHERE ""ObjectName"" = ANY(@queryWords);
            ";

            string insertQuery = @"
                INSERT INTO engine.""ThingHierarchy"" (""ObjectName"", ""Date_Created"")
                VALUES (@objectName, @dateCreated);
            ";

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. Fetch existing items to prevent duplicates
                    using (var selectCommand = new NpgsqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@queryWords", Declarations.runtime_user_query.ToArray());
                        using (var reader = selectCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string dbName = reader.GetString(0)?.Trim();
                                if (!string.IsNullOrEmpty(dbName))
                                {
                                    existingNames.Add(dbName);
                                }
                            }
                        }
                    }

                    // 2. Insert only non-existing items row by row
                    foreach (var word in Declarations.runtime_user_query)
                    {
                        if (string.IsNullOrWhiteSpace(word))
                        {
                            continue;
                        }

                        string trimmedWord = word.Trim();

                        if (!existingNames.Contains(trimmedWord))
                        {
                            using (var insertCommand = new NpgsqlCommand(insertQuery, connection))
                            {
                                insertCommand.Parameters.AddWithValue("@objectName", trimmedWord);
                                insertCommand.Parameters.AddWithValue("@dateCreated", DateTime.UtcNow);

                                insertCommand.ExecuteNonQuery();
                            }

                            if (!newly_inserted_hierarchy_objects.Contains(trimmedWord))
                            {
                                newly_inserted_hierarchy_objects.Add(trimmedWord);
                            }

                            // Add to local set so duplicate words in the same query list aren't inserted twice
                            existingNames.Add(trimmedWord);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in QueryBasedHierarchyInsert: {ex.Message}");
            }
        }
    }
}