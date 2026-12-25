using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class LogicRulesFramework
    {
        public static List<string> impossible_conclusions_and = new List<string>();


        public static void InferredConclusions()
        {
            /* TODO: Communicates with the QueryParsing_WordObjectRelationships 
              file to enforce logic framework rules.
            For example, if an or_operator variable identifies objects, this 
            file would dictate that because something is "a or b", it cannot be
            "a and b" It doesn't just define the rule, it identifies what that
            the runtime objects governed by that rule are 

             
			TODO: define [evaluations]

			[not evaluations]

			if X & Y
			not: X or Y

			if if
			not: when




			x could y
			not: x will y


			[could evaluations]
			*/

            // get from this variable: or_comparison_operators


            // Denotes that if word objects are in an "X or Y" relationship, they can't be in an "X and Y" relationship
            if (QueryParsing_WordObjectRelationships.or_comparison_operators != null)
            {
                impossible_conclusions_and.AddRange(QueryParsing_WordObjectRelationships.or_comparison_operators);
            }


        }
    }
}