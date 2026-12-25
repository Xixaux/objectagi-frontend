namespace FrontEndObjectAGI.Server.BusinessLogic
{

    /// <summary>
    /// Early experimental CognitiveController for basic natural language pattern detection.
    /// 
    /// This class takes a tokenized user query and uses simple keyword matching to identify 
    /// cognitive patterns (past events, identity references, cognitive verbs like "think/know").
    /// It then maps detected patterns into a sequence of cognitive actions and generates 
    /// executable command directives.
    /// 
    /// Current implementation is minimal and hardcoded. It demonstrates the initial concept 
    /// of converting word/token objects into structured command directives for further 
    /// reasoning or execution.
    /// 
    /// Intended as a lightweight foundation for intent/cognitive analysis.
    /// </summary>
	/// 

    public class CognitiveController
    {
        // 1. Data Definitions
        public static string ActionableUserQuery = string.Join(",", 
            "did", "you", "think", "choosing", "to", "flip", "the", "blue", "box", 
            "would", "empty", "out", "all", "of", "its", "contents", "or", "did", 
            "you", "know", "the", "heavy", "objects", "were", "glued", "down");

        public static System.Collections.Generic.List<string> SubjectOfSentences = new System.Collections.Generic.List<string>
        {
            "choosing to flip the blue box would empty out all of its contents",
            "the heavy objects were glued down"
        };

        public static System.Collections.Generic.List<string> CognitiveActionSummaryItem = new System.Collections.Generic.List<string>();
        
        // Declaring the execution command list as requested
        public static System.Collections.Generic.List<string> ActionExecuteCommand = new System.Collections.Generic.List<string>();

        // 2. Reference Lists for Search
        private static System.Collections.Generic.List<string> GeneralActionReference = new System.Collections.Generic.List<string> 
        { 
            "did", "do", "does", "doing" 
        };

        private static System.Collections.Generic.List<string> GeneralCognitiveActions = new System.Collections.Generic.List<string>
        {
            "think", "know", "wonder", "guess"
        };

        private static System.Collections.Generic.List<string> GeneralIdentityReference = new System.Collections.Generic.List<string>
        {
            "you", "i", "me", "we"
        };

        // 3. Status Objects (Bools)
        private static bool PastEventObject = false;
        private static bool SelectionObject = false;
        private static bool CognitiveActionObject = false;
        private static bool WeightObject = false;
        private static bool IdentityObject = false;

        // 4. Logic Execution
        public void MasterSelfExecution()
        {
            // Reset lists to prevent duplication on multiple runs
            CognitiveActionSummaryItem.Clear();
            ActionExecuteCommand.Clear();

            string[] items = ActionableUserQuery.Split(',');

            foreach (string item in items)
            {
                if (GeneralActionReference.Contains(item))
                {
                    PastEventObject = true;
                }
                if (item == "all")
                {
                    SelectionObject = true;
                }
                if (GeneralCognitiveActions.Contains(item))
                {
                    CognitiveActionObject = true;
                }
                if (item == "heavy")
                {
                    WeightObject = true;
                }
                if (GeneralIdentityReference.Contains(item))
                {
                    IdentityObject = true;
                }
            }

            ObjectActionAssessment();
        }

        // 5. Specialized Logic (Assessment)
        public static void ObjectActionAssessment()
        {
            // Past Event Check
            if (PastEventObject == true && GeneralActionReference.Contains("did"))
            {
                CognitiveActionSummaryItem.Add("SearchPast");
            }

            // Identity Check
            if (IdentityObject == true && GeneralIdentityReference.Contains("you"))
            {
                CognitiveActionSummaryItem.Add("SelectIdentifier");
            }

            // Cognitive Action Check
            if (CognitiveActionObject == true && GeneralCognitiveActions.Contains("think"))
            {
                CognitiveActionSummaryItem.Add("AnalyzeThought");
            }

            // DNA of Execution: Positional binding logic
            if (CognitiveActionSummaryItem.Count >= 3)
            {
                bool isMatch = CognitiveActionSummaryItem[0] == "SearchPast" &&
                               CognitiveActionSummaryItem[1] == "SelectIdentifier" &&
                               CognitiveActionSummaryItem[2] == "AnalyzeThought";

                if (isMatch)
                {
                    ActionExecuteCommand.Add("SELECT CoreDefinition FROM ThingRegistry WHERE ThingName = ThingName");
                }
            }
        }
    }
}