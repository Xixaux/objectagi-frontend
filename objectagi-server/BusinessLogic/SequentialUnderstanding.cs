using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class SequentialUnderstanding
    {
        // TODO: May need first, second, third person conversion first

        public static Dictionary<string, string> IncrementalUnderstandingCategories = new Dictionary<string, string>
        {
            // TODO: Work on and expand this area
            // TODO: Add to DER
            { "you", "identity" },
            { "are", "state" },
            { "in", "location" },
            { "the", "location adverb" },
            { "game", "noun" }
        };

        public static List<string> AggregatedUnderstanding = new List<string>();

        public void UnderstandingAggregator()
        {
            var queryTokens = Declarations.runtime_user_query;
            if (queryTokens == null || queryTokens.Count == 0)
            {
                return;
            }

            List<string> runningMeanings = new List<string>();

            foreach (string rawToken in queryTokens)
            {
                if (string.IsNullOrWhiteSpace(rawToken))
                {
                    continue;
                }

                string word = rawToken.Trim();
                if (IncrementalUnderstandingCategories.TryGetValue(word, out string category))
                {
                    runningMeanings.Add(category);
                    AggregatedUnderstanding.Add(string.Join(" ", runningMeanings));
                }
            }
        }
    }
}