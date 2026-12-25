using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class Cognitive_GrammaticalPersonConversion
    {
        // Relies on Declarations.runtime_user_query as its sole input source for matching against the JSON patterns.

        // TODO: build a function that receives user input strings and searches a memory associative SQL database
        // for their learned and understood meaning. Use the match system framework for a function

        /* This code implements a basic, rule-based intent detection system that loads a list of predefined word 
		 * sequences and responses from a local JSON file. It then parses a user's input query to see if it
		 * sequentially contains any of those word phrases. Once a match is found, it immediately flags the 
		 * detection and stores the corresponding response string for the application to use.
		 * 
		 * Loads patterns once at startup: A static constructor runs LoadPatterns(), looking for wwwroot/IntentPatterns.json first under AppDomain.CurrentDomain.BaseDirectory and falling back to Directory.GetCurrentDirectory().

            Scans for consecutive sub-sequences: DetectIntent() lowercases Declarations.runtime_user_query and checks if any pattern's trigger list appears in exact adjacent order anywhere inside the query—not requiring the whole query to match.

		*/

        // Checks if Declarations.runtime_user_query is a consecutive partial match IntentPatterns.json. The code does not require the entire user query to exactly match the pattern.Instead, it looks for whether the trigger phrase (from JSON) appears as a consecutive sequence of words anywhere inside Declarations.runtime_user_query.


        public static string final_derived_understanding;
        public static bool final_derived_understanding_detected;

        // All patterns loaded from JSON
        private static List<IntentPattern> _patterns = new List<IntentPattern>();

        static Cognitive_GrammaticalPersonConversion()
        {
            LoadPatterns();
        }

        private static void LoadPatterns()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string jsonPath = Path.Combine(baseDir, "wwwroot", "IntentPatterns.json");

                if (!File.Exists(jsonPath))
                {
                    string currentDir = Directory.GetCurrentDirectory();
                    jsonPath = Path.Combine(currentDir, "wwwroot", "IntentPatterns.json");
                }

                if (!File.Exists(jsonPath))
                {
                    Console.WriteLine("IntentPatterns.json not found in wwwroot.");
                    return;
                }

                Console.WriteLine($"Loading patterns from: {jsonPath}");

                string json = File.ReadAllText(jsonPath);
                var data = JsonSerializer.Deserialize<PatternData>(json);

                _patterns = data?.patterns ?? new List<IntentPattern>();  // ← lowercase

                Console.WriteLine($"Loaded {_patterns.Count} patterns from JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading IntentPatterns.json: " + ex.Message);
            }
        }

        private class PatternData
        {
            public List<IntentPattern> patterns { get; set; }  // ← lowercase to match JSON
        }

        private class IntentPattern
        {
            public List<string> trigger { get; set; }
            public string response { get; set; }
        }

        public static void DetectIntent()
        {
            final_derived_understanding_detected = false;
            final_derived_understanding = null;

            if (Declarations.runtime_user_query == null || _patterns.Count == 0)
            {
                Console.WriteLine("No query words or no patterns loaded — skipping detection.");
                return;
            }

            var queryWords = new List<string>();
            foreach (var word in Declarations.runtime_user_query)
            {
                queryWords.Add(word.ToLowerInvariant());
            }

            Console.WriteLine($"Detecting in query: {string.Join(" ", queryWords)}");

            foreach (var pattern in _patterns)
            {
                if (pattern.trigger == null || pattern.trigger.Count == 0)
                    continue;

                var triggerLower = new List<string>();
                foreach (var t in pattern.trigger)
                {
                    triggerLower.Add(t.ToLowerInvariant());
                }

                int patternLen = triggerLower.Count;
                int queryLen = queryWords.Count;

                if (queryLen < patternLen)
                    continue;

                for (int i = 0; i <= queryLen - patternLen; i++)
                {
                    bool match = true;

                    for (int j = 0; j < patternLen; j++)
                    {
                        if (queryWords[i + j] != triggerLower[j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        final_derived_understanding = pattern.response;
                        final_derived_understanding_detected = true;
                        Console.WriteLine($"MATCH FOUND: {pattern.response}");
                        return;
                    }
                }
            }

            Console.WriteLine("No pattern matched.");
        }
    }
}