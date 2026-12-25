using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryParsing_CategoricalMeaning
    {
        // Static Storage for Relationship Mapping and Assessments
        public static List<KeyValuePair<string, int>> HasAObjects = new();
        public static List<KeyValuePair<string, int>> IsAObjects = new();
        public static List<KeyValuePair<string, int>> PossibilityAssessmentObjects = new();

        public void DerivedMeaning()
        {
            // Identifies the comprehensive meaning of a query 
            // (i.e. "why are you here" invokes reason, state, identify, location)
            _ = 1 + 1;
        }

        public void HasA()
        {
            HasAObjects.Clear();

            // Iterate through the query to find the sequence ("has" OR "have") + "a"
            // We stop 2 items before the end to ensure there is room for "a" and a following word
            for (int i = 0; i < Declarations.runtime_user_query.Count - 2; i++)
            {
                string currentWord = Declarations.runtime_user_query[i]?.ToLower();
                string nextWord = Declarations.runtime_user_query[i + 1]?.ToLower();

                // Check for either "has" or "have" followed by "a"
                if ((currentWord == "has" || currentWord == "have") && nextWord == "a")
                {
                    // The target object is the word following "a"
                    int objectIndex = i + 2;
                    string targetObject = Declarations.runtime_user_query[objectIndex];

                    HasAObjects.Add(new KeyValuePair<string, int>(targetObject, objectIndex));
                }
            }
        }

		public void IsA()
		{
			IsAObjects.Clear();

			// Iterate through the query to find the sequence "is" + "a"
			for (int i = 0; i < Declarations.runtime_user_query.Count - 2; i++)
			{
				string currentWord = Declarations.runtime_user_query[i]?.ToLower();
				string nextWord = Declarations.runtime_user_query[i + 1]?.ToLower();

				if (currentWord == "is" && nextWord == "a")
				{
					// Capture the word following the "a"
					int objectIndex = i + 2;
					string targetObject = Declarations.runtime_user_query[objectIndex];

					IsAObjects.Add(new KeyValuePair<string, int>(targetObject, objectIndex));
				}
			}
		}

		public void PossibilityAssessment()
		{
			PossibilityAssessmentObjects.Clear();

			// Iterate through the query to find sequences: "could be", "it could", "it might"
			for (int i = 0; i < Declarations.runtime_user_query.Count - 2; i++)
			{
				string word1 = Declarations.runtime_user_query[i]?.ToLower();
				string word2 = Declarations.runtime_user_query[i + 1]?.ToLower();

				bool isMatch = false;

				// Sequence 1: "could" + "be"
				if (word1 == "could" && word2 == "be") isMatch = true;
                
				// Sequence 2: "it" + "could"
				else if (word1 == "it" && word2 == "could") isMatch = true;

				// Sequence 3: "it" + "might"
				else if (word1 == "it" && word2 == "might") isMatch = true;

				if (isMatch)
				{
					// Capture the word following the two-word sequence
					int objectIndex = i + 2;
					string targetObject = Declarations.runtime_user_query[objectIndex];

					PossibilityAssessmentObjects.Add(new KeyValuePair<string, int>(targetObject, objectIndex));
				}
			}
		}
    }
}