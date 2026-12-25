using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class TestActionCommands
    {
        public static List<string> PromptTestSample = new List<string>
        {
            // Paragraph 1
            "The", "twilight", "over", "Blackwood", "Ridge", "did", "not", "fall", "so", "much", "as", "it", "congealed,", "bleeding", "into", "the", "valley", "like", "ink", "pressed", "into", "damp", "parchment.",
            "At", "the", "edge", "of", "the", "timberline", "stood", "a", "weathered", "stone", "watchtower,", "its", "iron-reinforced", "door", "groaning", "under", "the", "weight", "of", "an", "autumn", "breeze", "that", "smelled", "sharply", "of", "pine", "sap", "and", "impending", "rain.",
            "Inside,", "Silas", "adjusted", "the", "glass", "lamp", "on", "his", "workbench,", "the", "amber", "halo", "illuminating", "a", "constellation", "of", "brass", "gears,", "delicate", "springs,", "and", "faded", "vellum", "maps.",
            "For", "three", "decades,", "he", "had", "served", "as", "the", "region’s", "lone", "Keeper", "of", "the", "Beacon,", "a", "massive", "mechanical", "lantern", "atop", "the", "tower", "designed", "to", "pierce", "the", "dense", "alpine", "fogs", "and", "guide", "midnight", "travelers", "safely", "through", "the", "treacherous", "pass.",
            "Tonight,", "however,", "the", "barometer", "had", "plunged", "to", "an", "unnatural", "low,", "and", "the", "air", "carried", "a", "low,", "metallic", "hum", "that", "made", "the", "fine", "hairs", "on", "his", "arms", "stand", "on", "end.",

            // Paragraph 2
            "As", "midnight", "approached,", "the", "sky", "dissolved", "into", "a", "swirling", "vortex", "of", "slate-grey", "clouds,", "and", "a", "tempest", "unleashed", "its", "full", "fury", "against", "the", "ridge.",
            "Horizontal", "rain", "lashed", "the", "narrow", "slit", "windows,", "while", "violent", "squalls", "shook", "the", "ancient", "foundation", "of", "the", "tower.",
            "High", "above", "the", "living", "quarters,", "in", "the", "open-air", "dome,", "the", "great", "Beacon", "pulsed", "rhythmically,", "its", "polished", "silver", "mirrors", "casting", "sweeping", "beams", "across", "the", "roaring", "abyss.",
            "Silas", "climbed", "the", "winding", "spiral", "staircase", "to", "perform", "his", "hourly", "inspection,", "his", "heavy", "leather", "boots", "thudding", "softly", "against", "the", "worn", "stone", "steps.",
            "But", "as", "he", "stepped", "onto", "the", "iron", "catwalk", "of", "the", "lamp", "room,", "a", "jagged", "streak", "of", "violet", "lightning", "shattered", "the", "darkness,", "striking", "the", "copper", "spire", "directly", "above.",
            "The", "shockwave", "rattled", "his", "teeth,", "followed", "immediately", "by", "a", "sickening", "screech", "of", "grinding", "gears", "as", "the", "primary", "drive", "assembly", "locked", "up,", "plunging", "the", "pass", "into", "total,", "suffocating", "darkness.",

            // Paragraph 3
            "Panic", "surged", "through", "Silas’s", "veins,", "sharp", "and", "cold,", "as", "he", "heard", "the", "distant,", "echoing", "blast", "of", "a", "locomotive", "horn", "far", "down", "in", "the", "gorge.",
            "The", "Midnight", "Express", "was", "approaching", "the", "deadly", "horseshoe", "curve", "at", "the", "foot", "of", "the", "ridge—a", "turn", "it", "could", "never", "navigate", "in", "pitch", "darkness", "without", "the", "Beacon’s", "alignment", "mark.",
            "Heart", "pounding", "against", "his", "ribs,", "Silas", "scrambled", "beneath", "the", "housing", "of", "the", "main", "mechanism,", "where", "the", "air", "reeked", "of", "scorched", "oil", "and", "ozone.",
            "The", "primary", "drive", "gear", "had", "seized,", "its", "bronze", "teeth", "jammed", "tight", "against", "a", "warped", "iron", "spindle.",
            "With", "the", "storm", "screaming", "through", "the", "broken", "glass", "panes", "and", "icy", "water", "drenching", "his", "back,", "he", "grabbed", "a", "heavy", "iron", "pry", "bar.",
            "He", "threw", "his", "entire", "body", "weight", "against", "the", "lever", "once,", "twice,", "his", "muscles", "straining", "to", "the", "absolute", "breaking", "point", "as", "the", "train's", "whistle", "wailed", "again,", "much", "closer", "this", "time,", "screaming", "its", "urgency", "into", "the", "gale.",

            // Paragraph 4
            "With", "a", "final,", "desperate", "heave", "and", "a", "spray", "of", "brilliant", "sparks,", "the", "jammed", "gear", "sheared", "free,", "throwing", "Silas", "backward", "onto", "the", "slick", "iron", "floor.",
            "Without", "missing", "a", "beat,", "he", "scrambled", "to", "his", "feet,", "grabbed", "the", "manual", "crank", "wheel,", "and", "began", "to", "spin", "it", "with", "furious,", "relentless", "rhythm.",
            "Sweat", "stung", "his", "eyes", "as", "he", "forced", "his", "aching", "shoulders", "to", "supply", "the", "momentum", "normally", "provided", "by", "the", "clockwork", "weights.",
            "Above", "him,", "the", "massive", "brass", "assembly", "slowly", "began", "to", "turn,", "and", "with", "a", "brilliant,", "white-hot", "flare,", "the", "arc-lamp", "reignited.",
            "The", "wide", "beam", "of", "light", "swept", "out", "across", "the", "storm,", "cutting", "cleanly", "through", "the", "deluge", "just", "as", "the", "locomotive", "rounded", "the", "lower", "bend.",
            "Below,", "the", "train's", "iron", "wheels", "shrieked", "against", "the", "wet", "four", "rails", "as", "the", "engineer,", "finally", "seeing", "the", "bright", "beacon", "beam,", "applied", "the", "emergency", "brakes", "and", "safely", "negotiated", "the", "lethal", "curve.",

            // Paragraph 5
            "By", "the", "time", "the", "storm", "began", "to", "break", "at", "dawn,", "the", "roaring", "winds", "had", "softened", "into", "a", "gentle,", "misty", "drizzle.",
            "Silas", "sat", "exhausted", "on", "the", "top", "step", "of", "the", "tower", "stairs,", "his", "palms", "blistered", "and", "his", "clothing", "soaked", "to", "the", "skin,", "watching", "the", "golden", "rays", "of", "the", "morning", "sun", "pierce", "the", "retreating", "clouds.",
            "Down", "in", "the", "valley,", "the", "train", "sat", "safely", "idling", "at", "the", "station", "platform,", "its", "steam", "venting", "softly", "into", "the", "cool", "morning", "air,", "entirely", "unaware", "of", "how", "close", "it", "had", "come", "to", "disaster.",
            "The", "great", "Beacon", "continued", "its", "steady,", "automated", "spin,", "its", "rhythmic", "click-clack", "echoing", "comfortably", "through", "the", "quiet", "stone", "tower.",
            "Silas", "took", "a", "deep", "breath", "of", "the", "damp,", "fresh", "air,", "closed", "his", "tired", "eyes,", "and", "listened", "to", "the", "peaceful", "dawn", "settling", "over", "Blackwood", "Ridge."
        };

        public static List<string> PromptTestSample_Results = new List<string>();

        public static List<string> ExpressionModifiersLibrary = new List<string>
        {
            "slowly",
            "exhausted",
            "brilliant",
            "dissolved"
        };

        public static Dictionary<string, int> ObjectScale_speed = new Dictionary<string, int>
        {
            { "slowly", 1 },
            { "quickly", 2 },
            { "rapidly", 3 }
        };

        public static Dictionary<string, int> ObjectScale_energy = new Dictionary<string, int>
        {
            { "energetic", 1 },
            { "tired", 2 },
            { "exhausted", 3 }
        };

        public static Dictionary<string, int> ObjectScale_intelligence = new Dictionary<string, int>
        {
            { "dumb", 1 },
            { "clever", 2 },
            { "brilliant", 3 },
            { "genius", 4 }
        };

        public static Dictionary<string, int> ExpressionModifiersFound = new Dictionary<string, int>();
        public static Dictionary<string, int> ExpressionModifiersExaggerated = new Dictionary<string, int>();
        public static Dictionary<string, int> ExistingMaxExaggerationItems = new Dictionary<string, int>();

        // --- Set 1 Unique Disparities as Booleans ---
        public static bool Repeat = false;
        public static bool Skip = false;
        public static bool Add = false;
        public static bool Reverse = false;
        /* public static bool Subtract = false;
        public static bool Divide = false;
        public static bool Multiply = false;
        public static bool Duplicate = false;
        public static bool Add (mathematical context) = false; */
        public static bool Save = false;
        public static bool Match = false;
        public static bool Merge = false;
        public static bool Copy = false;
        public static bool Compare = false;
        public static bool Output = false;
        public static bool Delete = false;
        public static bool Choose = false;
        public static bool Duplicate = false;
        // public static bool Sing = false;
        // public static bool Dance = false;
        // public static bool Speak = false;
        // public static bool Sit = false;
        public static bool Do = false;
        public static bool Find = false;
        public static bool Search = false;
        public static bool Walk = false;
        public static bool Run = false;
        public static bool Draw = false;
        public static bool Write = false;
        public static bool Say = false;
        public static bool Stop = false;
        public static bool Catch = false;
        public static bool Throw = false;
        public static bool Put = false;
        public static bool Mix = false;
        public static bool Replace = false;
 
        public static bool Combine = false;
        public static bool Break = false;
        public static bool Attach = false;
        public static bool Connect = false;
        public static bool Order = false;
        public static bool Sort = false;
        public static bool Filter = false;
        public static bool Remove = false;
        public static bool Append = false;
        public static bool Back = false;
        public static bool Forward = false;
        public static bool Toward = false;
        public static bool Away = false;
        public static bool Fast = false;
        public static bool Slow = false;
        public static bool Slowly = false;
        public static bool SpeedUp = false;
        public static bool Cancel = false;
        public static bool Flip = false;
        public static bool Move = false;
        public static bool Twist = false;

        /*public static bool Right = false;
        public static bool Left = false;
        public static bool Up = false;
        public static bool Down = false;
        public static bool Diagonal = false;
        */
        
        public static bool NextTo = false;
        public static bool Beside = false;
        public static bool Seperate = false;
        public static bool Detach = false;
        public static bool Extend = false;
        public static bool Shrink = false;
        public static bool Resize = false;
        public static bool TurnItAround = false;
        public static bool SlowDown = false;

        // --- Set 2 Unique Disparities as Booleans ---
        public static bool New = false;
        public static bool Spawn = false;
        public static bool Make = false;
        public static bool Generate = false;
        public static bool Instantiate = false;
        public static bool BringIn = false;
        public static bool AddNew = false;
        public static bool CreateNew = false;
        public static bool Drop = false;
        public static bool Summon = false;
        public static bool Erase = false;
        public static bool GetRidOf = false;
        public static bool Eliminate = false;
        public static bool Wipe = false;
        public static bool Clear = false;
        public static bool Trash = false;
        public static bool Discard = false;
        public static bool Purge = false;
        public static bool Destroy = false;
        public static bool Kill = false;
        public static bool Bin = false;
        public static bool Dispose = false;
        public static bool Obliterate = false;
        public static bool Nuke = false;
        public static bool Clone = false;
        public static bool Replicate = false;
        public static bool MakeCopy = false;
        public static bool CopyPaste = false;
        public static bool Dup = false;
        public static bool Double = false;
        public static bool MultiplyOne = false;
        public static bool Instance = false;
        public static bool CloneIt = false;
        public static bool CopyThis = false;
        public static bool DuplicateThis = false;
        public static bool MakeAnother = false;
        public static bool Translate = false;
        public static bool Drag = false;
        public static bool Shift = false;
        public static bool Slide = false;
        public static bool Push = false;
        public static bool Pull = false;
        public static bool Nudge = false;
        public static bool Relocate = false;
        public static bool Reposition = false;
        public static bool MoveTo = false;
        public static bool Send = false;
        public static bool Transport = false;
        public static bool Displace = false;
        public static bool Pan = false;
        public static bool Roll = false;
        public static bool Yaw = false;
        public static bool Pitch = false;
        public static bool Orbit = false;
        public static bool Swing = false;
        public static bool Reorient = false;
        public static bool RotateAround = false;
        public static bool SpinIt = false;
        public static bool TurnAround = false;
        public static bool Tumble = false;
        public static bool Pivot = false;
        public static bool Size = false;
        public static bool Grow = false;
        public static bool Enlarge = false;
        public static bool Bigger = false;
        public static bool Smaller = false;
        public static bool Zoom = false;
        public static bool Upscale = false;
        public static bool Downscale = false;
        public static bool Stretch = false;
        public static bool Squash = false;
        public static bool ScaleUp = false;
        public static bool ScaleDown = false;
        public static bool Reflect = false;
        public static bool Invert = false;
        public static bool Symmetry = false;
        public static bool MirrorAcross = false;
        public static bool FlipOver = false;
        public static bool MirrorIt = false;
        public static bool ReflectIt = false;
        public static bool TurnInsideOut = false;
        public static bool FlipHorizontally = false;
        public static bool FlipVertically = false;
        public static bool MirrorAlong = false;

        // TODO: These need to be added to the program
        public static bool Explain = false;
        public static bool Summarize = false;
        public static bool Clarify = false;
        public static bool Exaggerate = true;


        public void ApplyExaggerate()
        {
            PromptTestSample_Results.Clear();
            ExpressionModifiersFound.Clear();
            ExpressionModifiersExaggerated.Clear();
            ExistingMaxExaggerationItems.Clear();

            var allScales = new[] { ObjectScale_speed, ObjectScale_energy, ObjectScale_intelligence };
            var replacementMap = new Dictionary<string, string>();

            foreach (var sampleWord in PromptTestSample)
            {
                if (ExpressionModifiersLibrary.Contains(sampleWord))
                {
                    foreach (var scale in allScales)
                    {
                        if (scale.TryGetValue(sampleWord, out int foundId))
                        {
                            if (!ExpressionModifiersFound.ContainsKey(sampleWord))
                            {
                                ExpressionModifiersFound.Add(sampleWord, foundId);
                            }

                            int targetExaggeratedId = foundId + 1;
                            bool exaggeratedMatchFound = false;

                            foreach (var kvp in scale)
                            {
                                if (kvp.Value == targetExaggeratedId)
                                {
                                    if (!ExpressionModifiersExaggerated.ContainsKey(kvp.Key))
                                    {
                                        ExpressionModifiersExaggerated.Add(kvp.Key, kvp.Value);
                                    }
                                    replacementMap[sampleWord] = kvp.Key;
                                    exaggeratedMatchFound = true;
                                    break;
                                }
                            }

                            if (!exaggeratedMatchFound)
                            {
                                if (!ExistingMaxExaggerationItems.ContainsKey(sampleWord))
                                {
                                    ExistingMaxExaggerationItems.Add(sampleWord, foundId);
                                }
                            }

                            break;
                        }
                    }
                }
            }

            foreach (var word in PromptTestSample)
            {
                if (replacementMap.TryGetValue(word, out string exaggeratedWord))
                {
                    PromptTestSample_Results.Add(exaggeratedWord);
                }
                else
                {
                    PromptTestSample_Results.Add(word);
                }
            }
        }

        public void TAC()
        {
            if (Exaggerate)
            {
                ApplyExaggerate();
            }
        }


        public void ApplyDelete()
        {
            if (!Delete)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            var targetsToDelete = new HashSet<string> { "Ridge", "sickening" };

            foreach (var word in PromptTestSample)
            {
                if (!targetsToDelete.Contains(word))
                {
                    PromptTestSample_Results.Add(word);
                }
            }
        }

        public void ApplyAdd()
        {
            if (!Add)
            {
                return;
            }

            PromptTestSample_Results.Clear();
            PromptTestSample_Results.AddRange(PromptTestSample);

            PromptTestSample_Results.Add("barnyard");
            PromptTestSample_Results.Add("piglet");
        }

        public void ApplySkip()
        {
            if (!Skip)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            foreach (var word in PromptTestSample)
            {
                if (word == "Ridge" || word == "sickening")
                {
                    continue;
                }

                PromptTestSample_Results.Add(word);
            }
        }

        public void ApplyRepeat()
        {
            if (!Repeat)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            var repeatFocus = new List<string> { "As", "midnight", "approached,", "the", "sky", "dissolved" };
            string repeatFallback = "Nothing to repeat";

            bool sequenceFound = false;

            for (int i = 0; i <= PromptTestSample.Count - repeatFocus.Count; i++)
            {
                bool isMatch = true;
                for (int j = 0; j < repeatFocus.Count; j++)
                {
                    if (PromptTestSample[i + j] != repeatFocus[j])
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                {
                    sequenceFound = true;
                    PromptTestSample_Results.AddRange(PromptTestSample.GetRange(0, i + repeatFocus.Count));
                    PromptTestSample_Results.AddRange(repeatFocus);
                    PromptTestSample_Results.AddRange(PromptTestSample.GetRange(i + repeatFocus.Count, PromptTestSample.Count - (i + repeatFocus.Count)));
                    break;
                }
            }

            if (!sequenceFound)
            {
                PromptTestSample_Results.AddRange(PromptTestSample);
                PromptTestSample_Results.Add(repeatFallback);
            }
        }


        public void ApplyDuplicate()
        {
            if (!Duplicate)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            string duplicateTarget = "Ridge";
            string duplicateFallback = "Nothing to duplicate";
            bool targetFound = false;

            foreach (var word in PromptTestSample)
            {
                PromptTestSample_Results.Add(word);

                if (word == duplicateTarget)
                {
                    PromptTestSample_Results.Add(word);
                    targetFound = true;
                }
            }

            if (!targetFound)
            {
                PromptTestSample_Results.Add(duplicateFallback);
            }
        }

        public void ApplyCompare()
        {
            if (!Compare)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            var comparisonTargets = new List<string> { "Ridge", "sickening", "jammed" };

            // TODO: Define comparison mode and evaluate comparisonTargets against PromptTestSample

            PromptTestSample_Results.AddRange(PromptTestSample);
        }

        public void ApplyMerge()
        {
            if (!Merge)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            string firstToken = "Ridge";
            string secondToken = "sickening";
            string mergedToken = firstToken + secondToken;

            PromptTestSample_Results.AddRange(PromptTestSample);
            PromptTestSample_Results.Add(mergedToken);
        }

        public void ApplyMatch()
        {
            if (!Match)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            string matchTarget = "he";
            var matchedIndices = new List<int>();

            for (int i = 0; i < PromptTestSample.Count; i++)
            {
                if (PromptTestSample[i] == matchTarget)
                {
                    matchedIndices.Add(i);
                }
            }

            // TODO: Use matchedIndices as needed (e.g., logging, highlighting, or index-based operations)

            PromptTestSample_Results.AddRange(PromptTestSample);
        }


        public void ApplyFilter()
        {
            if (!Filter)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            string filterMode = "Include"; // "Include" or "Exclude"
            var includeTargets = new HashSet<string> { "Ridge", "sickening" };
            var excludeTargets = new HashSet<string> { "barnyard", "piglet" };

            if (filterMode == "Include")
            {
                foreach (var word in PromptTestSample)
                {
                    if (includeTargets.Contains(word))
                    {
                        PromptTestSample_Results.Add(word);
                    }
                }
            }
            else if (filterMode == "Exclude")
            {
                foreach (var word in PromptTestSample)
                {
                    if (!excludeTargets.Contains(word))
                    {
                        PromptTestSample_Results.Add(word);
                    }
                }
            }
            else
            {
                PromptTestSample_Results.AddRange(PromptTestSample);
            }
        }

        public void ApplyOutput()
        {
            if (!Output)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            var outputTarget = new List<string> { "the", "living", "quarters,", "in", "the", "open-air" };

            // TODO: output conditions such as all, only, and other filter keywords need to be defined.

            for (int i = 0; i <= PromptTestSample.Count - outputTarget.Count; i++)
            {
                bool isMatch = true;
                for (int j = 0; j < outputTarget.Count; j++)
                {
                    if (PromptTestSample[i + j] != outputTarget[j])
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                {
                    PromptTestSample_Results.AddRange(outputTarget);
                    break;
                }
            }
        }


        public void ApplyCopy()
        {
            if (!Copy)
            {
                return;
            }

            // This function does not pass any output to PromptTestSample_Results,
            // nor does it perform any system-level or clipboard copy operation.
            // It only identifies the focal items the user intends to copy.
            var copyFocalItems = new List<string> { "Ridge", "sickening" };
        }

        public void ApplyMove()
        {
            if (!Move)
            {
                return;
            }

            PromptTestSample_Results.Clear();

            int moveFrom = 4;
            int moveTo = 47;

            if (moveFrom < 0 || moveFrom >= PromptTestSample.Count ||
                moveTo < 0 || moveTo >= PromptTestSample.Count)
            {
                PromptTestSample_Results.AddRange(PromptTestSample);
                return;
            }

            PromptTestSample_Results.AddRange(PromptTestSample);

            string itemToMove = PromptTestSample_Results[moveFrom];
            PromptTestSample_Results.RemoveAt(moveFrom);
            PromptTestSample_Results.Insert(moveTo, itemToMove);
        }


        public void ApplyReverse()
        {
            if (!Reverse)
            {
                return;
            }

            PromptTestSample_Results.Clear();
            PromptTestSample_Results.AddRange(PromptTestSample);

            var reverseSequence = new List<string> { "fall", "so", "much" };

            for (int i = 0; i <= PromptTestSample_Results.Count - reverseSequence.Count; i++)
            {
                bool isMatch = true;
                for (int j = 0; j < reverseSequence.Count; j++)
                {
                    if (PromptTestSample_Results[i + j] != reverseSequence[j])
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                {
                    for (int j = 0; j < reverseSequence.Count; j++)
                    {
                        PromptTestSample_Results[i + j] = reverseSequence[reverseSequence.Count - 1 - j];
                    }
                    break;
                }
            }
        }

        // TODO: Do Separate (requires defining multiple things) and Insert next






    }
}