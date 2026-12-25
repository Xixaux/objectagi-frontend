using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class SelectionLogicProcess
    {

		// TODO: Function that defines how active cognitive objects (Declarations.runtime_user_query) are added for consideration, selected, and excluded. Allocate purpose

		// TO A LIST AND "DISQUALIFYING" THOSE THAT DON'T SOLVE A PROBLEM.
		// I.E. "IF X AND Y AND NOT Y" ADDS X AND Y TO A LIST, AND BASED ON TEXT (NOT Y) REMOVES Y


        // TODO: Integrate external function that finds not, or, and, etc objects
        public static List<string> selection_candidates = new List<string>();
        public static List<string> disqualified_candidates = new List<string>();
        public static List<string> resulting_candidates = new List<string>();

        public void ObjectRoles()
        {
            
            // Ensure "Y" is in the disqualification list
            if (!disqualified_candidates.Contains("Y", StringComparer.OrdinalIgnoreCase))
            {
                disqualified_candidates.Add("Y");
            }

            // Logic to add unique items from Declarations.runtime_query_noncore_words
            foreach (var word in Declarations.runtime_query_noncore_words)
            {
                // Case-insensitive check to prevent duplicates like "y" and "Y"
                if (!selection_candidates.Contains(word, StringComparer.OrdinalIgnoreCase))
                {
                    selection_candidates.Add(word);
                }
            }

            // Perform the subtraction logic
            // StringComparer.OrdinalIgnoreCase ensures "Y" removes "y"
            var filteredResults = selection_candidates
                .Except(disqualified_candidates, StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Add the remaining items to resulting_candidates
            resulting_candidates.AddRange(filteredResults);
        }
    }
}