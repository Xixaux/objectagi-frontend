
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
	// TODO: define the coding actions (i.e. lengthen) that apply operations to text arrays


	/* ============================================================================
	   CORE SPATIAL & ENGINE ACTION ARCHITECTURE: 22 CORE COMMAND MAP
	   ============================================================================
	   Below is the consolidated structural taxonomy for the application's runtime 
	   commands. Use this map to guide implementation of else-if blocks and execution 
	   handlers within the engine's dynamic Reflection stack.

	   1. DATA MODIFICATION (ALTERING ITEMS)
	   ----------------------------------------------------------------------------
	   Directly changes the contents, count, or composition of the target collection.

	   * Add (Consolidates: add, append, insert)
		 - Logic: Inserts an item into the collection. Requires an item argument, 
				  plus an optional index parameter for insert operations.
   
	   * Delete (Consolidates: delete, remove, subtract)
		 - Logic: Removes a specific item or an item at a specific index from 
				  the collection.
   
	   * Create
		 - Logic: Instantiates a brand new list or object container from scratch.
   
	   * Replace
		 - Logic: Finds a target value (or explicit index) and swaps it out for 
				  a new value.
   
	   * Mix
		 - Logic: Shuffles the internal sequence of the target collection randomly.
   
	   * Clear (Consolidates: cancel, stop)
		 - Logic: Flushes the active operation buffer, halts current execution, 
				  or completely empties the active tracking collection.

	   2. MATH & SCALE (TRANSFORMATIONS)
	   ----------------------------------------------------------------------------
	   Alters raw numeric values or modifies structural scaling dimensions.

	   * MathOperation (Consolidates: divide, multiply)
		 - Logic: Iterates through numeric types to perform a uniform calculation 
				  (e.g., item * scaleFactor).
   
	   * Resize (Consolidates: extend, shrink, resize)
		 - Logic: Modifies physical or abstract scale properties (width, height, 
				  length, or bounding box constraints).
   
	   * Split (Consolidates: break, separate, detach)
		 - Logic: Intercepts a single combined list/object and cuts it into 
				  multiple distinct, decoupled child collections.
   
	   * Combine (Consolidates: combine, connect, attach, match)
		 - Logic: Pairs or merges two distinct collections/objects together into 
				  a unified group or single logical unit.

	   3. COLLECTION ORDERING & ANALYSIS
	   ----------------------------------------------------------------------------
	   Evaluates or reorders the existing data state without instantiating or 
	   destroying entries.

	   * Sort (Consolidates: sort, order)
		 - Logic: Organizes the target collection based on internal property 
				  values or alphabetical rank indices.
   
	   * Filter
		 - Logic: Evaluates items against a conditional predicate and temporarily 
				  narrows down the visible or active working set.
   
	   * Choose
		 - Logic: Programmatically selects one or a specific group of items based 
				  on a passed evaluation rule (e.g., Random(), First()).
   
	   * Compare
		 - Logic: Evaluates two distinct lists/objects side-by-side to return 
				  a boolean match result or a structural assessment profile.

	   4. STRUCTURAL VECTORS & SPATIAL MOVEMENT
	   ----------------------------------------------------------------------------
	   Shifts targets relative to coordinate matrices, rotational fields, or 
	   index sequences.

	   * Move (Consolidates: move, go, put)
		 - Logic: Directly alters the spatial coordinates or index positions of 
				  the target entity.
   
	   * DirectionalShift (Consolidates: left, right, up, down, diagonal, forward, 
							back, toward, away)
		 - Logic: Modifies transformation coordinate offsets uniformly along explicit 
				  axes (X, Y, or Z).
   
	   * Rotate (Consolidates: turn, twist, flip, turn it around)
		 - Logic: Modifies the rotational orientation/angle properties of the 
				  underlying structural object.
   
	   * Reverse
		 - Logic: Flips the structural processing order or index array progression 
				  entirely backwards via a reverse operation.
   
	   * SetProximity (Consolidates: next to, beside)
		 - Logic: Moves target object X so its outer spatial boundaries sit flush 
				  against the boundary limits of target object Y.

	   5. RUNTIME CONTROL (STATE & SPEED)
	   ----------------------------------------------------------------------------
	   Alters engine state processing rates and long-term serialization.

	   * AdjustVelocity (Consolidates: fast, slow, slowly, speed up, slow down)
		 - Logic: Increments or decrements the execution frame-rate scale or 
				  tick-interval delta processing variable.
   
	   * Repeat
		 - Logic: Loops the previously processed execution frame stack a specified 
				  number of iterative times.
   
	   * Save
		 - Logic: Serializes the active in-memory state of your data structures 
				  to long-term storage or captures a temporary snapshot state.
	   ============================================================================ */


    public class CoreSpatialActions
    {
        public static List<int> SelectedIndexesForAction = new List<int>();
        public static string RuntimeActionCommand = string.Empty;
        public static List<string> ActionOutput = new List<string>();
        public static string TargetActionObject = string.Empty;


		// TODO: What is this for?
        public static List<string> commandObjects = new List<string>()
        {
            "teach", "repeat", "add", "subtract", "divide", "multiply", "save", "match", "copy", "compare", "create", "choose", "sing", "dance", "speak", "sit", "delete", "do", "go",
            "find", "search", "walk", "run", "draw", "write", "say", "stop", "catch", "throw",
            "put", "move", "mix", "replace", "turn", "reverse", "combine", "break", "attach",
            "connect", "order", "sort", "filter", "remove", "append", "back", "forward", "toward",
            "away", "fast", "slow", "slowly", "speed up", "cancel", "flip", "twist", "right",
            "left", "up", "down", "diagonal", "next to", "insert", "beside", "seperate", "detach",
            "extend", "shrink", "resize", "turn it around", "slow down"
        };
  
		public static List<string> go_command = new List<string> { "go", "move", "proceed", "head", "travel", "advance", "depart", "set off", "venture", "journey" };
		public static List<string> catch_command = new List<string> { "catch", "grab", "seize", "snag", "capture", "trap", "grasp", "intercept", "clutch", "hook" };
		public static List<string> throw_command = new List<string> { "throw", "toss", "hurl", "fling", "pitch", "cast", "launch", "propel", "chuck", "sling" };
		public static List<string> put_command = new List<string> { "put", "place", "set", "lay", "position", "deposit", "stick", "arrange", "plant", "rest" };
		public static List<string> move_command = new List<string> { "move", "shift", "relocate", "transfer", "transport", "displace", "carry", "slide", "adjust", "reposition" };
		public static List<string> turn_command = new List<string> { "turn", "rotate", "spin", "twist", "pivot", "revolve", "swing", "shift", "flip", "curve" };
		public static List<string> reverse_command = new List<string> { "reverse", "undo", "backtrack", "invert", "flip", "revert", "go back", "turn back", "opposite", "rewind" };
		public static List<string> attach_command = new List<string> { "attach", "connect", "join", "link", "fasten", "secure", "bind", "tie", "affix", "stick" };
		public static List<string> connect_command = new List<string> { "connect", "link", "join", "attach", "unite", "tie", "bridge", "couple", "hook up", "interface" };
		public static List<string> back_command = new List<string> { "back", "go back", "return", "reverse", "retreat", "move back", "step back", "revert", "backtrack", "withdraw" };
		public static List<string> forward_command = new List<string> { "forward", "advance", "move forward", "proceed", "go ahead", "push forward", "progress", "step forward", "continue", "forge ahead" };
		public static List<string> toward_command = new List<string> { "toward", "towards", "approach", "head toward", "move toward", "go toward", "near", "advance to", "face", "aim for" };
		public static List<string> away_command = new List<string> { "away", "move away", "retreat", "back off", "distance", "depart", "withdraw", "go away", "step back", "flee" };
		public static List<string> fast_command = new List<string> { "fast", "quick", "swift", "hurry", "speedy", "rapid", "brisk", "accelerate", "rush", "hasten" };
		public static List<string> slow_command = new List<string> { "slow", "decelerate", "ease up", "reduce speed", "slow down", "slack off", "take it easy", "moderate", "relax", "steady" };
		public static List<string> slowly_command = new List<string> { "slowly", "gradually", "gently", "at a slow pace", "leisurely", "steadily", "calmly", "deliberately", "carefully", "unhurried" };
		public static List<string> speed_up_command = new List<string> { "speed up", "accelerate", "hurry", "quicken", "rush", "hasten", "boost", "fast track", "expedite", "pick up pace" };
		public static List<string> flip_command = new List<string> { "flip", "turn over", "invert", "reverse", "switch", "rotate", "upend", "capsize", "overturn", "spin" };
		public static List<string> twist_command = new List<string> { "twist", "turn", "rotate", "spin", "coil", "curl", "wind", "swirl", "pivot", "wrench" };
		public static List<string> right_command = new List<string> { "right", "turn right", "go right", "move right", "veer right", "shift right", "face right", "angle right", "lean right", "steer right" };
		public static List<string> left_command = new List<string> { "left", "turn left", "go left", "move left", "veer left", "shift left", "face left", "angle left", "lean left", "steer left" };
		public static List<string> up_command = new List<string> { "up", "rise", "ascend", "go up", "climb", "lift", "elevate", "soar", "move up", "raise" };
		public static List<string> down_command = new List<string> { "down", "descend", "lower", "go down", "drop", "sink", "fall", "move down", "decline", "dip" };
		public static List<string> diagonal_command = new List<string> { "diagonal", "slant", "angle", "cross", "skew", "tilt", "incline", "slope", "cut across", "oblique" };
		public static List<string> next_to_command = new List<string> { "next to", "beside", "alongside", "near", "by", "adjacent to", "close to", "side by side", "neighboring", "abutting" };
		public static List<string> insert_command = new List<string> { "insert", "add", "place", "put in", "embed", "introduce", "inject", "implant", "slot in", "incorporate" };
		public static List<string> beside_command = new List<string> { "beside", "next to", "alongside", "by", "near", "adjacent to", "side by side", "close to", "neighboring", "parallel to" };
		public static List<string> separate_command = new List<string> { "separate", "divide", "split", "part", "break apart", "detach", "isolate", "sever", "disconnect", "segment" };
		public static List<string> detach_command = new List<string> { "detach", "separate", "remove", "unhook", "disconnect", "unfasten", "untie", "disengage", "free", "loosen" };
		public static List<string> extend_command = new List<string> { "extend", "lengthen", "stretch", "expand", "prolong", "elongate", "widen", "increase", "broaden", "reach out" };
		public static List<string> shrink_command = new List<string> { "shrink", "reduce", "contract", "decrease", "shorten", "minimize", "compress", "condense", "scale down", "narrow" };
		public static List<string> resize_command = new List<string> { "resize", "adjust", "scale", "modify", "alter", "change size", "reproportion", "adapt", "reshape", "tweak" };
		public static List<string> turn_it_around_command = new List<string> { "turn it around", "reverse", "flip", "rotate", "spin around", "turn back", "invert", "pivot", "switch direction", "reorient" };
		public static List<string> slow_down_command = new List<string> { "slow down", "decelerate", "ease up", "reduce speed", "take it slow", "brake", "moderate", "relax", "slow up", "steady" };
 
public static readonly List<string> string_templates = new List<string>
        {
            "a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
            "k", "l", "m", "n", "o", "p", "q", "r", "s", "t",
            "u", "v", "w", "x", "y", "z",
            "A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
            "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
            "U", "V", "W", "X", "Y", "Z"
        };

        public static readonly List<int> integer_templates = new List<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 10
        };

        public static readonly List<string> character_templates = new List<string>
        {
            "!", "@", "#", "$", "%", "^", "&", "*", "(", ")",
            "-", "_", "+", "=", "[", "]", "{", "}", "|", "\\",
            ";", ":", "'", "\"", ",", ".", "<", ">", "/", "?", "~", "`"
        };
	

		/*
		OPERATIONS EXAMPLE:

			if ['a' 'b' 'c']

			copy set
			duplicate set 
			copy all
			duplicate all (now you'd have 4 sets)
			change all 'a' to 'd'

			it would look like this:

			['d' 'b' 'c']
			['d' 'b' 'c']
			['d' 'b' 'c']
			['d' 'b' 'c']

			copy first two sets
			change all 'c' to 'd'

			---
			move angles
			speed (fast slow)
			---
			associate
			action: X object to Y object

		*/
	

        public void ActionMethods()
        {
            // ────────────────────────────────────────────────────────────────
            // TEMPORARY: Self-test / demo mode – runs only if fields are empty
            //            Comment out or delete this block when you're done testing
            if (string.IsNullOrWhiteSpace(TargetActionObject) &&
                string.IsNullOrWhiteSpace(RuntimeActionCommand) &&
                SelectedIndexesForAction.Count == 0)
            {
                // Set up a test duplicate operation on string_templates
                TargetActionObject = "string_templates";
                RuntimeActionCommand = "duplicate";
                SelectedIndexesForAction = new List<int> { 4, 5, 11 }; // TODO: Make this dynamic
                ActionOutput.Clear();

                // Optional: print to console so you can see it's running the test
                Console.WriteLine("→ Running built-in test: duplicate indexes 4,5,11 on string_templates");
            }
            // ────────────────────────────────────────────────────────────────

            if (string.IsNullOrWhiteSpace(TargetActionObject) || string.IsNullOrWhiteSpace(RuntimeActionCommand))
            {
                return;
            }

            var type = typeof(CoreSpatialActions);
            var field = type.GetField(TargetActionObject,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Static |
                System.Reflection.BindingFlags.IgnoreCase);

            if (field == null || !field.FieldType.IsGenericType ||
                field.FieldType.GetGenericTypeDefinition() != typeof(List<>))
            {
                return;
            }

            var targetList = (System.Collections.IList)field.GetValue(null);
            string command = RuntimeActionCommand.Trim().ToLowerInvariant();

            if (command == "duplicate")
            {
                var itemsToDuplicate = new List<object>();

                foreach (int idx in SelectedIndexesForAction)
                {
                    if (idx >= 0 && idx < targetList.Count)
                    {
                        itemsToDuplicate.Add(targetList[idx]);
                    }
                }

                foreach (var item in itemsToDuplicate)
                {
                    targetList.Add(item);
                }

                ActionOutput.Clear();
                foreach (var item in targetList)
                {
                    ActionOutput.Add(item?.ToString() ?? string.Empty);
                }
            }

            // You can add more commands here later
        }
    }
}