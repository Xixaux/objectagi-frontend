using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class DecisionSelection
    {
        // eHumans are presented with an update choice selection set at each increment
        public static string active_euniverse_increment;

        public static string eHumanSelectedDecision = null;

        public static List<string> increment_choice_set = new List<string>(); 
 
        /// <summary>
        /// Updates the active increment string and rotates the available choices 
        /// based on the current value of eUniverseProgression.nextIncrement.
        /// </summary>
        public void ActiveIncrementChoiceSet()
        {
            // 1. Sync the global static string from the progression logic
            active_euniverse_increment = eUniverseProgression.nextIncrement.ToString();

            // 2. Define the base set of 9 colors
            List<string> baseColors = new List<string> 
            { 
                "Red", "Orange", "Yellow", "Green", "Blue", 
                "Indigo", "Violet", "Crimson", "Azure" 
            };

            // 3. Clear existing choices to prevent accumulation
            increment_choice_set.Clear();

            // 4. Calculate rotation offset using modulo
            int offset = eUniverseProgression.nextIncrement % baseColors.Count;

            // 5. Populate the global list with the rotated sequence
            for (int i = 0; i < baseColors.Count; i++)
            {
                int rotatedIndex = (i + offset) % baseColors.Count;
                increment_choice_set.Add(baseColors[rotatedIndex]);
            }
        }
    }
}