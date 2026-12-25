using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // (!) Determines what parts of a user query require memory recall, and what types, vs "mechanical" algorithmic reasoning

    /*
       Parametric Memory (Memory-Dependent): This is knowledge stored directly within the model's weights from its training data (like knowing historical facts, personal history, or trivia). A prompt like "Where were you yesterday?" or "What happened in 1776?" requires retrieving stored facts.

       In-Context / Algorithmic Reasoning (Reasoning-Dependent): This requires processing information provided directly in the prompt or applying logic and math rules on the fly. A prompt like "What is 2 + 2?" or solving a complex logic puzzle relies on active computational reasoning rather than looking up a memorized answer.

       Recall / Retrieval: Accessing stored information from your long-term memory (either semantic memory for facts or episodic memory for personal experiences, like where you were yesterday).

       Fluid Intelligence / Working Memory Processing: Using logic, pattern recognition, and working memory manipulation to derive an answer without needing prior stored facts.

       Semantic Fact Retrieval: Accessing explicit conceptual knowledge, definitions, and objective facts from a knowledge base independent of personal experience.

       Contextual History: Accessing localized conversational or session-based tracking to resolve references tied directly to the immediate interaction timeline.
   */

    public class CognitiveParser
    {
        // 1. Physical / Episodic Memory Routing
        public static List<string> IndexedPhysicalObjects = new List<string> { "soccer ball", "penguin", "chalkboard", "laptop", "coffee mug", "desk", "headset", "backpack", "notebook", "pencil" };
        public static bool PhysicalObjectReference_Memory = false;

        // 2. Arithmetic / Algorithmic Reasoning Routing
        public static List<string> IndexedIntegerObjects = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "+", "-", "/", "*", "=" };
        public static bool ArithmeticObjectReference_Memory = false;

        // 3. Parametric Memory Routing (Historical / Trivia)
        public static List<string> IndexedParametricObjects = new List<string> { "1776", "1984", "2000", "history", "antiquity", "past", "origin", "era", "century", "decade" };
        public static bool ParametricReference_Memory = false;

        // 4. Semantic Fact Retrieval Routing (Definitions / Concepts)
        public static List<string> IndexedSemanticObjects = new List<string> { "entropy", "algorithm", "protocol", "syntax", "schema", "variable", "function", "compile", "runtime", "database" };
        public static bool SemanticFactReference_Memory = false;

        // 5. Contextual History Routing (Session / Dialogue tracking)
        public static List<string> IndexedContextualObjects = new List<string> { "discussion", "session", "chat", "topic", "notes", "plan", "history", "dialogue", "prompt", "log" };
        public static bool ContextualHistoryReference_Memory = false;

        public void TypeAllocation()
        {
            PhysicalObjectReference_Memory = false;
            ArithmeticObjectReference_Memory = false;
            ParametricReference_Memory = false;
            SemanticFactReference_Memory = false;
            ContextualHistoryReference_Memory = false;

            if (Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count > 0)
            {
                string queryLower = string.Join(" ", Declarations.runtime_user_query).ToLower();

                // Check Physical Objects
                foreach (string obj in IndexedPhysicalObjects)
                {
                    string targetPhrase = string.Join(" ", new[] { "did", "you", "see", "a", obj.ToLower() });
                    if (queryLower.Contains(targetPhrase))
                    {
                        PhysicalObjectReference_Memory = true;
                        break;
                    }
                }

                // Check Arithmetic Objects
                foreach (string intObj in IndexedIntegerObjects)
                {
                    string targetPhrase = string.Join(" ", new[] { "what", "is", intObj });
                    if (queryLower.Contains(targetPhrase))
                    {
                        ArithmeticObjectReference_Memory = true;
                        break;
                    }
                }

                // Check Parametric Memory
                foreach (string paramObj in IndexedParametricObjects)
                {
                    string targetPhrase = string.Join(" ", new[] { "what", "happened", "in", paramObj.ToLower() });
                    if (queryLower.Contains(targetPhrase))
                    {
                        ParametricReference_Memory = true;
                        break;
                    }
                }

                // Check Semantic Fact Retrieval
                foreach (string semObj in IndexedSemanticObjects)
                {
                    string targetPhrase = string.Join(" ", new[] { "define", "the", "term", semObj.ToLower() });
                    if (queryLower.Contains(targetPhrase))
                    {
                        SemanticFactReference_Memory = true;
                        break;
                    }
                }

                // Check Contextual History
                foreach (string ctxObj in IndexedContextualObjects)
                {
                    string targetPhrase = string.Join(" ", new[] { "recall", "our", "previous", ctxObj.ToLower() });
                    if (queryLower.Contains(targetPhrase))
                    {
                        ContextualHistoryReference_Memory = true;
                        break;
                    }
                }
            }
        }
    }
}