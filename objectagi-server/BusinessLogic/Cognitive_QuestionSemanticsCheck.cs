namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class Cognitive_QuestionSemanticsCheck
    {
        // The appearance of word objects in a given index position determines the overall meaning of the query
        
        // Maps question words to their semantic role/category
        public static readonly Dictionary<string, string> QuestionWordRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            ["what"]  = "definition",
            ["where"] = "location",
            ["when"]  = "event_marker",
            ["why"]   = "reason",
            ["how"]   = "method"
        };

        /// <summary>
        /// Scans the runtime_user_query word by word and reports which semantic roles 
        /// (if any) appear and at which index positions.
        /// Results are added to Declarations.ProcessOutput for debugging/reporting.
        /// </summary>
        public static void DetectQuestionSemantics()
        {
            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                Declarations.ProcessOutput.Add("DEBUG: runtime_user_query is empty or null - no question semantics to detect");
                return;
            }

            Declarations.ProcessOutput.Add("DEBUG: Starting question semantics detection...");

            bool foundAny = false;

            for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
            {
                string word = Declarations.runtime_user_query[i];
                string lowerWord = word.ToLowerInvariant();

                if (QuestionWordRoles.TryGetValue(lowerWord, out string role))
                {
                    string message = $"{role} found at index {i} (word: '{word}')";
                    Declarations.ProcessOutput.Add(message);
                    foundAny = true;
                }
            }

            if (!foundAny)
            {
                Declarations.ProcessOutput.Add("DEBUG: No question words (what/where/when/why/how) found in the query");
            }

            Declarations.ProcessOutput.Add("DEBUG: Question semantics detection complete");
        }
    }
}