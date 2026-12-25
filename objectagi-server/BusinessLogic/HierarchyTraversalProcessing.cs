using System;
using System.Collections.Generic;
using Npgsql;
using NpgsqlTypes;

// Conducts AI's ability to understand and conduct hierarchal thought (i.e. a baseball and the sub-objects it makes up)

/*
 * HTP (Hierarchy Traversal Processing):
 *
 * Examines the words contained in the user's runtime query and checks
 * them against the WordObjectHierarchy database. Whenever a query word
 * matches an existing hierarchy object, the code identifies that
 * object's RootHierarchyID and retrieves all other named objects
 * belonging to that same hierarchy, regardless of whether the original
 * match was a root, parent, or leaf node. It also selects all parent
 * and child IDs (from "ParentHierarchyIDs" and "ChildHierarchyIDs")
 * for matched rows. The discovered hierarchy names are added to
 * Declarations.ProcessOutput, giving the application additional conceptual
 * knowledge associated with the user's original prompt.
 */

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class HierarchyTraversalProcessing
    {
        public void HTP()
        {
            if (Declarations.runtime_user_query == null ||
                Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            string connectionString =
                "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            // Collect the user's query words.
            List<string> queryWords = new List<string>();

            for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
            {
                string word = Declarations.runtime_user_query[i];

                if (!string.IsNullOrWhiteSpace(word))
                {
                    queryWords.Add(word.Trim());
                }
            }

            if (queryWords.Count == 0)
            {
                return;
            }

            // Select all parent and child IDs from ParentHierarchyIDs and ChildHierarchyIDs whenever a name match is found.
            string query = @"
                WITH MatchedNodes AS
                (
                    SELECT DISTINCT
                        woh.""WordObjectHierarchyID"",
                        woh.""RootHierarchyID"",
                        woh.""ParentHierarchyIDs"",
                        woh.""ChildHierarchyIDs""
                    FROM engine.""WordObjectHierarchy"" woh
                    WHERE LOWER(TRIM(woh.""WordObjectHierarchyName"")) =
                          ANY (
                              SELECT LOWER(TRIM(query_word))
                              FROM UNNEST(@queryWords) AS query_word
                          )
                ),
                MatchedRoots AS
                (
                    SELECT DISTINCT
                        ""RootHierarchyID""
                    FROM MatchedNodes
                )
                SELECT DISTINCT
                    hierarchy.""RootHierarchyID"",
                    hierarchy.""WordObjectHierarchyName"",
                    matched.""ParentHierarchyIDs"",
                    matched.""ChildHierarchyIDs""
                FROM engine.""WordObjectHierarchy"" hierarchy
                INNER JOIN MatchedRoots roots
                    ON hierarchy.""RootHierarchyID"" =
                       roots.""RootHierarchyID""
                LEFT JOIN MatchedNodes matched
                    ON matched.""RootHierarchyID"" =
                       hierarchy.""RootHierarchyID""
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM MatchedNodes excluded
                    WHERE excluded.""WordObjectHierarchyID"" =
                          hierarchy.""WordObjectHierarchyID""
                )
                ORDER BY
                    hierarchy.""RootHierarchyID"",
                    hierarchy.""WordObjectHierarchyName"";
            ";

            using (NpgsqlConnection connection =
                   new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command =
                       new NpgsqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@queryWords",
                        NpgsqlDbType.Array | NpgsqlDbType.Text
                    ).Value = queryWords.ToArray();

                    using (NpgsqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string hierarchyWord =
                                reader["WordObjectHierarchyName"].ToString();

                            if (!string.IsNullOrWhiteSpace(hierarchyWord))
                            {
                                Declarations.ProcessOutput.Add(hierarchyWord);
                            }
                        }
                    }
                }
            }

            _ = 1 + 1;
        }
    }
}
