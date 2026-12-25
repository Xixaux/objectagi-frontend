using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

	// NOTE TO DEVELOPERS REGARDING MULTIPLE SUBJECTS:
	// Although 'subject_of_sentence_string' flattens all matches into a single string for display, 
	// 'Declarations.subject_of_sentence' remains a List of Lists. 
	//
	// This preserves each (NC + C + NC) triplet as a distinct entity. To process multiple 
	// subjects independently, iterate through the List by index or foreach loop rather 
	// than parsing the flattened string.

	// "TODO: expand subject of sentence parsing to more than a non_core+core+non_core sequence"

    public class QueryParsing_SubjectOfSentence
    {
        public void ParseUserQuery()
        {
            Declarations.subject_of_sentence.Clear();
            Declarations.subject_of_sentence_string = string.Empty;

            // Core words — master list
            var coreSet = new HashSet<string>(
                Declarations.core_words.Select(w => w.ToLowerInvariant()),
                StringComparer.OrdinalIgnoreCase
            );

            // Non-core words — cleaning out punctuation tokens to ensure clean matches.
            // This acts as a secondary filter to ensure standalone symbols never 
            // trigger the 'Subject' pattern.
            var nonCoreSet = new HashSet<string>(
                Declarations.runtime_query_noncore_words
                    .Select(w => w.ToLowerInvariant().Trim())
                    .Where(w => !string.IsNullOrWhiteSpace(w) && !".!?".Contains(w)), 
                StringComparer.OrdinalIgnoreCase
            );

            var foundPhrases = new List<string>();

            Declarations.ProcessOutput.Add("DEBUG: Subject pattern detection started (per-sentence)");

            int sentenceIndex = 0;
            foreach (string sentence in QueryParsing_SentenceStructure.query_sentence_set)
            {
                sentenceIndex++;
                
                // Split by space and clean any extra whitespace
                string[] sentenceWords = sentence.Split(
                    new[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                );

                if (sentenceWords.Length < 3)
                {
                    Declarations.ProcessOutput.Add($"DEBUG: Sentence {sentenceIndex} too short → skipped");
                    continue;
                }

                // ────────────────────────────────────────────────────────────────
                // Sliding Window Search
                // Pattern: [Non-Core Word] + [Core Word] + [Non-Core Word]
                // ────────────────────────────────────────────────────────────────
                for (int i = 0; i < sentenceWords.Length - 2; i++)
                {
                    // Extract triplet
                    string w1 = sentenceWords[i].Trim();
                    string w2 = sentenceWords[i + 1].Trim();
                    string w3 = sentenceWords[i + 2].Trim();

                    string lower1 = w1.ToLowerInvariant();
                    string lower2 = w2.ToLowerInvariant();
                    string lower3 = w3.ToLowerInvariant();

                    // Logic: A 'Subject' is defined as a non-core entity linked by 
                    // a core word to a non-core descriptor or object.
                    // Example: "town" (NC) + "is" (C) + "exciting" (NC)
                    bool isNonCore1 = nonCoreSet.Contains(lower1);
                    bool isCore2    = coreSet.Contains(lower2);
                    bool isNonCore3 = nonCoreSet.Contains(lower3);

                    Declarations.ProcessOutput.Add(
                        $"DEBUG triplet [sent {sentenceIndex}, pos {i}]: '{w1}'({isNonCore1}) '{w2}'({isCore2}) '{w3}'({isNonCore3})"
                    );

                    if (isNonCore1 && isCore2 && isNonCore3)
                    {
                        // Match confirmed: The system has identified a valid AGI subject triplet.
                        Declarations.ProcessOutput.Add($"DEBUG: MATCH FOUND: {w1} {w2} {w3}");

                        var subjectGroup = new List<string> { w1, w2, w3 };
                        Declarations.subject_of_sentence.Add(subjectGroup);

                        string phrase = string.Join(" ", subjectGroup);
                        foundPhrases.Add(phrase);
                    }
                }
            }

            if (foundPhrases.Count > 0)
            {
                Declarations.subject_of_sentence_string = string.Join(" | ", foundPhrases);
            }

            Declarations.ProcessOutput.Add("DEBUG: Subject pattern detection finished");
        }
    }
}