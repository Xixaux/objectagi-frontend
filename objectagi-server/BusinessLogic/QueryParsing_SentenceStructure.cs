namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryParsing_SentenceStructure
    {
        public static List<string> query_sentence_set = new List<string>();

        // Only counts actual "." tokens
        public static int query_period_count { get; private set; } = 0;

        // Counts actual sentence boundaries (., !, ?)
        public static int sentence_boundary_count { get; private set; } = 0;

        // Number of unique sentences produced
        public static int SentenceCount { get; private set; } = 0;

        public void CognitiveSentenceRecognition()
        {
            query_sentence_set.Clear();
            query_period_count = 0;
            sentence_boundary_count = 0;
            SentenceCount = 0;

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            var uniqueSentences = new HashSet<string>();
            string currentSentence = "";

            foreach (string token in Declarations.runtime_user_query)
            {
                // Programmatic Logic: Identify structural boundaries using normalized punctuation tokens.
                // Because InitialQueryOperations isolates punctuation from words, these tokens 
                // act as clean 'stop' markers for building the query_sentence_set.
                if (token is "." or "!" or "?")
                {
                    sentence_boundary_count++;

                    if (token == ".")
                    {
                        query_period_count++;
                    }

                    if (!string.IsNullOrWhiteSpace(currentSentence))
                    {
                        string sentence = currentSentence.Trim();
                        
                        // Add only unique sentences to avoid redundant processing 
                        // in the subject-triplet detection loops.
                        if (uniqueSentences.Add(sentence))
                        {
                            query_sentence_set.Add(sentence);
                        }
                    }
                    currentSentence = "";
                }
                else
                {
                    // Accumulate tokens into a clean sentence string.
                    // Words here are guaranteed to contain letters due to the 
                    // earlier Letter Check filter in the classification step.
                    if (currentSentence.Length > 0)
                        currentSentence += " ";
                    
                    currentSentence += token;
                }
            }

            // Final sentence handling: capture any remaining tokens that did 
            // not end with a formal punctuation marker.
            if (!string.IsNullOrWhiteSpace(currentSentence))
            {
                string sentence = currentSentence.Trim();
                if (uniqueSentences.Add(sentence))
                {
                    query_sentence_set.Add(sentence);
                }
            }

            SentenceCount = query_sentence_set.Count;
        }
    }
}