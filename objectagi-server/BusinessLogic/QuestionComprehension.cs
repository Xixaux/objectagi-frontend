using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QuestionComprehension
    {
        public static List<string> QuestionFormulation = new List<string>();

        public List<string> core_question_precursors = new List<string>
        {
            "what",
            "who",
            "where",
            "when",
            "why",
        };

        public List<string> potential_word_operators = new List<string>
        {
            "could",
            "would",
            "should"
        };

        public bool IdentityPotential;
        public bool IdentifyReason;
        public bool IdentifyMethod;
        public bool IdentifyThing;
        public bool IdentifyEventMarker; // includes 'Time' as a subtype event marker
        public bool IdentifyState;
        public bool LocationMoral;
        public bool ConditionalBool;
        public bool ObjectiveBool;
        public bool PossibilityBool;
        public bool IdentifyStateOfBeing;
        public bool BoolQuestionActiveState;
        public bool BoolQuestionPastState;
        public bool BoolQuestionFutureState;
        public string QuestionHierarchyLevel;

        // TODO: The file essentially just checks the first index position, index position zero, of the list for whether or not it contains question precursor words.If it does, it flags the corresponding word categories as true in terms of Boolean values. It doesn't do anything beyond that, so you need to identify the actual actions.

        // TODO: boolean values may have been set but never used

        // defines actions based on the index position of sequential word objects
        public void QueryOrderActions()
        {
            if (Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count >= 1)
            {
                string word0 = Declarations.runtime_user_query[0].ToLowerInvariant().Trim();

                if (word0 == "who")
                {
                    IdentityPotential = true;
                }

                if (word0 == "where")
                {
                    LocationMoral = true;
                }

                if (word0 == "why")
                {
                    IdentifyReason = true;
                }

                if (word0 == "how")
                {
                    IdentifyMethod = true;
                }

                if (word0 == "what")
                {
                    IdentifyThing = true;
                }

                if (word0 == "when")
                {
                    IdentifyEventMarker = true;
                }

                if (word0 == "is")
                {
                    IdentifyState = true;
                }

                // ────────────────────────────────────────────────
                // Three new standalone modal blocks (as requested)
                // ────────────────────────────────────────────────

                if (word0 == "would") // identify if true under a condition
                {
                    ConditionalBool = true;
                }

                if (word0 == "should") // identify if true to meet an objective
                {
                    ObjectiveBool = true;
                }

                if (word0 == "could") // identify if possible
                {
                    PossibilityBool = true;
                }

                if (word0 == "is") // identify state of being
                {
                    IdentifyStateOfBeing = true;
                }

                if (word0 == "do")
                {
                    BoolQuestionActiveState = true;
                }

                if (word0 == "did")
                {
                    BoolQuestionPastState = true;
                }

                if (word0 == "will")
                {
                    BoolQuestionFutureState = true;
                }
            }
        }
    }
}