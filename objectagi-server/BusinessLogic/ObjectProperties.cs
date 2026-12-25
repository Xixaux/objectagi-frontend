namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class ObjectProperties
    {
        // Word category lists
        public static List<string> SequenceCheck_core_the = new List<string> { "the" };
        public static List<string> SequenceCheck_core_can = new List<string> { "can" };
        public static List<string> MyStringList_noun = new List<string> { "house" };
        public static List<string> MyStringList_verb = new List<string> { "swim" };
        public static List<string> MyStringList_adverb = new List<string> { "fast" };

        // Public static flags and status for reporting
        public static bool ObjectNeededForIndexItem = false;
        public static string sequence_check_status = "No sequence evaluated yet.";

        public void ObjectRequirementsSequenceCheck()
        {
            // Reset flags and status at the start of the evaluation
            ObjectNeededForIndexItem = false;
            sequence_check_status = "No valid sequence confirmed.";

            // Ensure the query exists and has items before proceeding
            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                sequence_check_status = "Query is null or empty.";
                return;
            }

            // Loop through each index position of the runtime user query
            for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
            {
                string currentToken = Declarations.runtime_user_query[i];

                // 1. Identify the category of the word at current index [i]
                bool isThe = SequenceCheck_core_the.Contains(currentToken);
                bool isCan = SequenceCheck_core_can.Contains(currentToken);
                bool isNoun = MyStringList_noun.Contains(currentToken);
                bool isVerb = MyStringList_verb.Contains(currentToken);
                bool isAdverb = MyStringList_adverb.Contains(currentToken);

                if (isThe)
                {
                    ObjectNeededForIndexItem = true;
                }

                // 2. Look-ahead validation: check index [i + 1] safely
                int nextIndex = i + 1;
                if (nextIndex < Declarations.runtime_user_query.Count)
                {
                    string nextToken = Declarations.runtime_user_query[nextIndex];

                    // Rule Check A: If current word is a Verb (e.g., "swim"), 
                    // check if the next word is a valid Adverb (e.g., "fast")
                    if (isVerb)
                    {
                        if (MyStringList_adverb.Contains(nextToken))
                        {
                            // Confirmed: A verb was followed by an adverb in sequence.
                            sequence_check_status = $"Confirmed: Verb ('{currentToken}') followed by Adverb ('{nextToken}') at index {i} -> {nextIndex}";
                        }
                    }

                    // Rule Check B: If current word is "the", 
                    // check if the next word is a Noun (e.g., "house")
                    if (isThe)
                    {
                        if (MyStringList_noun.Contains(nextToken))
                        {
                            // Confirmed: "the" followed by a noun.
                            sequence_check_status = $"Confirmed: 'The' followed by Noun ('{nextToken}') at index {i} -> {nextIndex}";
                        }
                    }

                    // Rule Check C: Add additional transition expectations here 
                    // (e.g., Modal "can" followed by a Verb)
                    if (isCan)
                    {
                        if (MyStringList_verb.Contains(nextToken))
                        {
                            // Confirmed: "can" followed by a verb (e.g., "can swim")
                            sequence_check_status = $"Confirmed: 'Can' followed by Verb ('{nextToken}') at index {i} -> {nextIndex}";
                        }
                    }
                }
            }
        }

        public void ObjectStateEvaluation()
        {
            // TODO: Do not modify this function yet. Ignore it
        }
    }
}