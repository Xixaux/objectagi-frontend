using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    // Identifies core actions
    // TODO: This file checks both hard-coded word objects and a Db. Consider modifying that. 

	// TODO: LogCoordinateDebug and PopulateWordCanvas need to be filled with real data, moved to the right function area and file, and put in the pipeline

	// TODO: THERE'S NO CORRELATION BETWEEN LogCoordinateDebug() AND  PopulateWordCanvas(), ALLOCATE WHERE NEEDED

    public class CommandInterpreter
    {
        // ────────────────────────────────────────────────
        // INTEGRATED COORDINATE SETS
        // ────────────────────────────────────────────────
        public static int[] xCoords = { 2, 33, 45, 12, 1, 10, 15, 20, 88, 30, 35, 40, 5, 50, 55, 60, 65, 7, 75, 80, 85, 19, 95, 100, 13, 110, 115, 22, 125, 130, 135, 140, 145 };
        public static int[] yCoords = { 6, 4, 3, 29, 3, 2, 8, 12, 16, 51, 24, 28, 32, 9, 40, 44, 48, 52, 11, 60, 64, 68, 14, 76, 80, 84, 17, 92, 96, 100, 104, 108, 112 };
        public static int[] zCoords = { 1, 9, 12, 5, 8, 7, 3, 6, 91, 12, 15, 18, 21, 24, 77, 30, 33, 36, 39, 42, 45, 48, 51, 54, 57, 60, 63, 66, 69, 72, 75, 78, 81 };

        public static void LogCoordinateDebug()
        {
            // Simple verification for the 3rd point (index 2)
            int thirdX = xCoords[2]; 
            int thirdY = yCoords[2]; 
            int thirdZ = zCoords[2]; 
            Console.WriteLine($"Point 3 is at: ({thirdX}, {thirdY}, {thirdZ})");
        }

        // ────────────────────────────────────────────────

        public static List<string> runtime_query_text_commands = new List<string> { };
        public static List<string> runtime_query_text_command_target = new List<string> { };

        public static System.Collections.Generic.List<string> CommandWordObjectCanvas = new System.Collections.Generic.List<string> { };

        /// <summary>
        /// Deconstructs the descriptive prose into individual command objects for AI to potentially carry out
        /// </summary>
        public void PopulateWordCanvas()
        {

			// TODO: This is a temp variable name to test a query, but the main query variable goes here
            string wordyParagraph = "In the far-off distance, beyond the azure mountains where the emerald " +
                                    "forest fades into a purple haze, the air grew thick with the scent of " +
                                    "wild jasmine and damp earth. A solitary red fox, its fur the color of " +
                                    "autumn leaves, darted across the parched landscape, its ears pricking " +
                                    "at the faint sound of a distant thunderclap that resonated like a bass " +
                                    "drum. The horizon shimmered with a golden light, casting long shadows " +
                                    "that seemed to stretch infinitely, while the soft murmur of insects " +
                                    "filled the silence with a continuous hum.";

            // Remove punctuation to ensure "distance," doesn't become a unique object from "distance"
            char[] punctuation = { '.', ',', '!', '?', ';', ':' };
            string cleanParagraph = wordyParagraph.ToLower();

            foreach (char p in punctuation)
            {
                cleanParagraph = cleanParagraph.Replace(p.ToString(), "");
            }

            // Split by whitespace and inject into the CommandWordObjectCanvas
            string[] words = cleanParagraph.Split(new[] { ' ', '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                CommandWordObjectCanvas.Add(word);
            }

            // Logic Anchor: Every word is now a registered object in the Canvas DNA.
        }

        private static readonly string ActionTriggerConnectionString =
            "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

        public static List<string> runtime_db_trigger_words = new List<string>();
        public static List<int> runtime_db_trigger_indices = new List<int>();

        public class ActionTriggerMatchResult
        {
            public bool HasMatch { get; set; }
            public List<MatchDetail> Matches { get; set; } = new List<MatchDetail>();

            public override string ToString()
            {
                if (!HasMatch) return "No action trigger words detected.";
                return $"Detected {Matches.Count} trigger word(s): " +
                       string.Join(", ", Matches.Select(m => $"{m.Word} (index {m.Index})"));
            }
        }

        public class MatchDetail
        {
            public string Word { get; set; } = string.Empty;
            public int Index { get; set; } = -1;
            public string NormalizedWord { get; set; } = string.Empty;
        }

        private ActionTriggerMatchResult GetDbActionTriggerMatches(IEnumerable<string> queryWords)
        {
            var result = new ActionTriggerMatchResult();

            if (queryWords == null || !queryWords.Any())
                return result;

            var indexedWords = queryWords
                .Select((w, i) => new { OriginalWord = w ?? "", Index = i })
                .ToList();

            var cleanedWords = indexedWords
                .Select(x => new
                {
                    x.Index,
                    Original = x.OriginalWord,
                    Cleaned = x.OriginalWord
                        .Trim()
                        .Trim(new char[] { '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '{', '}', '"', '\'' })
                        .ToLowerInvariant()
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.Cleaned))
                .GroupBy(x => x.Cleaned)
                .Select(g => g.First())
                .ToList();

            if (!cleanedWords.Any())
                return result;

            try
            {
                using var conn = new NpgsqlConnection(ActionTriggerConnectionString);
                conn.Open();

                string sql = @"
                    SELECT DISTINCT LOWER(RTRIM(LTRIM(""AssociatedWordObject""))) AS MatchWord
                    FROM engine.""ActionTriggerLibrary""
                    WHERE LOWER(RTRIM(LTRIM(""AssociatedWordObject""))) IN (
                        " + string.Join(",", cleanedWords.Select((_, i) => $"@p{i}")) + @"
                    )";

                using var cmd = new NpgsqlCommand(sql, conn);

                for (int i = 0; i < cleanedWords.Count; i++)
                {
                    cmd.Parameters.AddWithValue($"@p{i}", cleanedWords[i].Cleaned);
                }

                var dbMatchedNormalized = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string match = reader.GetString(0).Trim();
                    if (!string.IsNullOrWhiteSpace(match))
                        dbMatchedNormalized.Add(match);
                }

                foreach (var entry in indexedWords)
                {
                    string cleaned = entry.OriginalWord
                        .Trim()
                        .Trim(new char[] { '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '{', '}', '"', '\'' })
                        .ToLowerInvariant();

                    if (dbMatchedNormalized.Contains(cleaned))
                    {
                        result.Matches.Add(new MatchDetail
                        {
                            Word = entry.OriginalWord,
                            Index = entry.Index,
                            NormalizedWord = cleaned
                        });
                    }
                }

                result.HasMatch = result.Matches.Any();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Action trigger DB lookup failed: {ex.Message}");
            }

            return result;
        }

        public static List<string> create_command_query = new List<string>
        {
            "create", "add", "new", "spawn", "make", "generate", "insert", "place", "put", "instantiate",
            "bring in", "add new", "create new", "drop", "summon"
        };

        public static List<string> delete_command_query = new List<string>
        {
            "delete", "remove", "erase", "get rid of", "eliminate", "wipe", "clear", "trash", "discard", "purge",
            "destroy", "kill", "bin", "dispose", "obliterate", "nuke"
        };

        public static List<string> duplicate_command_query = new List<string>
        {
            "duplicate", "copy", "clone", "replicate", "make copy", "copy paste", "dup", "double", "multiply one",
            "instance", "clone it", "copy this", "duplicate this", "make another"
        };

        public static List<string> move_command_query = new List<string>
        {
            "move", "translate", "drag", "shift", "slide", "push", "pull", "nudge", "relocate", "reposition",
            "move to", "send", "transport", "displace", "pan"
        };

        public static List<string> rotate_command_query = new List<string>
        {
            "rotate", "spin", "turn", "twist", "roll", "yaw", "pitch", "orbit", "swing", "reorient",
            "rotate around", "spin it", "turn around", "tumble", "pivot"
        };

        public static List<string> scale_command_query = new List<string>
        {
            "scale", "resize", "size", "grow", "shrink", "enlarge", "reduce", "bigger", "smaller", "zoom",
            "upscale", "downscale", "stretch", "squash", "scale up", "scale down"
        };

        public static List<string> mirror_command_query = new List<string>
        {
            "mirror", "flip", "reverse", "reflect", "invert", "symmetry", "mirror across", "flip over",
            "mirror it", "reflect it", "turn inside out", "flip horizontally", "flip vertically", "mirror along"
        };

        public void QueryTextActions()
        {
            runtime_query_text_commands.Clear();
            runtime_db_trigger_words.Clear();
            runtime_db_trigger_indices.Clear();

            // Note: Declarations class is assumed to exist in your project scope
            // if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0) return;

            // NEW: Check the database ActionTriggerLibrary table
            // var dbResult = GetDbActionTriggerMatches(Declarations.runtime_user_query);

            /*
            if (dbResult.HasMatch)
            {
                foreach (var match in dbResult.Matches)
                {
                    runtime_db_trigger_words.Add(match.Word);
                    runtime_db_trigger_indices.Add(match.Index);
                }
            }
            */
        }
    }
}