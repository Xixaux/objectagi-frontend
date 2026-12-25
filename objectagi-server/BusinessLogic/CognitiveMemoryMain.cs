using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides
using Npgsql;
using System;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// Handles insertion of cognitive memory entries, including linking to the active AI via junction table.
    /// </summary>
    public class CognitiveMemoryMain
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor for seamless local/production environment splitting
        public CognitiveMemoryMain()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables() // 👈 Resolves AWS container variable maps dynamically
                .Build();
        }

        // Keep this for Dependency Injection context compatibility if used elsewhere
        public CognitiveMemoryMain(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Inserts a new cognitive memory entry...
        /// </summary>
        /// <returns>The newly generated CognitiveMemory_ID, or -1 if failed.</returns>
        public int InsertNewMemoryEntry()
        {
            string userSecondPersonInput = Declarations.runtime_user_query_as_string ?? string.Empty;
            DateTime eventDate = DateTime.UtcNow;

            int newMemoryId = -1;
            Guid? activeAIIDNullable = EnvironmentPipeline.ActiveEHumanContactId;

            if (!activeAIIDNullable.HasValue)
            {
                Console.WriteLine("Warning: No ActiveEHumanContactId set → inserting memory without AI link");
            }

            Guid activeAIID = activeAIIDNullable ?? Guid.Empty;

            // Dynamically query your configuration hierarchy, fallback smoothly to local string if key isn't present
            string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var transaction = conn.BeginTransaction();

                try
                {
                    // 1. Insert memory entry
                    // FIX: Moved RETURNING to the end of the statement
                    string insertMemorySql = @"
                        INSERT INTO engine.""CommunicationMemory"" (
                            ""UserSecondPersonStringInput"",
                            ""EventDate""
                        )
                        VALUES (@UserInput, @EventDate)
                        RETURNING ""CommunicationMemory_ID"";";

                    using var cmdMemory = new NpgsqlCommand(insertMemorySql, conn, transaction);
                    cmdMemory.Parameters.AddWithValue("@UserInput", (object)userSecondPersonInput ?? DBNull.Value);
                    cmdMemory.Parameters.AddWithValue("@EventDate", eventDate);

                    object result = cmdMemory.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        throw new Exception("Failed to retrieve new CommunicationMemory_ID");
                    }

                    newMemoryId = Convert.ToInt32(result);

                    // 2. Link to AI
                    if (activeAIIDNullable.HasValue && activeAIID != Guid.Empty)
                    {
                        string checkSql = @"SELECT COUNT(*) FROM engine.""MasterAIID"" WHERE ""AIID"" = @AIID";
                        using var cmdCheck = new NpgsqlCommand(checkSql, conn, transaction);
                        cmdCheck.Parameters.AddWithValue("@AIID", activeAIID);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (count == 0)
                        {
                            string insertAI = @"
                                INSERT INTO engine.""MasterAIID"" (""AIID"", ""ItemType"")
                                VALUES (@AIID, 'AutoCreatedAI');";

                            using var cmdInsertAI = new NpgsqlCommand(insertAI, conn, transaction);
                            cmdInsertAI.Parameters.AddWithValue("@AIID", activeAIID);
                            cmdInsertAI.ExecuteNonQuery();

                            Console.WriteLine($"Auto-created MasterAIID entry for {activeAIID}");
                        }

                        // SAFE junction insert
                        string mergeJunction = @"
                            INSERT INTO engine.""Junction_CommunicationMemory"" (""AIID"", ""CommunicationMemory_ID"")
                            VALUES (@AIID, @MemoryID)
                            ON CONFLICT (""AIID"", ""CommunicationMemory_ID"") DO NOTHING;";

                        using var cmdJunction = new NpgsqlCommand(mergeJunction, conn, transaction);
                        cmdJunction.Parameters.AddWithValue("@AIID", activeAIID);
                        cmdJunction.Parameters.AddWithValue("@MemoryID", newMemoryId);
                        cmdJunction.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return newMemoryId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cognitive memory insert failed: {ex.Message}");
                return -1;
            }
        }
    }
}