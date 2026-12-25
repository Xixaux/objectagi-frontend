using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class CoreMeaningTranslator
    {
        private static readonly Dictionary<string, string> expressionToCoreActions = new(StringComparer.OrdinalIgnoreCase)
        {
            // (!) these must be tethered to core word objects
            // TODO: tether to core word objects
            { "put out the", "output" },
            { "take away",   "delete"  }
        };

        // ────────────────────────────────────────────────
        // 1. Core Action Synonym Lists
        // ────────────────────────────────────────────────
        public static List<string> Create = new List<string> { "Create" };
        public static List<string> Add = new List<string> { "Add" };
        public static List<string> New = new List<string> { "New" };
        public static List<string> Spawn = new List<string> { "Spawn" };
        public static List<string> Make = new List<string> { "Make" };
        public static List<string> Generate = new List<string> { "Generate" };
        public static List<string> Insert = new List<string> { "Insert" };
        public static List<string> Place = new List<string> { "Place" };
        public static List<string> Put = new List<string> { "Put" };
        public static List<string> Instantiate = new List<string> { "Instantiate" };
        public static List<string> BringIn = new List<string> { "BringIn" };
        public static List<string> AddNew = new List<string> { "AddNew" };
        public static List<string> CreateNew = new List<string> { "CreateNew" };
        public static List<string> Drop = new List<string> { "Drop" };
        public static List<string> Summon = new List<string> { "Summon" };

        public static List<string> Duplicate = new List<string> { "Duplicate" };
        public static List<string> Copy = new List<string> { "Copy" };
        public static List<string> Clone = new List<string> { "Clone" };
        public static List<string> Replicate = new List<string> { "Replicate" };
        public static List<string> MakeCopy = new List<string> { "MakeCopy" };
        public static List<string> Paste = new List<string> { "Paste" };
        public static List<string> Dup = new List<string> { "Dup" };
        public static List<string> Double = new List<string> { "Double" };
        public static List<string> MultiplyOne = new List<string> { "MultiplyOne" };
        public static List<string> Instance = new List<string> { "Instance" };
        public static List<string> CloneIt = new List<string> { "CloneIt" };
        public static List<string> CopyThis = new List<string> { "CopyThis" };
        public static List<string> DuplicateThis = new List<string> { "DuplicateThis" };
        public static List<string> MakeAnother = new List<string> { "MakeAnother" };

        public static List<string> Delete = new List<string> { "Delete" };
        public static List<string> Remove = new List<string> { "Remove" };
        public static List<string> Erase = new List<string> { "Erase" };
        public static List<string> GetRidOf = new List<string> { "GetRidOf" };
        public static List<string> Eliminate = new List<string> { "Eliminate" };
        public static List<string> Wipe = new List<string> { "Wipe" };
        public static List<string> Clear = new List<string> { "Clear" };
        public static List<string> Trash = new List<string> { "Trash" };
        public static List<string> Discard = new List<string> { "Discard" };
        public static List<string> Purge = new List<string> { "Purge" };
        public static List<string> Destroy = new List<string> { "Destroy" };
        public static List<string> Kill = new List<string> { "Kill" };
        public static List<string> Bin = new List<string> { "Bin" };
        public static List<string> Dispose = new List<string> { "Dispose" };
        public static List<string> Obliterate = new List<string> { "Obliterate" };
        public static List<string> Nuke = new List<string> { "Nuke" };

        public static List<string> Move = new List<string> { "Move" };
        public static List<string> Translate = new List<string> { "Translate" };
        public static List<string> Drag = new List<string> { "Drag" };
        public static List<string> Shift = new List<string> { "Shift" };
        public static List<string> Slide = new List<string> { "Slide" };
        public static List<string> Push = new List<string> { "Push" };
        public static List<string> Pull = new List<string> { "Pull" };
        public static List<string> Nudge = new List<string> { "Nudge" };
        public static List<string> Relocate = new List<string> { "Relocate" };
        public static List<string> Reposition = new List<string> { "Reposition" };
        public static List<string> MoveTo = new List<string> { "MoveTo" };
        public static List<string> Send = new List<string> { "Send" };
        public static List<string> Transport = new List<string> { "Transport" };
        public static List<string> Displace = new List<string> { "Displace" };
        public static List<string> Pan = new List<string> { "Pan" };

        public static List<string> Rotate = new List<string> { "Rotate" };
        public static List<string> Spin = new List<string> { "Spin" };
        public static List<string> Turn = new List<string> { "Turn" };
        public static List<string> Twist = new List<string> { "Twist" };
        public static List<string> Roll = new List<string> { "Roll" };
        public static List<string> Yaw = new List<string> { "Yaw" };
        public static List<string> Pitch = new List<string> { "Pitch" };
        public static List<string> Orbit = new List<string> { "Orbit" };
        public static List<string> Swing = new List<string> { "Swing" };
        public static List<string> Reorient = new List<string> { "Reorient" };
        public static List<string> RotateAround = new List<string> { "RotateAround" };
        public static List<string> SpinIt = new List<string> { "SpinIt" };
        public static List<string> TurnAround = new List<string> { "TurnAround" };
        public static List<string> Tumble = new List<string> { "Tumble" };
        public static List<string> Pivot = new List<string> { "Pivot" };

        public static List<string> Scale = new List<string> { "Scale" };
        public static List<string> Resize = new List<string> { "Resize" };
        public static List<string> Size = new List<string> { "Size" };
        public static List<string> Grow = new List<string> { "Grow" };
        public static List<string> Shrink = new List<string> { "Shrink" };
        public static List<string> Enlarge = new List<string> { "Enlarge" };
        public static List<string> Reduce = new List<string> { "Reduce" };
        public static List<string> Bigger = new List<string> { "Bigger" };
        public static List<string> Smaller = new List<string> { "Smaller" };
        public static List<string> Zoom = new List<string> { "Zoom" };
        public static List<string> Upscale = new List<string> { "Upscale" };
        public static List<string> Downscale = new List<string> { "Downscale" };
        public static List<string> Stretch = new List<string> { "Stretch" };
        public static List<string> Squash = new List<string> { "Squash" };
        public static List<string> ScaleUp = new List<string> { "ScaleUp" };
        public static List<string> ScaleDown = new List<string> { "ScaleDown" };

        public static List<string> Mirror = new List<string> { "Mirror" };
        public static List<string> Flip = new List<string> { "Flip" };
        public static List<string> Reverse = new List<string> { "Reverse" };
        public static List<string> Reflect = new List<string> { "Reflect" };
        public static List<string> Invert = new List<string> { "Invert" };
        public static List<string> Symmetry = new List<string> { "Symmetry" };
        public static List<string> MirrorAcross = new List<string> { "MirrorAcross" };
        public static List<string> FlipOver = new List<string> { "FlipOver" };
        public static List<string> MirrorIt = new List<string> { "MirrorIt" };
        public static List<string> ReflectIt = new List<string> { "ReflectIt" };
        public static List<string> TurnInsideOut = new List<string> { "TurnInsideOut" };
        public static List<string> FlipHorizontally = new List<string> { "FlipHorizontally" };
        public static List<string> FlipVertically = new List<string> { "FlipVertically" };
        public static List<string> MirrorAlong = new List<string> { "MirrorAlong" };

        public static List<string> Group = new List<string> { "Group" };
        public static List<string> GroupTogether = new List<string> { "GroupTogether" };
        public static List<string> Combine = new List<string> { "Combine" };
        public static List<string> Bundle = new List<string> { "Bundle" };
        public static List<string> Collect = new List<string> { "Collect" };
        public static List<string> Gather = new List<string> { "Gather" };
        public static List<string> Pack = new List<string> { "Pack" };
        public static List<string> Cluster = new List<string> { "Cluster" };
        public static List<string> FormGroup = new List<string> { "FormGroup" };

        public static List<string> Merge = new List<string> { "Merge" };
        public static List<string> Fuse = new List<string> { "Fuse" };
        public static List<string> Join = new List<string> { "Join" };
        public static List<string> Unite = new List<string> { "Unite" };
        public static List<string> CombineIntoOne = new List<string> { "CombineIntoOne" };
        public static List<string> Consolidate = new List<string> { "Consolidate" };
        public static List<string> Blend = new List<string> { "Blend" };
        public static List<string> Weld = new List<string> { "Weld" };
        public static List<string> Absorb = new List<string> { "Absorb" };
        public static List<string> Incorporate = new List<string> { "Incorporate" };

        public static List<string> Align = new List<string> { "Align" };
        public static List<string> AlignLeft = new List<string> { "AlignLeft" };
        public static List<string> AlignRight = new List<string> { "AlignRight" };
        public static List<string> AlignTop = new List<string> { "AlignTop" };
        public static List<string> AlignBottom = new List<string> { "AlignBottom" };
        public static List<string> AlignCenter = new List<string> { "AlignCenter" };
        public static List<string> AlignMiddle = new List<string> { "AlignMiddle" };
        public static List<string> SnapTo = new List<string> { "SnapTo" };
        public static List<string> Distribute = new List<string> { "Distribute" };
        public static List<string> Straighten = new List<string> { "Straighten" };
        public static List<string> LineUp = new List<string> { "LineUp" };
        public static List<string> Arrange = new List<string> { "Arrange" };

        public static List<string> Select = new List<string> { "Select" };
        public static List<string> SelectAll = new List<string> { "Select.All" };
        public static List<string> SelectNone = new List<string> { "Select.None" };
        public static List<string> Logic = new List<string> { "Logic" };
        public static List<string> LogicIf = new List<string> { "Logic.If" };
        public static List<string> LogicAnd = new List<string> { "Logic.And" };
        public static List<string> LogicOr = new List<string> { "Logic.Or" };
        public static List<string> LogicElse = new List<string> { "Logic.Else" };
        public static List<string> LogicNot = new List<string> { "Logic.Not" };

        // ────────────────────────────────────────────────
        // 2. Central Registry
        // Bundles all individual lists into a queryable lookup.
        // Because these are references, adding strings to any of the 
        // static lists above will automatically reflect here.
        // ────────────────────────────────────────────────
        private static readonly Dictionary<string, List<string>> CategoryRegistry = new(StringComparer.OrdinalIgnoreCase)
        {
            // Create
            { "Create", Create }, { "Add", Add }, { "New", New }, { "Spawn", Spawn },
            { "Make", Make }, { "Generate", Generate }, { "Insert", Insert }, { "Place", Place },
            { "Put", Put }, { "Instantiate", Instantiate }, { "BringIn", BringIn }, { "AddNew", AddNew },
            { "CreateNew", CreateNew }, { "Drop", Drop }, { "Summon", Summon },

            // Duplicate
            { "Duplicate", Duplicate }, { "Copy", Copy }, { "Clone", Clone }, { "Replicate", Replicate },
            { "MakeCopy", MakeCopy }, { "Paste", Paste }, { "Dup", Dup }, { "Double", Double },
            { "MultiplyOne", MultiplyOne }, { "Instance", Instance }, { "CloneIt", CloneIt },
            { "CopyThis", CopyThis }, { "DuplicateThis", DuplicateThis }, { "MakeAnother", MakeAnother },

            // Delete
            { "Delete", Delete }, { "Remove", Remove }, { "Erase", Erase }, { "GetRidOf", GetRidOf },
            { "Eliminate", Eliminate }, { "Wipe", Wipe }, { "Clear", Clear }, { "Trash", Trash },
            { "Discard", Discard }, { "Purge", Purge }, { "Destroy", Destroy }, { "Kill", Kill },
            { "Bin", Bin }, { "Dispose", Dispose }, { "Obliterate", Obliterate }, { "Nuke", Nuke },

            // Move
            { "Move", Move }, { "Translate", Translate }, { "Drag", Drag }, { "Shift", Shift },
            { "Slide", Slide }, { "Push", Push }, { "Pull", Pull }, { "Nudge", Nudge },
            { "Relocate", Relocate }, { "Reposition", Reposition }, { "MoveTo", MoveTo }, { "Send", Send },
            { "Transport", Transport }, { "Displace", Displace }, { "Pan", Pan },

            // Rotate
            { "Rotate", Rotate }, { "Spin", Spin }, { "Turn", Turn }, { "Twist", Twist },
            { "Roll", Roll }, { "Yaw", Yaw }, { "Pitch", Pitch }, { "Orbit", Orbit },
            { "Swing", Swing }, { "Reorient", Reorient }, { "RotateAround", RotateAround }, { "SpinIt", SpinIt },
            { "TurnAround", TurnAround }, { "Tumble", Tumble }, { "Pivot", Pivot },

            // Scale
            { "Scale", Scale }, { "Resize", Resize }, { "Size", Size }, { "Grow", Grow },
            { "Shrink", Shrink }, { "Enlarge", Enlarge }, { "Reduce", Reduce }, { "Bigger", Bigger },
            { "Smaller", Smaller }, { "Zoom", Zoom }, { "Upscale", Upscale }, { "Downscale", Downscale },
            { "Stretch", Stretch }, { "Squash", Squash }, { "ScaleUp", ScaleUp }, { "ScaleDown", ScaleDown },

            // Mirror
            { "Mirror", Mirror }, { "Flip", Flip }, { "Reverse", Reverse }, { "Reflect", Reflect },
            { "Invert", Invert }, { "Symmetry", Symmetry }, { "MirrorAcross", MirrorAcross }, { "FlipOver", FlipOver },
            { "MirrorIt", MirrorIt }, { "ReflectIt", ReflectIt }, { "TurnInsideOut", TurnInsideOut },
            { "FlipHorizontally", FlipHorizontally }, { "FlipVertically", FlipVertically }, { "MirrorAlong", MirrorAlong },

            // Group
            { "Group", Group }, { "GroupTogether", GroupTogether }, { "Combine", Combine }, { "Bundle", Bundle },
            { "Collect", Collect }, { "Gather", Gather }, { "Pack", Pack }, { "Cluster", Cluster }, { "FormGroup", FormGroup },

            // Merge
            { "Merge", Merge }, { "Fuse", Fuse }, { "Join", Join }, { "Unite", Unite },
            { "CombineIntoOne", CombineIntoOne }, { "Consolidate", Consolidate }, { "Blend", Blend },
            { "Weld", Weld }, { "Absorb", Absorb }, { "Incorporate", Incorporate },

            // Align
            { "Align", Align }, { "AlignLeft", AlignLeft }, { "AlignRight", AlignRight }, { "AlignTop", AlignTop },
            { "AlignBottom", AlignBottom }, { "AlignCenter", AlignCenter }, { "AlignMiddle", AlignMiddle },
            { "SnapTo", SnapTo }, { "Distribute", Distribute }, { "Straighten", Straighten },
            { "LineUp", LineUp }, { "Arrange", Arrange },

            // Select & Logic
            { "Select", Select }, { "SelectAll", SelectAll }, { "SelectNone", SelectNone },
            { "Logic", Logic }, { "LogicIf", LogicIf }, { "LogicAnd", LogicAnd },
            { "LogicOr", LogicOr }, { "LogicElse", LogicElse }, { "LogicNot", LogicNot }
        };

        // ────────────────────────────────────────────────
        // 3. Execution Methods
        // ────────────────────────────────────────────────
        public void MapToCore()
        {
            Declarations.runtime_user_interpreted_actions.Clear();

            foreach (string rawInput in Declarations.runtime_user_query)
            {
                // First pass: Phrase substitution from expressionToCoreActions
                string processedInput = rawInput;
                foreach (var kv in expressionToCoreActions)
                {
                    processedInput = processedInput.Replace(kv.Key, kv.Value, StringComparison.OrdinalIgnoreCase);
                }

                string matchedCategory = null;

                // Second pass: Match processed string against any registered synonym list
                foreach (var category in CategoryRegistry)
                {
                    string categoryName = category.Key;
                    List<string> synonymList = category.Value;

                    // Case-insensitive check against each item in the current category list
                    bool isMatch = synonymList.Any(synonym =>
                        string.Equals(synonym, processedInput, StringComparison.OrdinalIgnoreCase)
                    );

                    if (isMatch)
                    {
                        matchedCategory = categoryName;
                        break;
                    }
                }

                // Add the resolved canonical category name, or retain the string if no category matched
                Declarations.runtime_user_interpreted_actions.Add(matchedCategory ?? processedInput);
            }
        }

        public void MapToCoreUsingJoinedString()
        {
            Declarations.runtime_user_interpreted_actions.Clear();

            if (Declarations.runtime_user_query.Count == 0)
                return;

            string fullText = Declarations.runtime_user_query_as_string
                ?? string.Join(" ", Declarations.runtime_user_query);

            string resultText = fullText;

            foreach (var kv in expressionToCoreActions)
            {
                resultText = resultText.Replace(
                    kv.Key,
                    kv.Value,
                    StringComparison.OrdinalIgnoreCase
                );
            }

            var convertedLines = resultText
                .Split(new[] { '.', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s));

            Declarations.runtime_user_interpreted_actions.AddRange(convertedLines);
        }
    }
}