using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class FunctionWords
    {
        // List to store matches where a function word points to a known subject
		// Checks every word in the user's query (Declarations.runtime_user_query).
		// If the current word is a "function word" (from the big FunctionWordSet), it looks at the next three words.

        public static List<List<string>> FunctionWordPointer = new List<List<string>>();

        private static readonly HashSet<string> FunctionWordSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "by", "has", "under", "have", "of", "from", "at", "in", "with", "than", "is", "was", "not", 
            "nothing", "everything", "something", "anything", "some", "none", "all", "either", "neither", 
            "there", "or", "could", "should", "would", "did", "will", "do", "doing", "done", "am", "can", 
            "be", "if", "else", "then", "otherwise", "though", "although", "therefore", "but", "so", 
            "because", "a", "an", "are", "the", "to", "does", "and", "every", "only", "any", "here", 
            "just", "become", "about", "after", "also", "as", "back", "come", "even", "for", "get", 
            "into", "make", "on", "other", "out", "over", "way", "never", "forever", "both", "self", 
            "go", "while", "same"
        };

        public void Grammatical()
        {
            FunctionWordPointer.Clear();

            var queryTokens = Declarations.runtime_user_query;
            var subjects = Declarations.subject_of_sentence;

            // We iterate up to Length - 3 because a subject triplet requires at least 3 words after the function word
            for (int i = 0; i < queryTokens.Count - 3; i++)
            {
                string currentWord = queryTokens[i].ToLowerInvariant();

                if (FunctionWordSet.Contains(currentWord))
                {
                    // Check if the next three words match any identified subject triplet
                    foreach (var triplet in subjects)
                    {
                        if (triplet.Count == 3 &&
                            string.Equals(queryTokens[i + 1], triplet[0], StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(queryTokens[i + 2], triplet[1], StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(queryTokens[i + 3], triplet[2], StringComparison.OrdinalIgnoreCase))
                        {
                            // Match found! The function word is followed by a subject.
                            FunctionWordPointer.Add(new List<string> { currentWord, triplet[0], triplet[1], triplet[2] });
                            
                            Declarations.ProcessOutput.Add($"DEBUG: FunctionWordPointer identified: [{currentWord}] -> [{string.Join(" ", triplet)}]");
                        }
                    }
                }
            }
        }
    }
}