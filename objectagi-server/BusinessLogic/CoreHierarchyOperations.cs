using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

	/*
	 * =========================================================================
	 * CORE HIERARCHY & STATE MANAGEMENT SUMMARY
	 * =========================================================================
	 * 1. Overview:
	 *    Acts as a self-contained, in-memory runtime bedrock for object 
	 *    existence, tracking, and spatial/structural registries without 
	 *    external database dependencies.
	 * 
	 * 2. Dynamic ID Assignment:
	 *    IDs are not statically configured. During actions like duplication, 
	 *    the system scans the EnvironmentCanvas, identifies the highest 
	 *    active numeric ID, and increments it by 1 (highestId + 1).
	 * 
	 * 3. Dynamic Hierarchy Generation:
	 *    Structural addresses use a dot-notation string format (e.g., "1.1"). 
	 *    When an object is duplicated, it inherits its parent's address from 
	 *    the HierarchyRegistry and dynamically appends ".1" to establish 
	 *    nesting depth on the fly.
	 * 
	 * 4. Possession & Canvas Source:
	 *    Objects spawn based on active items currently residing on the 
	 *    EnvironmentCanvas, verified against the baseline templates stored 
	 *    in the ExistingObjectSet (possession enforcement).
	 * =========================================================================
	 */

	// (!) CORE OPERATION WORD OBJECTS MUST BE CORE ONLY (I.E. ADD, REMOVE, MOVE UP. SPIN, ETC)
	// TODO: COMPLETE FUNCTIONS FOR THE CORE COMMANDS, RIGHT NOW ONLY 'DUPLICATE' IS DEFINED

	// ASSOCIATED FILE: AspNet_CoreMeaningTranslator.cs

    /// <summary>
    /// Represents the physical coordinates of an object in the euniverse.
    /// </summary>
    public class ObjectLocation
    {
        public float X { get; set; } = 0;
        public float Y { get; set; } = 0;
        public float Z { get; set; } = 0;
    }

    /// <summary>
    /// Represents the structural hierarchy address (e.g., "1.2.1").
    /// </summary>
    public class ObjectHierarchy
    {
        public string Address { get; set; } = "1";
    }


	

    public class CoreHierarchyOperations
    {

        /*
		 * Those commands are fixed for any quantity and therefore become more complex as objects grow. All commands are scalable and therefore an invalid command is not allowed (i.e. you can't select 4 items and say to remove 5 because you can only work with what exists)

		Think of it like saying, "we want to play league format basketball but we need 5 people per team, and only have 9 people wanting to play". In this example, the logic and object is only possible based on the presence of objects ("players")

		(!) The use of this is that it lets you define the actions of how eHumans can manage cognitive objects (i.e. a thought of 3 pigeons)
		*/


        /// <summary>
        /// Global state toggle for core operations.
        /// </summary>
        public static bool On = true;

        /// <summary>
        /// GLOBAL: The single ID currently being processed or focused by the system.
        /// </summary>
        public static int ActiveObjectID = 0;

        /// <summary>
        /// A static mapping of commands to their unique operational IDs.
        /// </summary>
        public static List<KeyValuePair<string, int>> CoreOperationIndex = new List<KeyValuePair<string, int>>
        {
            // ID's represent euniverse environment structure and are fixed
			new KeyValuePair<string, int>("Create", 1),
			new KeyValuePair<string, int>("Add", 1),
			new KeyValuePair<string, int>("New", 1),
			new KeyValuePair<string, int>("Spawn", 1),
			new KeyValuePair<string, int>("Make", 1),
			new KeyValuePair<string, int>("Generate", 1),
			new KeyValuePair<string, int>("Insert", 1),
			new KeyValuePair<string, int>("Place", 1),
			new KeyValuePair<string, int>("Put", 1),
			new KeyValuePair<string, int>("Instantiate", 1),
			new KeyValuePair<string, int>("BringIn", 1),
			new KeyValuePair<string, int>("AddNew", 1),
			new KeyValuePair<string, int>("CreateNew", 1),
			new KeyValuePair<string, int>("Drop", 1),
			new KeyValuePair<string, int>("Summon", 1),

			// === DUPLICATE Commands (ID 2) ===
			new KeyValuePair<string, int>("Duplicate", 2),
			new KeyValuePair<string, int>("Copy", 2),
			new KeyValuePair<string, int>("Clone", 2),
			new KeyValuePair<string, int>("Replicate", 2),
			new KeyValuePair<string, int>("MakeCopy", 2),
			new KeyValuePair<string, int>("Copy", 2),
			new KeyValuePair<string, int>("Paste", 2),
			new KeyValuePair<string, int>("Dup", 2),
			new KeyValuePair<string, int>("Double", 2),
			new KeyValuePair<string, int>("MultiplyOne", 2),
			new KeyValuePair<string, int>("Instance", 2),
			new KeyValuePair<string, int>("CloneIt", 2),
			new KeyValuePair<string, int>("CopyThis", 2),
			new KeyValuePair<string, int>("DuplicateThis", 2),
			new KeyValuePair<string, int>("MakeAnother", 2),

			// === DELETE Commands (ID 3) ===
			new KeyValuePair<string, int>("Delete", 3),
			new KeyValuePair<string, int>("Remove", 3),
			new KeyValuePair<string, int>("Erase", 3),
			new KeyValuePair<string, int>("GetRidOf", 3),
			new KeyValuePair<string, int>("Eliminate", 3),
			new KeyValuePair<string, int>("Wipe", 3),
			new KeyValuePair<string, int>("Clear", 3),
			new KeyValuePair<string, int>("Trash", 3),
			new KeyValuePair<string, int>("Discard", 3),
			new KeyValuePair<string, int>("Purge", 3),
			new KeyValuePair<string, int>("Destroy", 3),
			new KeyValuePair<string, int>("Kill", 3),
			new KeyValuePair<string, int>("Bin", 3),
			new KeyValuePair<string, int>("Dispose", 3),
			new KeyValuePair<string, int>("Obliterate", 3),
			new KeyValuePair<string, int>("Nuke", 3),

			// === MOVE Commands (ID 4) ===
			new KeyValuePair<string, int>("Move", 4),
			new KeyValuePair<string, int>("Translate", 4),
			new KeyValuePair<string, int>("Drag", 4),
			new KeyValuePair<string, int>("Shift", 4),
			new KeyValuePair<string, int>("Slide", 4),
			new KeyValuePair<string, int>("Push", 4),
			new KeyValuePair<string, int>("Pull", 4),
			new KeyValuePair<string, int>("Nudge", 4),
			new KeyValuePair<string, int>("Relocate", 4),
			new KeyValuePair<string, int>("Reposition", 4),
			new KeyValuePair<string, int>("MoveTo", 4),
			new KeyValuePair<string, int>("Send", 4),
			new KeyValuePair<string, int>("Transport", 4),
			new KeyValuePair<string, int>("Displace", 4),
			new KeyValuePair<string, int>("Pan", 4),

			// === ROTATE Commands (ID 5) ===
			new KeyValuePair<string, int>("Rotate", 5),
			new KeyValuePair<string, int>("Spin", 5),
			new KeyValuePair<string, int>("Turn", 5),
			new KeyValuePair<string, int>("Twist", 5),
			new KeyValuePair<string, int>("Roll", 5),
			new KeyValuePair<string, int>("Yaw", 5),
			new KeyValuePair<string, int>("Pitch", 5),
			new KeyValuePair<string, int>("Orbit", 5),
			new KeyValuePair<string, int>("Swing", 5),
			new KeyValuePair<string, int>("Reorient", 5),
			new KeyValuePair<string, int>("RotateAround", 5),
			new KeyValuePair<string, int>("SpinIt", 5),
			new KeyValuePair<string, int>("TurnAround", 5),
			new KeyValuePair<string, int>("Tumble", 5),
			new KeyValuePair<string, int>("Pivot", 5),

			// === SCALE Commands (ID 6) ===
			new KeyValuePair<string, int>("Scale", 6),
			new KeyValuePair<string, int>("Resize", 6),
			new KeyValuePair<string, int>("Size", 6),
			new KeyValuePair<string, int>("Grow", 6),
			new KeyValuePair<string, int>("Shrink", 6),
			new KeyValuePair<string, int>("Enlarge", 6),
			new KeyValuePair<string, int>("Reduce", 6),
			new KeyValuePair<string, int>("Bigger", 6),
			new KeyValuePair<string, int>("Smaller", 6),
			new KeyValuePair<string, int>("Zoom", 6),
			new KeyValuePair<string, int>("Upscale", 6),
			new KeyValuePair<string, int>("Downscale", 6),
			new KeyValuePair<string, int>("Stretch", 6),
			new KeyValuePair<string, int>("Squash", 6),
			new KeyValuePair<string, int>("ScaleUp", 6),
			new KeyValuePair<string, int>("ScaleDown", 6),

			// === MIRROR Commands (ID 7) ===
			new KeyValuePair<string, int>("Mirror", 7),
			new KeyValuePair<string, int>("Flip", 7),
			new KeyValuePair<string, int>("Reverse", 7),
			new KeyValuePair<string, int>("Reflect", 7),
			new KeyValuePair<string, int>("Invert", 7),
			new KeyValuePair<string, int>("Symmetry", 7),
			new KeyValuePair<string, int>("MirrorAcross", 7),
			new KeyValuePair<string, int>("FlipOver", 7),
			new KeyValuePair<string, int>("MirrorIt", 7),
			new KeyValuePair<string, int>("ReflectIt", 7),
			new KeyValuePair<string, int>("TurnInsideOut", 7),
			new KeyValuePair<string, int>("FlipHorizontally", 7),
			new KeyValuePair<string, int>("FlipVertically", 7),
			new KeyValuePair<string, int>("MirrorAlong", 7),

			// === GROUP Commands (ID 17) ===
			new KeyValuePair<string, int>("Group", 17),
			new KeyValuePair<string, int>("GroupTogether", 17),
			new KeyValuePair<string, int>("Combine", 17),
			new KeyValuePair<string, int>("Bundle", 17),
			new KeyValuePair<string, int>("Collect", 17),
			new KeyValuePair<string, int>("Gather", 17),
			new KeyValuePair<string, int>("Pack", 17),
			new KeyValuePair<string, int>("Cluster", 17),
			new KeyValuePair<string, int>("FormGroup", 17),

			// === MERGE Commands (ID 18) ===
			new KeyValuePair<string, int>("Merge", 18),
			new KeyValuePair<string, int>("Fuse", 18),
			new KeyValuePair<string, int>("Join", 18),
			new KeyValuePair<string, int>("Unite", 18),
			new KeyValuePair<string, int>("CombineIntoOne", 18),
			new KeyValuePair<string, int>("Consolidate", 18),
			new KeyValuePair<string, int>("Blend", 18),
			new KeyValuePair<string, int>("Weld", 18),
			new KeyValuePair<string, int>("Absorb", 18),
			new KeyValuePair<string, int>("Incorporate", 18),

			// === ALIGN Commands (ID 19) ===
			new KeyValuePair<string, int>("Align", 19),
			new KeyValuePair<string, int>("AlignLeft", 19),
			new KeyValuePair<string, int>("AlignRight", 19),
			new KeyValuePair<string, int>("AlignTop", 19),
			new KeyValuePair<string, int>("AlignBottom", 19),
			new KeyValuePair<string, int>("AlignCenter", 19),
			new KeyValuePair<string, int>("AlignMiddle", 19),
			new KeyValuePair<string, int>("SnapTo", 19),
			new KeyValuePair<string, int>("Distribute", 19),
			new KeyValuePair<string, int>("Straighten", 19),
			new KeyValuePair<string, int>("LineUp", 19),
			new KeyValuePair<string, int>("Arrange", 19),

			// === SELECTION & LOGIC (continued) ===
			new KeyValuePair<string, int>("Select", 8),
			new KeyValuePair<string, int>("Select.All", 9),
			new KeyValuePair<string, int>("Select.None", 10),
			new KeyValuePair<string, int>("Logic", 11),
			new KeyValuePair<string, int>("Logic.If", 12),
			new KeyValuePair<string, int>("Logic.And", 13),
			new KeyValuePair<string, int>("Logic.Or", 14),
			new KeyValuePair<string, int>("Logic.Else", 15),
			new KeyValuePair<string, int>("Logic.Not", 16)

			// TODO: Add more categories (e.g. Animate, Color, Connect, etc.)
        };


        /// <summary>
        /// </summary>
        // (!) CoreHierarchyOperations can only be performed on Create Objects
        public static List<KeyValuePair<string, int>> EnvironmentCanvas = new List<KeyValuePair<string, int>>();

        /// <summary>
        /// Stores specific existing objects and their associated command IDs.
        /// </summary>
        public static List<KeyValuePair<string, int>> ExistingObjectSet = new List<KeyValuePair<string, int>>();

        /// <summary>
        /// Separate registries to bind Location and Hierarchy to specific Object IDs.
        /// </summary>
        public static Dictionary<int, ObjectLocation> LocationRegistry = new Dictionary<int, ObjectLocation>();
        public static Dictionary<int, ObjectHierarchy> HierarchyRegistry = new Dictionary<int, ObjectHierarchy>();

        /// <summary>
        /// Stores the current operation(s) selected.
        /// </summary>
        public static List<KeyValuePair<string, int>> SelectedOperation = new List<KeyValuePair<string, int>>();

        public void EligibleSelection()
        {
            // Placeholder logic
            bool check = 1 + 1 == 2;
        }

        public void EligibleCommands()
        {
            // Placeholder logic
            bool check = 1 + 1 == 2;
        }

        /// <summary>
        /// Logic that enforces possession: Nothing is added to EnvironmentCanvas if it doesn't exist in ExistingObjectSet.
        /// </summary>
        private bool IsObjectPossessed(string objectName)
        {
            foreach (var item in ExistingObjectSet)
            {
                if (item.Key == objectName)
                {
                    return true;
                }
            }
            return false;
        }

        public void SchemaEvolution()
        {
            if (On == true)
            {
                // Populate ExistingObjectSet first to "possess" the colors/objects
                ExistingObjectSet.Add(new KeyValuePair<string, int>("Random Object", 0));
                ExistingObjectSet.Add(new KeyValuePair<string, int>("Duplicate", 2));
                ExistingObjectSet.Add(new KeyValuePair<string, int>("Subtract", 3));

                // Check possession before adding to Canvas
                if (IsObjectPossessed("Random Object"))
                {
                    // Default object with an ID of 0
                    int initialId = 0;
                    ActiveObjectID = initialId;

                    EnvironmentCanvas.Add(new KeyValuePair<string, int>("Random Object", initialId));

                    // Bind initial Location and Hierarchy to ID 0
                    BindLocation(initialId, 10, 10, 0);
                    BindHierarchy(initialId, "1");
                }
            }
        }

        public void BindLocation(int id, float x, float y, float z)
        {
            LocationRegistry[id] = new ObjectLocation { X = x, Y = y, Z = z };
        }

        public void BindHierarchy(int id, string address)
        {
            HierarchyRegistry[id] = new ObjectHierarchy { Address = address };
        }

        public void ExecuteSelectedCommand()
        {
            // Logic for triggering the AGI action based on the current SelectedOperation and EligibleSelection
            // (!) Ensure that 'On' is checked before proceeding with heavy computational tasks.
            if (On == true)
            {
                // Directly adding Duplicate to the SelectedOperation list
                SelectedOperation.Add(new KeyValuePair<string, int>("Duplicate", 2));

                // Check if "Duplicate" exists in SelectedOperation
                bool isDuplicateSelected = false;
                foreach (var command in SelectedOperation)
                {
                    if (command.Key == "Duplicate")
                    {
                        isDuplicateSelected = true;
                        break;
                    }
                }

                if (isDuplicateSelected)
                {
                    List<KeyValuePair<string, int>> objectsToDuplicate = new List<KeyValuePair<string, int>>(EnvironmentCanvas);

                    foreach (var obj in objectsToDuplicate)
                    {
                        // POSSESSION ENFORCEMENT: Check if the object type exists in ExistingObjectSet before duplicating
                        if (IsObjectPossessed(obj.Key))
                        {
                            int highestId = -1;
                            foreach (var existingObj in EnvironmentCanvas)
                            {
                                if (existingObj.Value > highestId)
                                {
                                    highestId = existingObj.Value;
                                }
                            }

                            int newId = highestId + 1;
                            EnvironmentCanvas.Add(new KeyValuePair<string, int>(obj.Key, newId));

                            // Update the global focus to the newly created duplicate
                            ActiveObjectID = newId;

                            // BIND LOGIC: Carry over Location
                            if (LocationRegistry.ContainsKey(obj.Value))
                            {
                                var oldLoc = LocationRegistry[obj.Value];
                                BindLocation(newId, oldLoc.X, oldLoc.Y, oldLoc.Z);
                            }

                            // BIND LOGIC: Carry over Hierarchy and update address
                            if (HierarchyRegistry.ContainsKey(obj.Value))
                            {
                                var oldHier = HierarchyRegistry[obj.Value];
                                BindHierarchy(newId, oldHier.Address + ".1");
                            }
                        }
                    }
                }
            }
        }
    }
}