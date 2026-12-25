using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryParsing_PhysicalIdentifier
    { 

		// TODO: This hardcoded list needs to be replaced with a dynamic database pull of known physical objects
		// TOdo: BEYOND IDENTIFYING THE PHYSICAL ITEMS, YOU NEED TO EXTRACT FACTS ABOUT THEM
        // Declared and populated with random physical items
        public static List<string> PhysicalObjectsIndex = new List<string> // i.e. "Matter"
        {
            "Siamise Cat",
            "Rubber Tire",
            "Water",
            "Wool Sweater"
        };

        public static List<string> RuntimePhysicalObjects = new List<string> { };

        public void PhysicalObjectsInQuery()
        {
            // Clear previous results to ensure we only have current query matches
            RuntimePhysicalObjects.Clear();

            // Iterate through each item in the user's runtime query
            foreach (string queryItem in Declarations.runtime_user_query)
            {
                // Check if the current query item exists in our PhysicalObjectsIndex
                if (PhysicalObjectsIndex.Contains(queryItem))
                {
                    // If it matches, add it to our runtime results
                    RuntimePhysicalObjects.Add(queryItem);
                }
            }
        }
    }
}