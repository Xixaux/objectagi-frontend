namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class ContextIdentification
    {
        public void IdentifyReferences() 
        {
 
			/* Context Examples:
			
			With different contexts → the meaning flips completely:
			Hunting / nature context
			"I was walking by the pond and I saw her duck."
			→ She owns a duck and it was swimming around / I literally watched her pet duck waddling.

			Restaurant / cooking context
			"The plate came out, and I saw her duck."
			→ The woman at the next table had ordered duck (the food) and it just arrived.

			Sudden movement context
			"The ball was flying straight at her face and I saw her duck."
			→ She quickly bent down to avoid being hit (duck = verb: to lower the head/body suddenly).
			Childish / funny context kids love

			Kid telling a story:
			"And then Grandma came in… and I saw her duck!"
			→ Grandma walked in… and there was literally a duck following her / sitting on her head / wearing her glasses.

			ACTION: Create function/file dedicated to identifying context
			ACTION: Create function dedicated to identify when current dialouge is satisfied by context

			I say to ai: should we launch?
			scenario 1: ai understands that launching a business is what is meant, based on previous convo
			scenario 2: ai just goes with the technically meaning and says, "launch what?"			 
			 
			Example Logic (Defines the Logic of Destructive Dilemma):
			// Defines the Logic of Destructive Dilemma
			// if i am running i am happy
			// if i am sleeping i am dreaming
			// i am not happy or i am not dreaming
			// conclusion: i am not running or i am not sleeping

			ARCHITECTURAL IMPORTANCE IS THAT EVERYTHING ABOUT THOSE STATEMENTS IS PROCESSED IN MULTIPLE CONTEXTS (if AI recognizes it as context, if AI knows its about logic, if AI thinks its just a collection of facts to store

			Context is essentially based on "Mode" of thought AI is in

			 */


            // Use functions from main SQLBuilder file
            _ = 1 + 1;
        }
    }
}