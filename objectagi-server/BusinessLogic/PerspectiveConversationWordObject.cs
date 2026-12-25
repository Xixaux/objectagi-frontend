using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// Handles perspective conversion of words in the user query 
    /// (e.g. "you" ↔ "I", "I have" → "you have", "my" → "your", etc.).
    /// Creates a transformed copy of runtime_user_query in runtime_user_query_perc_conversion.
    /// </summary>
    public static class PerspectiveConversationWordObject
    {
        /// <summary>
        /// Processes runtime_user_query and generates a perspective-shifted copy in runtime_user_query_perc_conversion.
        /// </summary>
        public static void ConvertPerspective()
        {
            // Ensure the target list exists
            Declarations.runtime_user_query_perc_conversion ??= new List<string>();

            // Clear previous results
            Declarations.runtime_user_query_perc_conversion.Clear();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            var original = Declarations.runtime_user_query;
            var converted = new List<string>(original.Count);

            for (int i = 0; i < original.Count; i++)
            {
                string currentWord = original[i];
                string lowerWord = currentWord.ToLowerInvariant();

                // ====================== MULTI-WORD PHRASES FIRST ======================
                if (i < original.Count - 1)
                {
                    string nextWord = original[i + 1].ToLowerInvariant();

                    // "I have" → "you have"
                    if (lowerWord == "i" && nextWord == "have")
                    {
                        converted.Add("you");
                        converted.Add("have");
                        i++; // skip "have"
                        continue;
                    }

                    // "I am" → "you are"
                    if (lowerWord == "i" && nextWord == "am")
                    {
                        converted.Add("you");
                        converted.Add("are");
                        i++;
                        continue;
                    }

                    // "I was" → "you were"
                    if (lowerWord == "i" && nextWord == "was")
                    {
                        converted.Add("you");
                        converted.Add("were");
                        i++;
                        continue;
                    }
                }

                // ====================== SINGLE WORD REPLACEMENTS ======================
                string replacement = lowerWord switch
                {
                    // First person → Second person
                    "i"         => "you",
                    "me"        => "you",
                    "my"        => "your",
                    "mine"      => "yours",
                    "myself"    => "yourself",
                    "we"        => "you",
                    "us"        => "you",
                    "our"       => "your",
                    "ours"      => "yours",
                    "ourselves" => "yourselves",

                    // Second person → First person
                    "you"       => "I",
                    "your"      => "my",
                    "yours"     => "mine",
                    "yourself"  => "myself",
                    "yourselves"=> "ourselves",

                    _ => null
                };

                if (replacement != null)
                {
                    // Preserve original capitalization
                    if (char.IsUpper(currentWord[0]) && replacement.Length > 0)
                    {
                        replacement = char.ToUpper(replacement[0]) + replacement.Substring(1);
                    }

                    converted.Add(replacement);
                }
                // ====================== LEGACY "you" CONTAINS HANDLING ======================
                else if (currentWord.Contains("you", StringComparison.OrdinalIgnoreCase))
                {
                    // Keep original behavior for any word containing "you" (your, yourself, etc.)
                    string replaced = currentWord
                        .Replace("you", "I", StringComparison.OrdinalIgnoreCase)
                        .Replace("You", "I")
                        .Replace("YOU", "I");

                    converted.Add(replaced);
                }
                else
                {
                    // No change
                    converted.Add(currentWord);
                }
            }

            // Assign the transformed list
            Declarations.runtime_user_query_perc_conversion = converted;
        }
    }
}