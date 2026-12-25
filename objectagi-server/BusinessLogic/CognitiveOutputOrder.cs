// todo: integrate into pipeline

namespace FrontEndObjectAGI.Server.BusinessLogic

	// Defines order of response priority (i.e. when to question something eHuman is curious about
	// vs when to answer a question, etc. When to express that something is funny versus when to question if it actually happened.
{
	public class CognitiveOutputOrder
	{
        public void OrderQueue()
        {

			// TODO: Instructions: Assign levels to cognitive items (i.e. anger, curiosity, desire [to say something], and whichever has the highest level is what is expressed, under the condition they don't have an explicit reason not to express that thing)



            _ = 1 + 1;
        }
	}
}
