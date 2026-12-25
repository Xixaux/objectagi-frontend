using System;
using System.Collections.Generic;
using System.Linq;

// Identifies word objects that define cognitive events

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class CognitiveActionTrigger
    {
        // If this list should remain shared/global → keep static (as it is now)
        // If each instance should potentially have its own → remove static
        public static readonly List<string> core_action_types = new List<string>
        {
            "Analyze", "Think", "Synthesize", "Evaluate", "Infer", "Categorize", "Prioritize", "Inhibit", "Filter", "Sustain", "Recall", "Recognize", "Encode", "Consolidate", "Ruminate", "Visualize", "Simulate", "Conceptualize", "Daydream", "Project", "Hypothesize", "Monitor", "Introspect", "Appraise", "Regulate", "Doubt", "Contemplate", "Ponder", "Calculate", "Speculate", "Verify", "Anticipate", "Discern", "Reflect", "Interpret", "Generalize", "Abstract", "Navigate", "Deliberate", "Resolve", "Reconstruct", "Validate", "Extrapolate", "Rationalize", "Assimilate", "Differentiate", "Discriminate", "Classify", "Sequence", "Organize", "Coordinate", "Attend", "Focus", "Scan", "Toggle", "Retrieve", "Rehearse", "Associate", "Identify", "Detect", "Perceive", "Interpret", "Translate", "Paraphrase", "Summarize", "Predict", "Estimate", "Verify", "Assess", "Compare", "Contrast", "Synthesize", "Integrate", "Formulate", "Generate", "Devise", "Invent", "Modify", "Adapt", "Adjust", "Shift", "Update", "Inhibit", "Suppress", "Override", "Initiate", "Execute", "Monitor", "Correct", "Review", "Refine", "Critique", "Justify", "Debate", "Question", "Inquire", "Explore", "Investigate", "Examine", "Probe", "Survey", "Map", "Structure", "Model", "Simulate", "Project", "Forecast", "Imagine", "Envision", "Fantasize", "Dream", "Recall", "Reminisce", "Memorize", "Drill", "Practice", "Master", "Internalize", "Adopt", "Empathize", "Perspective-take", "Mentalize", "Attribute", "Appreciate", "Value", "Believe", "Trust", "Suspect", "Conclude", "Determine", "Decide", "Select", "Choose", "Prefer", "Order", "Sort", "Rank", "Rate", "Score", "Audit", "Inspect", "Scan", "Browse", "Search", "Find", "Locate", "Orient", "Track", "Follow", "Attend", "Concentrate", "Engage", "Immerse", "Absorb", "Digests", "Process", "Compute", "Reason", "Logicize", "Formalize", "Standardize", "Define", "Clarify", "Elaborate", "Expand", "Detail", "Specify"
        };

        public static List<string> CognitiveActionsReferenced { get; set; } = new List<string>();

        private static readonly HashSet<string> _coreActionLookup =
            new HashSet<string>(core_action_types, StringComparer.OrdinalIgnoreCase);

        public static void RecordReferencedCognitiveActions(bool clearExisting = true)
        {
            if (clearExisting)
            {
                CognitiveActionsReferenced.Clear();
            }

            if (Declarations.runtime_user_query == null)
            {
                return;
            }

            for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
            {
                string? rawToken = Declarations.runtime_user_query[i];
                if (string.IsNullOrWhiteSpace(rawToken))
                {
                    continue;
                }

                string cleanedToken = rawToken.Trim().Trim('.', ',', '!');
                if (!string.IsNullOrEmpty(cleanedToken) && _coreActionLookup.Contains(cleanedToken))
                {
                    CognitiveActionsReferenced.Add(cleanedToken);
                }
            }
        }

        public class ActionTriggerMatchResult
        {
            public bool HasMatch { get; set; }
            public List<MatchDetail> Matches { get; set; } = new List<MatchDetail>();

            public override string ToString()
            {
                if (!HasMatch) return "No action trigger words detected.";
                return $"Detected {Matches.Count} trigger word(s): " +
                       string.Join(", ", Matches.Select(m => $"{m.Word} (index {m.Index})"));
            }
        }

        public class MatchDetail
        {
            public string Word { get; set; } = string.Empty;
            public int Index { get; set; } = -1;
            public string NormalizedWord { get; set; } = string.Empty;
        }

        /// <summary>
        /// Faster validation against the hard-coded core_action_types list (no DB call).
        /// </summary>
        public ActionTriggerMatchResult GetCoreActionMatches(IEnumerable<string> queryWords)
        {
            var result = new ActionTriggerMatchResult();
            if (queryWords == null) return result;

            var coreSet = new HashSet<string>(core_action_types, StringComparer.OrdinalIgnoreCase);

            var matches = queryWords
                .Select((w, i) => new { Word = w, Index = i })
                .Where(x =>
                    x.Word != null &&
                    coreSet.Contains(
                        x.Word.Trim()
                         .Trim(new char[] { '.', ',', '!' })
                         .ToLowerInvariant()
                    ))
                .ToList();

            foreach (var m in matches)
            {
                result.Matches.Add(new MatchDetail
                {
                    Word = m.Word,
                    Index = m.Index,
                    NormalizedWord = m.Word.ToLowerInvariant()
                });
            }

            result.HasMatch = result.Matches.Any();
            return result;
        }

        // Optional: convenience methods that now only use the core (in-memory) path
        public ActionTriggerMatchResult GetActionTriggerMatches(IEnumerable<string> queryWords)
        {
            return GetCoreActionMatches(queryWords);
        }

        public ActionTriggerMatchResult GetActionTriggerMatches()
        {
            return GetCoreActionMatches(Declarations.runtime_user_query);
        }

        public bool HasMatchingActionTrigger(IEnumerable<string> queryWords)
        {
            return GetCoreActionMatches(queryWords).HasMatch;
        }

        public bool HasMatchingActionTrigger()
        {
            return GetCoreActionMatches(Declarations.runtime_user_query).HasMatch;
        }
    }
}