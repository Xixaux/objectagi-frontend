using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;


// TODO: The file appears to simply check for overlap between two different lists, in this case the runtime user query and any overlap with rotation descriptor. So you need to extend it out to the other categories, and you need to figure out what practical use it has.

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class MemoryIndex_Query
    {
        public void SequenceInsert()
        {
            if (Declarations.runtime_user_query != null && Declarations.Rotation_Descriptor != null)
            {
                // Find any words present in both the runtime query and the Rotation Descriptor list
                var matchingWords = Declarations.runtime_user_query
                    .Intersect(Declarations.Rotation_Descriptor, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (matchingWords.Any())
                {
                    // 1. Resolve the connection string once using your configuration pattern & fallback
                    var configuration = new ConfigurationBuilder()
                        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                        .AddEnvironmentVariables()
                        .Build();

                    string connectionString = configuration.GetConnectionString("CoreDictionaryConnection")
                        ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

                    foreach (var word in matchingWords)
                    {
                        try
                        {
                            // 2. Use the resolved connection string here
                            using (var connection = new NpgsqlConnection(connectionString))
                            {
                                connection.Open();

                                string query = @"INSERT INTO engine.""MemoryIndex"" 
                                (""RotationDescriptor"", ""FullUserQueryStringInput"", ""TIMESTAMP"") 
                                VALUES (@rotationDesc, @fullQuery, @timestamp)";

                                using (var command = new NpgsqlCommand(query, connection))
                                {
                                    command.Parameters.AddWithValue("@rotationDesc", word);
                                    command.Parameters.AddWithValue("@fullQuery", string.Join(" ", Declarations.runtime_user_query));
                                    command.Parameters.AddWithValue("@timestamp", DateTime.UtcNow);

                                    command.ExecuteNonQuery();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error inserting into MemoryIndex: {ex.Message}");
                        }
                    }
                }
            }
        }
    }
}