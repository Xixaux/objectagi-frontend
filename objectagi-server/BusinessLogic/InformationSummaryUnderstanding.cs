using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// Maintains the main idea and summarized understanding of a chain of conversation.
    /// </summary>
    public class InformationSummaryUnderstanding
    {
        // Holds the generated string of sequence markers (e.g., "1 2 3 4")
        public static string QueryDerivedSentenceMeaning = string.Empty;

        public void LinkMeaning()
        {
            // Reset the string before processing
            QueryDerivedSentenceMeaning = string.Empty;

            // SentenceCount is an int, so we check it directly
            int sentenceCount = QueryParsing_SentenceStructure.SentenceCount;

            if (sentenceCount > 0)
            {
                // Create a list of numbers from 1 to N based on the count
                // Example: If count is 4, produces { "1", "2", "3", "4" }
                List<string> markers = Enumerable.Range(1, sentenceCount)
                                                 .Select(i => i.ToString())
                                                 .ToList();

                // Join them into the static string variable
                QueryDerivedSentenceMeaning = string.Join(" ", markers);
            }
        }
    }
}