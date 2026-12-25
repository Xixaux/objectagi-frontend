using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

	// Detects surface-level phrasing/grammatical triggers (like detecting if a user said a basic greeting like "Hello roger rabbit").

    /// <summary>
    /// Handles detection of specific word/object patterns in the tokenized user query.
    /// Sets corresponding match flags in Declarations based on detected sequences.
    /// </summary>
    public static class CategoryPatternDetection
    {
        /// <summary>
        /// Runs all pattern detection checks and sets appropriate match flags in Declarations.
        /// Call this once per message after tokenization and classification.
        /// </summary>
        public static void DetectSpecialPatterns()
        {
            // Reset all known match flags at the start of detection
            ResetMatchFlags();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
                return;

            // Pattern 1: Classic greeting "Hello [non-core] [noun]" (e.g. "Hello roger rabbit")
            DetectGreetingNameNoun();

            // Pattern 2: "Hello it is ..." at positions 0-1-2
            DetectGreetingItIs();

            // Add more pattern checks here as needed...
        }

        private static void ResetMatchFlags()
        {
            Declarations.match_greeting_name_noun = false;
            Declarations.match_greeting_it_is     = false;
            // Add reset for every future match flag here
        }

        private static void DetectGreetingNameNoun()
        {
            // Very specific rule-based trigger:
            //   • Position 0 must be exactly "Hello" (case-sensitive)
            //   • Position 1 must be classified as non-core
            //   • Position 2 must be classified as a NounObject
            if (Declarations.runtime_user_query.Count >= 3)
            {
                bool pos0_hello     = Declarations.runtime_user_query[0] == "Hello";
                bool pos1_noncore   = Declarations.runtime_query_noncore_words.Contains(Declarations.runtime_user_query[1]);
                bool pos2_noun      = Declarations.runtime_query_noun_objects.Contains(Declarations.runtime_user_query[2]);

                if (pos0_hello && pos1_noncore && pos2_noun)
                {
                    Declarations.match_greeting_name_noun = true;
                }
            }
        }

        private static void DetectGreetingItIs()
        {
            // Checks for exact sequence "Hello it is" at positions 0, 1, 2
            // "Hello" is case-sensitive, "it" and "is" are case-insensitive
            if (Declarations.runtime_user_query.Count >= 3)
            {
                bool pos0_hello = Declarations.runtime_user_query[0] == "Hello";
                bool pos1_it    = string.Equals(Declarations.runtime_user_query[1], "it",  StringComparison.OrdinalIgnoreCase);
                bool pos2_is    = string.Equals(Declarations.runtime_user_query[2], "is",  StringComparison.OrdinalIgnoreCase);

                if (pos0_hello && pos1_it && pos2_is)
                {
                    Declarations.match_greeting_it_is = true;
                }
            }
        }

        /// <summary>
        /// Example helper: sets a generic match flag based on any detected pattern.
        /// Call this after all detection (or inside individual pattern methods if needed).
        /// </summary>
        public static void SetMatchFlag()
        {
            // For now: just an example that sets a generic flag if ANY match occurred
            // You can expand this to set more specific flags or combine conditions
            Declarations.some_match_detected = 
                Declarations.match_greeting_name_noun ||
                Declarations.match_greeting_it_is;
                // || add more flags as you create them
        }
    }
}