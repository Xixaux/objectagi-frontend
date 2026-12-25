using System;
using System.Linq;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryActionExtraction
    {
        // Now stores the Command Name and a List of indices where it was triggered
        public static Dictionary<string, List<int>> ActionStates = new Dictionary<string, List<int>>();

		 private static readonly Dictionary<string, string[]> CommandLibrary = new Dictionary<string, string[]>
		{
            { "change_command", new[] { "change", "edit", "modify" } }, // TODO: Newly added, sync "change" in the program
            { "repeat_command", new[] { "repeat", "say it again", "one more time please", "do it again", "reiterate", "echo", "replay", "go again", "redo", "once more" } },
			{ "add_command", new[] { "add", "include", "append", "sum", "plus", "attach", "incorporate", "put in", "add on", "combine" } },
			{ "subtract_command", new[] { "subtract", "remove", "take away", "minus", "deduct", "reduce", "decrease", "withdraw", "eliminate", "cut" } },
			{ "divide_command", new[] { "divide", "split", "separate", "break up", "partition", "share", "distribute", "cut up", "slice", "divvy up" } },
			{ "multiply_command", new[] { "multiply", "times", "increase", "expand", "double", "triple", "scale up", "grow", "boost", "amplify" } },
			{ "save_command", new[] { "save", "store", "keep", "preserve", "archive", "record", "hold", "back up", "retain", "stash" } },
			{ "match_command", new[] { "match", "pair", "align", "correspond", "equal", "link", "connect", "associate", "tie", "compare" } },
			{ "copy_command", new[] { "copy", "duplicate", "replicate", "clone", "imitate", "reproduce", "make a copy", "mirror", "emulate", "back up", "instance" } },
			{ "compare_command", new[] { "compare", "contrast", "evaluate", "assess", "check against", "measure up", "weigh", "analyze", "match up", "examine" } },
			{ "create_command", new[] { "create", "make", "build", "generate", "produce", "form", "craft", "construct", "design", "invent", "spawn", "instantiate", "bring", "summon" } },
			{ "choose_command", new[] { "choose", "select", "pick", "decide", "opt for", "go with", "take", "elect", "prefer", "settle on" } },
			{ "talk_command", new[] { "talk", "speak", "chat", "converse", "discuss", "say", "communicate", "tell", "gab", "dialogue" } },
			{ "sing_command", new[] { "sing", "croon", "chant", "vocalize", "hum", "melody", "tune", "serenade", "perform", "warble" } },
			{ "dance_command", new[] { "dance", "move", "groove", "sway", "twirl", "spin", "step", "boogie", "jive", "shuffle" } },
			{ "speak_command", new[] { "speak", "talk", "say", "describe", "explain", "utter", "voice", "express", "articulate", "pronounce", "verbalize", "communicate" } },
			{ "sit_command", new[] { "sit", "take a seat", "settle", "rest", "perch", "squat", "be seated", "park", "place yourself", "sit down" } },
			{ "delete_command", new[] { "delete", "remove", "erase", "get rid of", "eliminate", "wipe", "clear", "trash", "discard", "purge", "destroy", "kill", "bin", "dispose", "obliterate", "nuke" } },
			{ "do_command", new[] { "do", "perform", "execute", "carry out", "complete", "accomplish", "act", "undertake", "fulfill", "handle" } },
			{ "go_command", new[] { "go", "move", "proceed", "head", "travel", "advance", "depart", "set off", "venture", "journey" } },
			{ "find_command", new[] { "find", "locate", "discover", "search for", "seek", "uncover", "track down", "spot", "detect", "identify" } },
			{ "search_command", new[] { "search", "look for", "seek", "explore", "hunt", "scout", "probe", "investigate", "examine", "scan" } },
			{ "walk_command", new[] { "walk", "stroll", "step", "amble", "stride", "wander", "saunter", "march", "pace", "tread" } },
			{ "run_command", new[] { "run", "dash", "sprint", "hurry", "race", "bolt", "jog", "rush", "scramble", "hustle" } },
			{ "draw_command", new[] { "draw", "sketch", "illustrate", "trace", "outline", "doodle", "render", "depict", "paint", "design" } },
			{ "write_command", new[] { "write", "compose", "pen", "draft", "scribe", "jot down", "record", "note", "inscribe", "author" } },
			{ "say_command", new[] { "say", "tell", "speak", "utter", "voice", "express", "state", "declare", "announce", "mention" } },
			{ "stop_command", new[] { "stop", "halt", "cease", "pause", "end", "quit", "break off", "discontinue", "freeze", "terminate" } },
			{ "catch_command", new[] { "catch", "grab", "seize", "snag", "capture", "trap", "grasp", "intercept", "clutch", "hook" } },
			{ "throw_command", new[] { "throw", "toss", "hurl", "fling", "pitch", "cast", "launch", "propel", "chuck", "sling" } },
			{ "put_command", new[] { "put", "place", "set", "lay", "position", "deposit", "stick", "arrange", "plant", "rest" } },
			{ "move_command", new[] { "move", "shift", "relocate", "transfer", "transport", "displace", "carry", "slide", "adjust", "reposition", "drag", "push", "pull", "nudge", "move to", "send", "pan" } },
			{ "mix_command", new[] { "mix", "blend", "combine", "stir", "merge", "fuse", "shuffle", "integrate", "mingle", "jumble" } },
			{ "replace_command", new[] { "replace", "substitute", "swap", "exchange", "switch", "renew", "update", "override", "supplant", "trade" } },
			{ "turn_command", new[] { "turn", "rotate", "spin", "twist", "pivot", "revolve", "swing", "shift", "flip", "curve", "roll", "yaw", "orbit", "tumble", "spin around", "reorient" } },
			{ "reverse_command", new[] { "reverse", "undo", "backtrack", "invert", "flip", "revert", "go back", "turn back", "opposite", "rewind", "reflect", "turn it around", "switch direction" } },
			{ "combine_command", new[] { "combine", "merge", "join", "unite", "blend", "fuse", "integrate", "mix", "connect", "link" } },
			{ "break_command", new[] { "break", "split", "crack", "shatter", "smash", "divide", "fragment", "burst", "snap", "rupture" } },
			{ "attach_command", new[] { "attach", "connect", "join", "link", "fasten", "secure", "bind", "tie", "affix", "stick" } },
			{ "connect_command", new[] { "connect", "link", "join", "attach", "unite", "tie", "bridge", "couple", "hook up", "interface" } },
			{ "order_command", new[] { "order", "arrange", "sort", "organize", "sequence", "align", "rank", "structure", "systematize", "prioritize" } },
			{ "sort_command", new[] { "sort", "arrange", "order", "organize", "classify", "group", "rank", "categorize", "sequence", "tidy" } },
			{ "filter_command", new[] { "filter", "screen", "sift", "sort", "strain", "refine", "select", "narrow down", "weed out", "purify" } },
			{ "remove_command", new[] { "remove", "delete", "extract", "take away", "eliminate", "discard", "clear", "erase", "subtract", "evict" } },
			{ "append_command", new[] { "append", "add", "attach", "tack on", "include", "extend", "supplement", "annex", "join", "affix" } },
			{ "back_command", new[] { "back", "go back", "return", "reverse", "retreat", "move back", "step back", "revert", "backtrack", "withdraw" } },
			{ "forward_command", new[] { "forward", "advance", "move forward", "proceed", "go ahead", "push forward", "progress", "step forward", "continue", "forge ahead" } },
			{ "toward_command", new[] { "toward", "towards", "approach", "head toward", "move toward", "go toward", "near", "advance to", "face", "aim for" } },
			{ "away_command", new[] { "away", "move away", "retreat", "back off", "distance", "depart", "withdraw", "go away", "step back", "flee" } },
			{ "fast_command", new[] { "fast", "quick", "swift", "hurry", "speedy", "rapid", "brisk", "accelerate", "rush", "hasten" } },
			{ "slow_command", new[] { "slow", "decelerate", "ease up", "reduce speed", "slow down", "slack off", "take it easy", "moderate", "relax", "steady" } },
			{ "slowly_command", new[] { "slowly", "gradually", "gently", "at a slow pace", "leisurely", "steadily", "calmly", "deliberately", "carefully", "unhurried" } },
			{ "speed_up_command", new[] { "speed up", "accelerate", "hurry", "quicken", "rush", "hasten", "boost", "fast track", "expedite", "pick up pace" } },
			{ "cancel_command", new[] { "cancel", "abort", "call off", "stop", "terminate", "scrap", "annul", "void", "rescind", "halt" } },
			{ "flip_command", new[] { "flip", "turn over", "invert", "reverse", "switch", "rotate", "upend", "capsize", "overturn", "spin", "symmetry" } },
			{ "twist_command", new[] { "twist", "turn", "rotate", "spin", "coil", "curl", "wind", "swirl", "pivot", "wrench" } },
			{ "right_command", new[] { "right", "turn right", "go right", "move right", "veer right", "shift right", "face right", "angle right", "lean right", "steer right" } },
			{ "left_command", new[] { "left", "turn left", "go left", "move left", "veer left", "shift left", "face left", "angle left", "lean left", "steer left" } },
			{ "up_command", new[] { "up", "rise", "ascend", "go up", "climb", "lift", "elevate", "soar", "move up", "raise" } },
			{ "down_command", new[] { "down", "descend", "lower", "go down", "drop", "sink", "fall", "move down", "decline", "dip" } },
			{ "diagonal_command", new[] { "diagonal", "slant", "angle", "cross", "skew", "tilt", "incline", "slope", "cut across", "oblique" } },
			{ "next_to_command", new[] { "next to", "beside", "alongside", "near", "by", "adjacent to", "close to", "side by side", "neighboring", "abutting" } },
			{ "insert_command", new[] { "insert", "add", "place", "put in", "embed", "introduce", "inject", "implant", "slot in", "incorporate" } },
			{ "beside_command", new[] { "beside", "next to", "alongside", "by", "near", "adjacent to", "side by side", "close to", "neighboring", "parallel to" } },
			{ "separate_command", new[] { "separate", "divide", "split", "part", "break apart", "detach", "isolate", "sever", "disconnect", "segment" } },
			{ "detach_command", new[] { "detach", "separate", "remove", "unhook", "disconnect", "unfasten", "untie", "disengage", "free", "loosen" } },
			{ "extend_command", new[] { "extend", "lengthen", "stretch", "expand", "prolong", "elongate", "widen", "increase", "broaden", "reach out", "enlarge", "bigger", "upscale" } },
			{ "shrink_command", new[] { "shrink", "reduce", "contract", "decrease", "shorten", "minimize", "compress", "condense", "scale down", "narrow", "smaller", "downscale", "squash" } },
			{ "resize_command", new[] { "resize", "adjust", "scale", "modify", "alter", "change size", "reproportion", "adapt", "reshape", "tweak", "size", "zoom" } },
			{ "slow_down_command", new[] { "slow down", "decelerate", "ease up", "reduce speed", "take it slow", "brake", "moderate", "relax", "slow up", "steady" } },
			{ "calculate_command", new[] { "calculate", "solve", "compute", "figure out", "reckon", "work out", "determine", "tally", "count", "math" } },
			{ "translate_command", new[] { "translate", "interpret", "convert", "render", "rephrase", "transcode", "decode", "transcribe", "express" } },
			{ "transform_command", new[] { "transform", "adapt", "optimize", "convert", "modify", "reshape", "alter", "transfigure", "rework", "refine" } }
		};

        public void ResolutionActions()
        {
            ActionStates.Clear();

            var tokens = Declarations.runtime_user_query ?? new List<string>();

            foreach (var entry in CommandLibrary)
            {
                string commandName = entry.Key;
                string[] triggers = entry.Value;

                // Create a list of all index positions where a trigger word was found
                List<int> foundIndices = new List<int>();

                for (int i = 0; i < tokens.Count; i++)
                {
                    if (triggers.Any(t => string.Equals(tokens[i], t, StringComparison.OrdinalIgnoreCase)))
                    {
                        foundIndices.Add(i);
                    }
                }

                // Only add to the dictionary if we actually found something
                if (foundIndices.Count > 0)
                {
                    ActionStates[commandName] = foundIndices;
                }
            }
        }
    }
}