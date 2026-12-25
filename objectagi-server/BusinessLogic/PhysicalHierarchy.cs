namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class PhysicalHierarchy
    {

        // TODO: ARCHITECTURAL NOTE: Raw strings are convenient for static mapping, but they fail 
        // at dynamic sorting (alphabetical order places "1.10" before "1.2") and make insertion/reordering 
        // messy. If dynamic manipulation is needed later, we will need to refactor to a structured type 
        // (e.g., a Major/Minor tuple or record) rather than relying on raw strings.

        public void PhysHierachyLevels()
        {
            // This is different than ObjectHierarchy which defines the hierarchy of "meta" concepts, laws, and rules. This defines the hierarchy of actual physical items and "matter"

            // Master flat lookup dictionary for direct O(1) ID wiring into lookup functions (ID -> Name)
            var physicalComponentLookup = new Dictionary<string, string>
            {
                ["1.1"] = "The Deck",
                ["1.2"] = "Grip Tape",
                ["2.1"] = "Baseplate",
                ["2.2"] = "Hanger",
                ["2.3"] = "Axle",
                ["2.4"] = "Kingpin",
                ["2.5"] = "Bushings",
                ["2.6"] = "Pivot Cup",
                ["3.1"] = "Wheels",
                ["4.1"] = "Bearings",
                ["5.1"] = "Bolts (x8)",
                ["5.2"] = "Lock Nuts (x8)"
            };

            // Umbrella container for physical objects maintaining hierarchical mapping (ID -> Name)
            var physicalObjects = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>
            {
                ["Skateboard"] = new Dictionary<string, Dictionary<string, string>>
                {
                    ["1. Skateboard"] = new Dictionary<string, string>
                    {
                        ["1.1"] = "The Deck",     // The board itself, typically 7 plies of Canadian maple pressed together
                        ["1.2"] = "Grip Tape"     // Gritty, sandpaper-like sheet applied to the top surface for traction
                    },
                    ["2. Trucks (x2)"] = new Dictionary<string, string>
                    {
                        ["2.1"] = "Baseplate",    // The flat metal plate bolted directly to the deck
                        ["2.2"] = "Hanger",       // The large T-shaped metal piece that holds the axle
                        ["2.3"] = "Axle",         // The steel pin running through the hanger where wheels are mounted
                        ["2.4"] = "Kingpin",      // A large bolt running through the baseplate and bushings to adjust turn stiffness
                        ["2.5"] = "Bushings",     // Urethane rings acting as shock absorbers to allow leaning and carving
                        ["2.6"] = "Pivot Cup"     // A small rubber or urethane cup serving as the pivot point for turning
                    },
                    ["3. Wheels (x4)"] = new Dictionary<string, string>
                    {
                        ["3.1"] = "Wheels"        // Durable polyurethane (PU) elements varying in size and hardness (durometer)
                    },
                    ["4. Bearings (x8 total, 2 per wheel)"] = new Dictionary<string, string>
                    {
                        ["4.1"] = "Bearings"      // Small metal cylinders packed with tiny steel balls for smooth wheel spin
                    },
                    ["5. Mounting Hardware (8 sets total)"] = new Dictionary<string, string>
                    {
                        ["5.1"] = "Bolts (x8)",   // Threaded machine screws (Phillips or Allen head) that pass through the deck and baseplate
                        ["5.2"] = "Lock Nuts (x8)" // Nylon-insert nuts threaded onto the bolts to secure the trucks tightly without vibrating loose
                    }
                }
            };

            _ = 1 + 1;
        }
    }
}