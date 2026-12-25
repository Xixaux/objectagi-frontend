using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class ObjectOntologyMatrix
    {
        public static List<string> OntologyMasterConclusion = new List<string>();

        public static readonly Dictionary<string, string> SemanticRegistryMap = new Dictionary<string, string>
        {

            // TODO: Eventually put this in a Db or at least a json
            // (!) When you talk about the semantic meaning of a definition (like discussing whether "unified" vs. "functional" changes the actual underlying concept),
            // you are looking past the literal grammar or spelling to focus entirely on the actual meaning and conceptual reality being conveyed.

            { "Formation_CoreDefinition", "The structured organization of elements into a functional whole." },
            { "Functional_CoreDefinition", "Of or having a special activity, purpose, or task; designed to be practical and useful rather than purely decorative or theoretical." },
            { "Into_CoreDefinition", "Expressing movement or orientation from the outside to the inside of a three-dimensional space, container, or boundary." },
            { "Delete_CoreDefinition", "To remove or obliterate written or printed matter, or digital data." },
            { "Remove_CoreDefinition", "To take away or off from the position occupied." },
            { "Destroy_CoreDefinition", "To put an end to the existence of something by damaging or ruining it." },
            { "Split_CoreDefinition", "To break or cause to break cleanly into parts, typically through force." },
            { "Tear_CoreDefinition", "To pull or be pulled apart forcibly into pieces." },
            { "Up_CoreDefinition", "Toward a higher place, position, or value." },
            { "Large_CoreDefinition", "Of considerable or relatively great size, extent, or capacity." },
            { "Gargantuan_CoreDefinition", "Of enormous size, volume, or capacity; gigantic." },
            { "Thing_CoreDefinition", "An inanimate object, entity, or matter of unspecified kind." },
            { "Object_CoreDefinition", "A material thing that can be seen and touched." },
            { "Throw_CoreDefinition", "To propel something with force through the air by a rapid movement of the arm and wrist." },
            { "Stationary_CoreDefinition", "Not moving; staying in one place or position; fixed." },
            { "Baseball_CoreDefinition", "A ball used in the game of baseball, or the team sport itself played with a bat and ball." },
            { "Move_CoreDefinition", "To go in a specified direction or change position." }
        };

        public static void SemanticRegistry()
        {
            // 1. Clear previous conclusions so results don't accumulate across runs
            OntologyMasterConclusion.Clear();

            // TODO: Register this in the Data Report code file

            if (CoreWordInterpreter.MappedSequence != null && CoreWordInterpreter.MappedSequence.Contains("ability")) // TODO: Triggered by use of the word 'can'
            {
                // Retrieve physical objects evaluated from the database based on query words
                var physicalObjects = GetElements();
                bool matchFound = false;

                foreach (var obj in physicalObjects)
                {
                    // 2. Check if ObjectName matches NounDescriptor (from NounDescriptorDetection)
                    bool matchesDescriptor = string.Equals(obj.ObjectName, QueryParsing_WordObjectRelationships.NounDescriptor, StringComparison.OrdinalIgnoreCase);

                    // 3. Check if 'Can' field contains the value of the 'Verb' variable (from VerbDetection)
                    bool canContainsVerb = !string.IsNullOrEmpty(obj.Can) &&
                                           !string.IsNullOrEmpty(QueryParsing_WordObjectRelationships.Verb) &&
                                           obj.Can.Contains(QueryParsing_WordObjectRelationships.Verb, StringComparison.OrdinalIgnoreCase);

                    if (matchesDescriptor && canContainsVerb)
                    {
                        matchFound = true;
                        break;
                    }
                }

                // 4. Add conclusion based on match result
                if (matchFound)
                {
                    OntologyMasterConclusion.Add("Yes");
                }
                else
                {
                    OntologyMasterConclusion.Add("No");
                }
            }
        }

        public static List<Element> GetElements()
        {
            var elements = new List<Element>();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return elements;
            }

            // Set up configuration builder using the connection string pattern
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            string connectionString = configuration.GetConnectionString("CoreDictionaryConnection")
                ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

            string sql = @"
                SELECT ""ObjectName"", ""Can"", ""Is_"", ""Have"", ""Has"", ""Had"", ""Will"", ""Was"", ""Should"", ""Would"", ""Could"", ""Are"", ""In_"", ""Did"", ""At_"", ""When_""
                FROM engine.""ThingAttributes""
                WHERE LOWER(TRIM(""ObjectName"")) = LOWER(@Word)
                LIMIT 1";

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // Iterate directly through the list of words in Declarations.runtime_user_query
                    foreach (var word in Declarations.runtime_user_query)
                    {
                        if (string.IsNullOrWhiteSpace(word))
                        {
                            continue;
                        }

                        using (var command = new NpgsqlCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@Word", word.Trim());

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Populate Element properties from the ThingAttributes table columns
                                    var element = new Element
                                    {
                                        ObjectName = reader["ObjectName"]?.ToString()?.Trim(),
                                        Can = reader["Can"]?.ToString()?.Trim(),
                                        Is_ = reader["Is_"]?.ToString()?.Trim(),
                                        Have = reader["Have"]?.ToString()?.Trim(),
                                        Has = reader["Has"]?.ToString()?.Trim(),
                                        Had = reader["Had"]?.ToString()?.Trim(),
                                        Will = reader["Will"]?.ToString()?.Trim(),
                                        Was = reader["Was"]?.ToString()?.Trim(),
                                        Should = reader["Should"]?.ToString()?.Trim(),
                                        Would = reader["Would"]?.ToString()?.Trim(),
                                        Could = reader["Could"]?.ToString()?.Trim(),
                                        Are = reader["Are"]?.ToString()?.Trim(),
                                        In_ = reader["In_"]?.ToString()?.Trim(),
                                        Did = reader["Did"]?.ToString()?.Trim(),
                                        At_ = reader["At_"]?.ToString()?.Trim(),
                                        When_ = reader["When_"]?.ToString()?.Trim()
                                    };

                                    elements.Add(element);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ObjectOntologyMatrix DB ERROR] {ex.Message}");
            }

            return elements;
        }

        public static void ObjectProperties()
        {
            var objects = GetElements();
            if (objects.Count > 0)
            {
                var stationary_01 = objects[0];
                int ObjectMasterHierarchyLevel = stationary_01.AtIncrement;
            }
        }
    }

    public class Element
    {
        public string ObjectName { get; set; }
        public string Can { get; set; }
        public string Is_ { get; set; }
        public string Have { get; set; }
        public string Has { get; set; }
        public string Had { get; set; }
        public string Will { get; set; }
        public string Was { get; set; }
        public string Should { get; set; }
        public string Would { get; set; }
        public string Could { get; set; }
        public string Are { get; set; }
        public string In_ { get; set; }
        public string Did { get; set; }
        public string At_ { get; set; }
        public string When_ { get; set; }

        // Supporting helper properties
        public int AtIncrement { get; set; }
        public bool IsPhysicalObject { get; set; }
        public string IsPhysical { get; set; }
    }
}