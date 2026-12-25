using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;


/*
 * Scans the query for specific word or token sequences, flags that logic was matched,
 * and records a basic conclusion (leaving most other logic category methods as empty stubs).
 *
 * When a pattern matches:
 * - "I am here" (LawofIdentityDetection): sets runtime_logic_detected and LawOfIdentityTriggered
 *   to true, records the matched 3-word group in DetectedPropositions (and Proposition if empty),
 *   appends "<words> = <words>" to LogicConclusions, and returns early.
 * - "ifxoryandnotx" (LawofIdentityDetection): if a whitespace-stripped query item contains it,
 *   sets runtime_logic_detected = true and returns early with no proposition or conclusion entry.
 * - "X or Y and not Y" (DisjunctiveSyllogismDetection): sets DisjunctiveSyllogismTriggered = true
 *   (without setting runtime_logic_detected), stores operator and proposition tokens in their
 *   respective lists, and appends [X] to LogicConclusions.
 */

// TODO: Of all the things this function does, it primarily just detects if the x or y and not x sequence is used. this might conflict with a Db function that does the same more dynamically. You need to upscale the detected logic if this file is used, which it seems like it might be.

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public static class LogicDefinitions
    {
        public static List<string> Proposition = new List<string>();
        public static List<string> Or_Object = new List<string>();
        public static List<string> Not_Object = new List<string>();
        public static List<string> And_Object = new List<string>();
        public static List<string> EquivalentTo = new List<string>();
        public static List<string> If_Object = new List<string>();

        // Public static list that can hold sublists of strings for multiple detected proposition instances
        public static List<List<string>> DetectedPropositions = new List<List<string>>();

        // Public static list that can hold sublists of strings for conclusions
        public static List<List<string>> LogicConclusions = new List<List<string>>();

        public static bool DisjunctiveSyllogismTriggered = false;
        public static bool LawOfIdentityTriggered = false;

        // Laws of Thought
        public static List<object> LawOfIdentity = [Proposition, EquivalentTo, Proposition];

        public static List<object> DisjunctiveSyllogism = [Proposition, Or_Object, Proposition, And_Object, Not_Object, Proposition];

        public class SequenceConfig
        {
            public List<string> TargetSequences { get; set; } = new();
        }

        public class LogicDetection
        {
            public static bool runtime_logic_detected = false;

            private static List<string> _cachedSequences;

            private static List<string> GetSequences()
            {
                if (_cachedSequences != null) return _cachedSequences;

                try
                {
                    _cachedSequences = new List<string> { "ifxoryandnotx" };
                }
                catch
                {
                    _cachedSequences = new List<string> { "ifxoryandnotx" };
                }

                return _cachedSequences;
            }

            public void LawofIdentityDetection()
            {
                // Clear out previous runtime instances and conclusions for a fresh evaluation
                DetectedPropositions.Clear();
                LogicConclusions.Clear();
                LawOfIdentityTriggered = false;

                if (Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count >= 3)
                {
                    for (int i = 0; i <= Declarations.runtime_user_query.Count - 3; i++)
                    {
                        if (string.Equals(Declarations.runtime_user_query[i], "I", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 1], "am", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 2], "here", StringComparison.OrdinalIgnoreCase))
                        {
                            runtime_logic_detected = true;
                            LawOfIdentityTriggered = true;

                            var singleInstanceProposition = new List<string>
                            {
                                Declarations.runtime_user_query[i],
                                Declarations.runtime_user_query[i + 1],
                                Declarations.runtime_user_query[i + 2]
                            };

                            DetectedPropositions.Add(singleInstanceProposition);

                            if (Proposition.Count == 0)
                            {
                                Proposition.AddRange(singleInstanceProposition);
                            }
                        }
                    }

                    if (LawOfIdentityTriggered)
                    {
                        foreach (var propList in DetectedPropositions)
                        {
                            string propText = string.Join(" ", propList);
                            string conclusionEquation = $"{propText} = {propText}";
                            LogicConclusions.Add(new List<string> { conclusionEquation });
                        }
                        return;
                    }
                }

                var sequences = GetSequences();

                if (Declarations.runtime_user_query == null || sequences.Count == 0)
                    return;

                foreach (var queryItem in Declarations.runtime_user_query)
                {
                    if (string.IsNullOrEmpty(queryItem)) continue;

                    string normalizedQuery = Regex.Replace(queryItem, @"\s+", "");

                    foreach (var seq in sequences)
                    {
                        if (string.IsNullOrEmpty(seq)) continue;

                        string normalizedSeq = Regex.Replace(seq, @"\s+", "");

                        if (normalizedQuery.Contains(normalizedSeq))
                        {
                            runtime_logic_detected = true;
                            return;
                        }
                    }
                }
            }

            public void DisjunctiveSyllogismDetection()
            {
                // Clear out previous runtime instances and conclusions for a fresh evaluation
                DetectedPropositions.Clear();
                LogicConclusions.Clear();
                DisjunctiveSyllogismTriggered = false;

                if (Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count >= 6)
                {
                    for (int i = 0; i <= Declarations.runtime_user_query.Count - 6; i++)
                    {
                        if (string.Equals(Declarations.runtime_user_query[i], "X", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 1], "or", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 2], "Y", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 3], "and", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 4], "not", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(Declarations.runtime_user_query[i + 5], "Y", StringComparison.OrdinalIgnoreCase))
                        {
                            DisjunctiveSyllogismTriggered = true;

                            string xToken = Declarations.runtime_user_query[i];
                            string orToken = Declarations.runtime_user_query[i + 1];
                            string yToken1 = Declarations.runtime_user_query[i + 2];
                            string andToken = Declarations.runtime_user_query[i + 3];
                            string notToken = Declarations.runtime_user_query[i + 4];
                            string yToken2 = Declarations.runtime_user_query[i + 5];

                            // Add components to respective operator lists
                            Or_Object.Add(orToken);
                            And_Object.Add(andToken);
                            Not_Object.Add(notToken);

                            // Group propositions into a sublist
                            var syllogismPropositions = new List<string> { xToken, yToken1, yToken2 };
                            DetectedPropositions.Add(syllogismPropositions);

                            // Append to legacy flat Proposition list
                            Proposition.Add(xToken);
                            Proposition.Add(yToken1);
                            Proposition.Add(yToken2);

                            // --- EVALUATION & CONCLUSION GENERATION ---
                            // Disjunctive Syllogism Rule: X or Y, not Y therefore X
                            string evaluatedConclusion = xToken;
                            LogicConclusions.Add(new List<string> { evaluatedConclusion });
                        }
                    }
                }
            }

            // --- Clean One-Line Callable Wrappers for Logic Categories ---

            public void ProcessLawsOfThought() { }
            public void ProcessBasicEquivalences() { }
            public void ProcessDeMorgansLaws() { }
            public void ProcessAlgebraicLaws() { }
            public void ProcessImplicationLaws() { }
            public void ProcessInferenceRules() { }
            public void ProcessCategoricalReasoning() { }
            public void ProcessLogicalFallacies() { }
        }
    }
}