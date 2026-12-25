using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class GeneralReasoningOperations
    {
        // Think LAMBDA, you want to get to the core framework for how operations begin and are unfolded

        // This function works by constructing dynamically existing framework structures to process thought such as processing hierarchies, order, substitution, and other [core functions]. Think of it like not having hardcoded functions, but having a rule to dynamically generate functions themselves etc.
        public static List<string> ComputationSourcePerceptionObject = new List<string> { };

        public static KeyValuePair<int, string> TargetOperation = 
            new KeyValuePair<int, string>(0, "AddAction"); // Change values as needed

        // ==================== RANGE OPERATION FRAMEWORK (Core Structure) ====================

        /// <summary>
        /// Represents a range + operation pair. This is the foundation for dynamic thought processing.
        /// </summary>
        public class RangeOperation
        {
            public int StartIndex { get; set; }
            public int EndIndex { get; set; }        // Inclusive
            public string Operation { get; set; }

            public RangeOperation(int start, int end, string operation)
            {
                StartIndex = start;
                EndIndex = end;
                Operation = operation;
            }

            public int Length => EndIndex - StartIndex + 1;
        }

        /// <summary>
        /// Main engine: Applies range-based operations to the perception list
        /// </summary>
        public void ApplyRangeOperations(List<RangeOperation> operations)
        {
            foreach (var op in operations)
            {
                if (op.StartIndex < 0 || op.EndIndex >= ComputationSourcePerceptionObject.Count || op.StartIndex > op.EndIndex)
                {
                    throw new ArgumentException($"Invalid range: [{op.StartIndex}-{op.EndIndex}]");
                }

                Console.WriteLine($"[Thought Engine] Applying '{op.Operation}' on range [{op.StartIndex}-{op.EndIndex}]");

                switch (op.Operation.ToUpperInvariant())
                {
                    case "ADD":
                        ApplyAdd(op);
                        break;

                    case "MULTIPLY":
                        ApplyMultiply(op);
                        break;

                    case "COMPARE":
                        ApplyCompare(op);
                        break;

                    case "DELETE":
                        ApplyDelete(op);
                        break;

                    default:
                        Console.WriteLine($"[Warning] Operation '{op.Operation}' not yet implemented.");
                        break;
                }
            }
        }

        private void ApplyAdd(RangeOperation op)
        {
            int sum = 0;
            for (int i = op.StartIndex; i <= op.EndIndex; i++)
            {
                if (int.TryParse(ComputationSourcePerceptionObject[i], out int num))
                    sum += num;
            }
            Console.WriteLine($"[ADD Result] Sum = {sum}");
        }

        private void ApplyMultiply(RangeOperation op)
        {
            int product = 1;
            for (int i = op.StartIndex; i <= op.EndIndex; i++)
            {
                if (int.TryParse(ComputationSourcePerceptionObject[i], out int num))
                    product *= num;
            }
            Console.WriteLine($"[MULTIPLY Result] Product = {product}");
        }

        private void ApplyCompare(RangeOperation op)
        {
            // Basic max example - expandable
            int max = int.MinValue;
            for (int i = op.StartIndex; i <= op.EndIndex; i++)
            {
                if (int.TryParse(ComputationSourcePerceptionObject[i], out int num) && num > max)
                    max = num;
            }
            Console.WriteLine($"[COMPARE Result] Max in range = {max}");
        }

        private void ApplyDelete(RangeOperation op)
        {
            for (int i = op.EndIndex; i >= op.StartIndex; i--)
            {
                ComputationSourcePerceptionObject.RemoveAt(i);
            }
            Console.WriteLine($"[DELETE] Removed range [{op.StartIndex}-{op.EndIndex}]");
        }

        // ==================== YOUR ORIGINAL METHODS ====================

        public void ActiveLogicExpression()
        {	
            // (!) The item in thought
            ComputationSourcePerceptionObject.Clear();
            ComputationSourcePerceptionObject.Add("4");
            ComputationSourcePerceptionObject.Add("3");
            ComputationSourcePerceptionObject.Add("1");
            ComputationSourcePerceptionObject.Add("carrot");
            ComputationSourcePerceptionObject.Add("ninety");
            ComputationSourcePerceptionObject.Add("trucks");

            // ==================== RANGE OPERATIONS ====================
            var operations = new List<RangeOperation>
            {
                new RangeOperation(0, 2, "Add")        // Your requested example: indices 0-2 → Add
                // Add more operations here as needed
            };

            ApplyRangeOperations(operations);
        }

        /*
        Prioritize these categorioes in this order 

        1. basic math (subtract, multiply, divide) + quick wins, reuse plus pattern 
        2. comparisons (>, <, 2, s) extend your if chain 
        3. logic gates (and, or, not, xor) positional tagging shines here 
        4. actions (move, create, destroy) start simple 
        5. movement (speed, direction, duration) + rich traits 

        * Top level words take longer to process. In the example above, the words "devise a strategy" contains very broad terms which more processing power. So from a mechanical sense this would prompt an action to search the hierarchy tree of devise, and also call the function that takes actions words to output a actions to execute. thats how it'll know how to "devise a strategy"

        Register new items, then define all their required properties, which are dynamically available 
            based on previously created registered objects that are being used
        */

        // TODO: You have to define a framework of thought and test it with concepts/objects added

        public void ReasoningSchema()
        {

            _ = 1 + 1;

            // (!) INVOKE THE CONCLUSIONS OF THE 'QueryParsing' FILES AS THE BASIS FOR GENERAL INTELLIGENCE. PERFORM CONDITIONAL LOGIC ON THE BASIS OF OUTCOMES

            // todo: this function

            // Example call:
            // ActiveLogicExpression();
        }
    }
}