using System;
using System.Collections.Generic;
using System.Linq;

/* * ============================================================================
 * LOGIC SYSTEM OVERVIEW:
 * This system allows you to create "Rules" that define a relationship between 
 * a set of Inputs and a set of Outputs.
 *
 * HOW IT WORKS:
 * 1. Define: You provide a list of strings (e.g., Colors).
 * 2. Tether: The system assigns an ID (index) to each input and each output.
 * 3. Save: This relationship is saved as a "Rule" in a Library.
 * 4. Execute: You can feed NEW data into the system, call a Rule ID, and 
 * the system "translates" the input into the corresponding output 
 * based on those matching IDs.
 * ============================================================================
 */

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// The Data Model for a Rule. 
    /// Think of this as a "Snapshot" of a specific logic configuration.
    /// 
    /// To create a rule that is saved and ready for use, yes, those are the only three specific points of intervention required by the user:

    /// 1. Define Inputs: Add strings to InputObjectsList.
    /// 2. Define Outputs: Add strings to OutputObjectsList.
    /// 3. Label & Save: Provide a numeric ID to SaveCurrentAsRule(ID).
    /// </summary>

    public class InputOutputRule
    {
        public int RuleId { get; set; }
        // These store the actual tethered relationships (e.g., "Red" = 0)
        public List<KeyValuePair<string, int>> Inputs { get; set; } = new List<KeyValuePair<string, int>>();
        public List<KeyValuePair<string, int>> Outputs { get; set; } = new List<KeyValuePair<string, int>>();
    }

    public class InputOutputRegistry
    {
        // WORKBENCH LISTS: Used to build and prep data before saving a rule
        public static List<string> InputObjectsList = new List<string>();
        public static List<string> OutputObjectsList = new List<string>();

        // ACTIVE RULE LISTS: These hold the currently "loaded" logic in memory
        public static List<KeyValuePair<string, int>> InputListRule = new List<KeyValuePair<string, int>>();
        public static List<KeyValuePair<string, int>> OutputListRule = new List<KeyValuePair<string, int>>();

        // STORAGE: The "File Cabinet" where all saved LogicRules are kept
        public static List<InputOutputRule> RuleLibrary = new List<InputOutputRule>();

        // INTERACTION LISTS: This is where you put data you want the system to process
        public static List<string> user_list_input = new List<string>();  // Put your "Questions" here
        public static List<string> user_list_output = new List<string>(); // The "Answers" appear here

        /// <summary>
        /// PIPELINE METHOD: Runs the entire process in one call to match the architectural style.
        /// </summary>
        public void RunLogicPipeline()
        {
            // 1. Setup the rules
            GeneralLogicExecution();

            // 2. Feed test data into the INPUT only
            user_list_input.Clear();
            user_list_input.Add("ded");
            user_list_input.Add("Greden");
            user_list_input.Add("due");

            // 3. Execute the rule logic. 
            // This will AUTOMATICALLY fill user_list_output with the defined output bundle.
            ApplyRule(101);
        }

        /// <summary>
        /// STEP 1: INITIALIZATION
        /// This method demonstrates how to set up the system and define Rule 101.
        /// </summary>
        public void GeneralLogicExecution() 
        {
            // Reset the workbench
            InputObjectsList.Clear();
            OutputObjectsList.Clear();

            // (!) To create a rule using this logic, you must provide both the Input set and the Output set.
            // Define the logic: Red maps to Cyan, Green to Magenta, etc.
            InputObjectsList.AddRange(new[] { "if", "Green", "Blue" });
            OutputObjectsList.AddRange(new[] { "Cyan", "Magenta", "Yellow", "Black" });

            // Assign IDs to these items so they are "tethered" by their position
            SynchronizeLists();

            // The user manually types the ID number inside the parentheses here
            // Permanently save this tethered state into the Library as Rule 101
            SaveCurrentAsRule(101);
        }

        /// <summary>
        /// STEP 2: EXECUTION (The Engine)
        /// Transaction Logic: If the input requirements are met, the entire output bundle is returned.
        /// </summary>
        public void ApplyRule(int ruleId)
        {
            var rule = RuleLibrary.Find(r => r.RuleId == ruleId);
            if (rule == null) return;

            user_list_output.Clear();

            // Verify if the user has provided all necessary input items for this specific transaction
            bool isTransactionValid = true;
            foreach (var requiredInput in rule.Inputs)
            {
                if (!user_list_input.Contains(requiredInput.Key))
                {
                    isTransactionValid = false;
                    break;
                }
            }

            // If the input "payment" matches the rule, provide the full output "bundle"
            if (isTransactionValid)
            {
                foreach (var outputItem in rule.Outputs)
                {
                    user_list_output.Add(outputItem.Key);
                }
            }
        }

        /// <summary>
        /// EXPLANATION TOOL
        /// Translates the code-logic back into a human-readable sentence.
        /// </summary>
        public void DescribeRule(int ruleId)
        {
            var rule = RuleLibrary.Find(r => r.RuleId == ruleId);
            if (rule != null)
            {
                string inputs = string.Join(", ", rule.Inputs.Select(i => i.Key));
                string outputs = string.Join(", ", rule.Outputs.Select(o => o.Key));
                
                Console.WriteLine($"--- Rule {ruleId} Definition ---");
                Console.WriteLine($"If the system sees: {inputs}");
                Console.WriteLine($"It will output: {outputs}");
                Console.WriteLine("--------------------------------");
            }
        }

        public void SynchronizeLists()
        {
            InputListRule.Clear();
            OutputListRule.Clear();
            for (int i = 0; i < InputObjectsList.Count; i++)
                InputListRule.Add(new KeyValuePair<string, int>(InputObjectsList[i], i));

            for (int i = 0; i < OutputObjectsList.Count; i++)
                OutputListRule.Add(new KeyValuePair<string, int>(OutputObjectsList[i], i));
        }

        public void SaveCurrentAsRule(int id)
        {
            InputOutputRule newRule = new InputOutputRule
            {
                RuleId = id,
                Inputs = new List<KeyValuePair<string, int>>(InputListRule),
                Outputs = new List<KeyValuePair<string, int>>(OutputListRule)
            };
            RuleLibrary.Add(newRule);
        }

        public void LoadRule(int id)
        {
            var rule = RuleLibrary.Find(r => r.RuleId == id);
            if (rule != null)
            {
                InputListRule = new List<KeyValuePair<string, int>>(rule.Inputs);
                OutputListRule = new List<KeyValuePair<string, int>>(rule.Outputs);
            }
        }
    }
}