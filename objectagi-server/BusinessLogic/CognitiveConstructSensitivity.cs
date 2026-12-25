namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class CognitiveConstructSensitivity
    {
		// Includes basis for the reason saying something like "i'll stab a baby" is different than "i'll stab a monster"

        public static readonly Dictionary<string, int> object_sensitivity_levels = new Dictionary<string, int>
        {
            { "baby", 1 },
            { "box",  2 },
            { "tree", 3 }
        };
 
        public void NaturalSensitivityLevels() 
        {
            _ = 1 + 1;
        }
    }
}