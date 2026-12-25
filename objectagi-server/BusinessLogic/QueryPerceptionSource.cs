using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryPerceptionSource
    {
        /// <summary>
        /// Checks if any full phrase from emotion_trigger_default_flattered (or the specific "you look stunning" sequence)
        /// appears consecutively in Declarations.runtime_user_query.
        /// Sets EmotionTypeIdentification.emotion_object_type_flattered_exists = true if found.
        /// </summary>
        public static void DetectFlatteredPhrases()
        {
            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            var comparer = StringComparer.OrdinalIgnoreCase;

            // Debug: log the actual query words (uncomment to see in ProcessOutput or console)
            // Declarations.ProcessOutput.Add("[Debug] runtime_user_query: " + string.Join(" | ", Declarations.runtime_user_query));

            // Loop over every possible starting position
            for (int start = 0; start < Declarations.runtime_user_query.Count; start++)
            {
                // Option A: Check all phrases from the list
                foreach (var phrase in EmotionTypeIdentification.emotion_trigger_default_flattered)
                {
                    if (MatchesPhraseAtPosition(start, phrase, comparer))
                    {
                        EmotionTypeIdentification.emotion_object_type_flattered_exists = true;

                        // Log the match (visible in ProcessOutput if you call this early enough)
                        string log = $"[Flattered phrase detected @ {start}] '{phrase}'";
                        Declarations.ProcessOutput ??= new List<string>();
                        Declarations.ProcessOutput.Add(log);

                        return; // Stop after first match
                    }
                }

                // Option B: Hard-coded fallback for "you look stunning" (case-insensitive)
                if (start + 3 <= Declarations.runtime_user_query.Count)
                {
                    if (comparer.Equals(Declarations.runtime_user_query[start], "you") &&
                        comparer.Equals(Declarations.runtime_user_query[start + 1], "look") &&
                        comparer.Equals(Declarations.runtime_user_query[start + 2], "stunning"))
                    {
                        EmotionTypeIdentification.emotion_object_type_flattered_exists = true;

                        string log = $"[Hard-coded match @ {start}] 'you look stunning' → flattered";
                        Declarations.ProcessOutput ??= new List<string>();
                        Declarations.ProcessOutput.Add(log);

                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Helper: Checks if the phrase matches exactly (case-insensitive) starting at startIndex.
        /// </summary>
        private static bool MatchesPhraseAtPosition(int startIndex, string phrase, StringComparer comparer)
        {
            var phraseWords = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (phraseWords.Length == 0)
            {
                return false;
            }

            int queryLength = Declarations.runtime_user_query.Count;
            if (startIndex + phraseWords.Length > queryLength)
            {
                return false;
            }

            for (int i = 0; i < phraseWords.Length; i++)
            {
                string queryWord = Declarations.runtime_user_query[startIndex + i];
                string phraseWord = phraseWords[i];

                // Explicit case-insensitive + trim any potential extra spaces/punctuation if needed
                if (!comparer.Equals(queryWord.Trim(), phraseWord.Trim()))
                {
                    return false;
                }
            }

            return true;
        }
    }
}