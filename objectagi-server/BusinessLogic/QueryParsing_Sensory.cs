using System.Collections.Generic;

// TODO: As it stands now, this function has no purpose, so we have to figure out what it's for. Even the initial code template doesn't necessarily define any purpose, so that needs to be fixed.

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryParsing_Sensory
    {
        public static List<string> SensoryFocalItem = new List<string>();
        public static List<string> SensoryCategory = new List<string>();

        public void QP_SensoryDefinition()
        {
            // Code here

            SensoryFocalItem.Clear();
            SensoryFocalItem.Add("amber_glow");

            SensoryCategory.Clear();
            SensoryCategory.Add("visual");

            _ = 1 + 1;
        }
    }
}