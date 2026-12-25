namespace FrontEndObjectAGI.Server.BusinessLogic
{

	// TODO: Consider the possibility of using this file as a pipeline to retain all the query parsing conclusions to manage a collective conclusion. If this file is not suitable for that purpose, create one

    public class QueryConclusionExtraction
    {
        // potential conclusions must be cross-referenced with memory and personal understanding 
        // before they are believed to be conclusive
        public List<string> potential_conclusions = new List<string>();

        /// <summary>
        /// Facilitates the extraction of foundation and introductory conclusions 
        /// that can be drawn from a query. 
        /// Note this function may evolve to be based on perceptions, not just 
        /// text queries from the user
		/// 
		/// 
        /// </summary>
		/// 

		/* Examples:
		 * Query: this chapter is closing. a new one is beginning

		conclusions:
		there is another chapter
		there are more than one chapter



		Query: Im at the beach

		person is probably hot
		person problem is on sand
		person may have sand all over them
		person will likely need a shower
		*/

        public void PerceptionConclusions()
        {
            potential_conclusions.Clear();

            if (Declarations.runtime_user_query == null || 
                Declarations.runtime_user_query.Count < 3)
            {
                return;
            }

            if (Declarations.runtime_query_noun_objects == null || 
                Declarations.runtime_query_noun_objects.Count == 0)
            {
                return;
            }

            var words = Declarations.runtime_user_query;
            int n = words.Count;

            for (int i = 0; i < n - 2; i++)   // -2 because we need 3 tokens
            {
                string w0 = words[i].ToLowerInvariant().Trim();
                string w1 = words[i + 1].ToLowerInvariant().Trim();
                string w2 = words[i + 2].ToLowerInvariant().Trim();

                // Rule 1: "the" + noun
                if (w0 == "the" && 
                    Declarations.runtime_query_noun_objects.Contains(w2))
                {
                    string phrase = $"{words[i]} {words[i + 1]}";
                    potential_conclusions.Add($"{phrase} exists");
                }

                // Rule 2: "a" + noun
                if (w0 == "a" && 
                    Declarations.runtime_query_noun_objects.Contains(w2))
                {
                    string phrase = $"{words[i]} {words[i + 1]}";
                    potential_conclusions.Add($"there is more than one {phrase}");
                }

                // Rule 3: "this" + noun
                if (w0 == "this" && 
                    Declarations.runtime_query_noun_objects.Contains(w2))
                {
                    string phrase = $"{words[i]} {words[i + 1]}";
                    potential_conclusions.Add($"{phrase} is in the users possession");
                }

                // New Rule 4: "where" "is" + noun → location question
                if (w0 == "where" && 
                    w1 == "is" && 
                    Declarations.runtime_query_noun_objects.Contains(w2))
                {
                    // Using only the noun part, with original casing
                    string noun = words[i + 2];
                    potential_conclusions.Add($"{noun} is in a location");
                }
            }
        }
    }
}