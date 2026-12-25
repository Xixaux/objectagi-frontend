using FrontEndObjectAGI.Server.BusinessLogic;
using FrontEndObjectAGI.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

namespace FrontEndObjectAGI.Server
{
    // (!) Converts all runtime cognitive states to verbal output

    /// <summary>
    /// =========================================================================
    /// COGNITIVE OUTPUT DECISION PIPELINE (CognitiveResponseOutput)
    /// =========================================================================
    /// This core pipeline acts as the system's "focused attention mechanism." 
    /// Its sole responsibility during a cognitive cycle is to:
    /// 1. Evaluate all registered system variables across the AGI framework.
    /// 2. Perform a null-check gatekeeper evaluation on each variable.
    /// 3. Assign priority/relevance scores and populate ResponseCandidates, 
    ///    output_expression_scores, and CognitiveResponseObjects (threshold > 35).
    /// 4. Maintain CognitiveResponseProfile as a data payload collector for external integration.
    /// 5. Execute VerbalOutputSchema to initialize the RuntimeCognitiveProfile dictionary, 
    ///    combine the AlgorithmicLetterObject entries, and route to Declarations.AI_Output.
    /// =========================================================================
    /// </summary>
    /// 

    public class CognitiveResponseSignals
    {

        public class CognitiveIslandAuditor

        {   // TODO: MOCK FUNCTION
            // =========================================================================
            // THE BINARY TELEMETRY GRID
            // Purpose: Pure execution-state tracking. Each flag only answers ONE question:
            // "Did this specific island fire during the current execution cycle?"
            // No data payloads, no state passing—just binary execution status lights.
            // =========================================================================
            public static class ExecutionFlags
            {
                public static bool RuntimeCognitiveSummaryExecuted { get; set; } = false;
                public static bool VerbalOutputSchemaExecuted { get; set; } = false;
                public static bool AddSourceWithScoreExecuted { get; set; } = false;

                // Reset phase for the start of a new cycle to prevent "sticky state" bugs
                public static void ResetAll()
                {
                    RuntimeCognitiveSummaryExecuted = false;
                    VerbalOutputSchemaExecuted = false;
                    AddSourceWithScoreExecuted = false;
                }
            }


            // -------------------------------------------------------------------------
            // GLOBAL STORAGE & BUFFERS
            // -------------------------------------------------------------------------

            /// <summary>
            /// Holds the literal string representation of the highest-ranking winning 
            /// cognitive response for the current processing cycle.
            /// </summary>
            public static string statement_response = null;

            /// <summary>
            /// Legacy container retained for schema type consistency across older modules.
            /// </summary>
            public static List<string> SelectedOutputResponse = new List<string>();

            /// <summary>
            /// Comprehensive audit list tracking all active cognitive signals that successfully 
            /// passed the non-null gatekeeper during the current evaluation cycle, storing 
            /// both the component name string and its associated integer priority score.
            /// </summary>
            public static List<(string SignalName, int Score)> ResponseCandidates = new List<(string SignalName, int Score)>();

            /// <summary>
            /// Profile tracking the ID and raw data payload of selected signals (used by external pipeline injections).
            /// </summary>
            public static List<(int ID, string Data)> CognitiveResponseProfile = new List<(int, string)>();

            /// <summary>
            /// Structured container tracking filtered cognitive signals across distinct psychological and logical tiers.
            /// </summary>
            public static class CognitiveResponseObjects
            {
                public static List<(int CognitiveFunctionID, string CognitiveObject_TrustDescriptor, bool Active, string TrustBasis, int IntensityLevel, bool Flag, string Group, double Ratio, int CognitiveImpactScore)> CommunicatingSourceTrust = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_AffectiveState, bool Active, string TriggerSource, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> TriggeredAffectiveState = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_TriggeredEmotion, bool Active, string EmotionTrriggerBasis, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> TriggeredEmotion = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_SelfAwareness_Focus, bool Active, string InvokedObjectLocation, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> SelfAwarenessCategory = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_BelievedItem, bool IsNegated, string BeliefBasis, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> BelievedCommunication = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_FocalPoint, bool EngagementAccepted, string Text, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> CommmunicationEngagementDecision = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_Understood, bool IsNegated, string UnderstandingTrigger, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double UnderstoodRatio, int CognitiveImpactScore)> UnderstoodItems = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_MotiveConclusion, bool Active, string Text, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> QuestionAssessment = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_QuestionAnswer, bool Active, string answerformulation, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> QuestionAnswer = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_AgreementItem, bool IsNegated, string AgreementInvokedObjects, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> StatementAgreementStatus = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_SensoryItem, bool Active, string SensoryCategory, int SpatialLocation, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> InvokedSensoryExperiences = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_LogicConclusionItem, bool Active, string LogicProblem, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> DeducedLogicResults = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_MemoryRecallItem, bool Active, string MemoryCategory, int MemoryIntensityLevel, bool IsCognitiveSystemOverride, string ShortTermOrLongTerm, double MemoryIncrementDistance, int CognitiveImpactScore)> MemoryRecallItems = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_CalculatedResult, bool CalculationReached, string CalculationExpression, int NumberOfOperations, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> CalculativeActions = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_EnergyDescriptor, bool SystemAddedMemory, string EnergySource, int EnergyLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> EnergyStatus = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_FeelingItem, bool Active, string FeelingTarget, int FeelingIntensityLevel, bool IsCognitiveSystemOverride, string Group, double FeelingKey, int CognitiveImpactScore)> FeelingsProfile = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_ImaginationItem, bool Active, string Category, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> ImaginativeProfile = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_SelfAwareFocalObjct, bool Active, string Category, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> SelfAwarenessAssessment = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_ObservationObject, bool Active, string Category, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> ObservationResults = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_OverrideItem, bool Active, string Category, string Group, double eUniverseIncrement, int CognitiveImpactScore)> SystemOverrides = null;

                public static List<(int CognitiveFunctionID, string CognitiveObject_MotiveConclusion, bool Active, string MotiveBasis, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)> MotiveAssessment = null;

                public static void Clear()
                {
                    CommunicatingSourceTrust?.Clear();
                    TriggeredAffectiveState?.Clear();
                    TriggeredEmotion?.Clear();
                    SelfAwarenessCategory?.Clear();
                    BelievedCommunication?.Clear();
                    CommmunicationEngagementDecision?.Clear();
                    UnderstoodItems?.Clear();
                    QuestionAssessment?.Clear();
                    QuestionAnswer?.Clear();
                    StatementAgreementStatus?.Clear();
                    InvokedSensoryExperiences?.Clear();
                    DeducedLogicResults?.Clear();
                    MemoryRecallItems?.Clear();
                    CalculativeActions?.Clear();
                    EnergyStatus?.Clear();
                    FeelingsProfile?.Clear();
                    ImaginativeProfile?.Clear();
                    SelfAwarenessAssessment?.Clear();
                    ObservationResults?.Clear();
                    SystemOverrides?.Clear();
                    MotiveAssessment?.Clear();
                }
            }


            /*
            =============================================================================
            TODO: ARCHITECTURAL NOTE: PIPELINE DISCONNECT & COMPONENT UTILITY ASSESSMENT
            =============================================================================

            1. WHERE THE LOGIC BREAKS (Pipeline Disconnect):
                - RuntimeCognitiveScoring() and CognitiveResponseObjects actively evaluate all 
                  26 system variables, assign scores, and filter items where score > 35.
                - VerbalOutputSchema() completely ignores this filtered data. Instead of 
                  consuming CognitiveResponseObjects, it relies on its hardcoded RuntimeCognitiveProfile 
                  dictionary (combining items A, B, C, and D) to drive the final output.
                - Result: Data flows into CognitiveResponseObjects, but a structural disconnect 
                  blocks it from reaching the final output generator.

            2. WHAT IS CURRENTLY OBSOLETE:
                - Operationally within this class, CognitiveResponseObjects (and the scoring 
                  gatekeeper feeding it) is obsolete for *generating the final output*.
                - However, it is NOT total dead weight if:
                  * External Reporting: Other files/logs in the project rely on reading 
                    CognitiveResponseOutput.CognitiveResponseObjects for debug screens or audit logs.
                  * Internal Pipeline Audit: RuntimeCognitiveScoring() currently functions 
                    as a background telemetry/audit exercise while VerbalOutputSchema() 
                    executes off the hardcoded dictionary payload.
            =============================================================================
            */

            // -------------------------------------------------------------------------
            // PIPELINE EXECUTION METHODS
            // -------------------------------------------------------------------------

            /// <summary>
            /// Clears previous scoring states, audit rosters, profile data, and filtered candidate tiers, 
            /// then evaluates all active system components by passing each one through the null-check gatekeeper.
            /// </summary>


            /// <summary>
            /// Initializes and populates the active cognitive state lists with contextual 8-item summary tuples.
            /// </summary>

            // TODO: ALL TEXT OBJECTS NEED TO BE ALLOCATED TO CATEGORIES. FOR EXAMPLE, "ANGRY ABOUT JOHN MOVING TO MEXICO" ISN'T Emotion: Anger, Trigger: John moving to Mexico, at its core its Trigger Entity: John, Action: Moving, Path: To, Destination: Mexico

            // TODO: Energy, and Communication Decision was incorrectly treated alongside direct response categories like Logic, Memory. Energy encapsulates the ability to give a response, it isn't a category of thought itself. Structure is important



            // TODO: Nothing plugs data into this function. Update
            // -------------------------------------------------------------------------
            // WORD OBJECT LIBRARY
            // Loads the sentence vocabulary from wwwroot\WordObjectLibrary.json.
            // The JSON file is the source of truth; this class only maps stable IDs
            // to the existing Word_* accessors used by the sentence templates.
            // -------------------------------------------------------------------------
            private static class WordObjectLibrary
            {
                private sealed class WordObjectEntry
                {
                    public int WordObjectID { get; set; }
                    public string TextString { get; set; }
                }

                private static readonly Lazy<IReadOnlyDictionary<int, string>> WordEntries =
                    new Lazy<IReadOnlyDictionary<int, string>>(LoadWordEntries);

                public static string GetWord(int wordObjectId)
                {
                    if (!WordEntries.Value.TryGetValue(wordObjectId, out var text))
                    {
                        throw new InvalidDataException(
                            $"WordObjectLibrary.json does not contain WordObjectID {wordObjectId}.");
                    }

                    return text;
                }

                private static IReadOnlyDictionary<int, string> LoadWordEntries()
                {
                    var searchRoots = new[]
                    {
                        Directory.GetCurrentDirectory(),
                        AppContext.BaseDirectory
                    };

                    foreach (var root in searchRoots.Distinct(StringComparer.OrdinalIgnoreCase))
                    {
                        var directory = new DirectoryInfo(root);

                        while (directory != null)
                        {
                            var candidatePath = Path.Combine(
                                directory.FullName,
                                "wwwroot",
                                "WordObjectLibrary.json");

                            if (File.Exists(candidatePath))
                            {
                                return DeserializeWordEntries(candidatePath);
                            }

                            // Also support execution when the current directory is wwwroot.
                            candidatePath = Path.Combine(
                                directory.FullName,
                                "WordObjectLibrary.json");

                            if (File.Exists(candidatePath))
                            {
                                return DeserializeWordEntries(candidatePath);
                            }

                            directory = directory.Parent;
                        }
                    }

                    throw new FileNotFoundException(
                        "Could not locate wwwroot\\WordObjectLibrary.json. " +
                        "Ensure the JSON file is present in the application's wwwroot directory.");
                }

                private static IReadOnlyDictionary<int, string> DeserializeWordEntries(string filePath)
                {
                    var json = File.ReadAllText(filePath);
                    var entries = JsonSerializer.Deserialize<List<WordObjectEntry>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    if (entries == null || entries.Count == 0)
                    {
                        throw new InvalidDataException(
                            $"WordObjectLibrary.json contains no word entries: {filePath}");
                    }

                    if (entries.Any(entry =>
                        entry == null ||
                        entry.WordObjectID <= 0 ||
                        string.IsNullOrWhiteSpace(entry.TextString)))
                    {
                        throw new InvalidDataException(
                            $"WordObjectLibrary.json contains an invalid word entry: {filePath}");
                    }

                    return entries.ToDictionary(
                        entry => entry.WordObjectID,
                        entry => entry.TextString);
                }
            }

            public record WordVocabulary
            {
                // --- Unassociated Word Objects Purely for Sentence Stringing ---
                // Values are loaded from wwwroot\WordObjectLibrary.json by WordObjectID.

                public string Word_I => WordObjectLibrary.GetWord(1);
                public string Word_My => WordObjectLibrary.GetWord(2);
                public string Word_The => WordObjectLibrary.GetWord(3);
                public string Word_Question => WordObjectLibrary.GetWord(4);
                public string Word_Trust => WordObjectLibrary.GetWord(5);
                public string Word_State => WordObjectLibrary.GetWord(6);
                public string Word_Feel => WordObjectLibrary.GetWord(7);
                public string Word_Strongly => WordObjectLibrary.GetWord(8);
                public string Word_Category => WordObjectLibrary.GetWord(9);
                public string Word_Believe => WordObjectLibrary.GetWord(10);
                public string Word_Doubt => WordObjectLibrary.GetWord(11);
                public string Word_Focus => WordObjectLibrary.GetWord(12);
                public string Word_Understand => WordObjectLibrary.GetWord(13);
                public string Word_Struggle => WordObjectLibrary.GetWord(14);
                public string Word_Assessment => WordObjectLibrary.GetWord(15);
                public string Word_Conclusion => WordObjectLibrary.GetWord(16);
                public string Word_Agree => WordObjectLibrary.GetWord(17);
                public string Word_Sense => WordObjectLibrary.GetWord(18);
                public string Word_Dictates => WordObjectLibrary.GetWord(19);
                public string Word_Recall => WordObjectLibrary.GetWord(20);
                public string Word_Calculation => WordObjectLibrary.GetWord(21);
                public string Word_Yielded => WordObjectLibrary.GetWord(22);
                public string Word_Energy => WordObjectLibrary.GetWord(23);
                public string Word_Imagine => WordObjectLibrary.GetWord(24);
                public string Word_SelfAwarenessNote => WordObjectLibrary.GetWord(25);
                public string Word_Observe => WordObjectLibrary.GetWord(26);
                public string Word_SystemOverride => WordObjectLibrary.GetWord(27);
                public string Word_Motive => WordObjectLibrary.GetWord(28);
                public string Word_Is => WordObjectLibrary.GetWord(29);
                public string Word_Logic => WordObjectLibrary.GetWord(30);
                public string Word_Because => WordObjectLibrary.GetWord(31);
                public string Word_DueTo => WordObjectLibrary.GetWord(32);
                public string Word_Regarding => WordObjectLibrary.GetWord(33);
                public string Word_Covering => WordObjectLibrary.GetWord(34);
                public string Word_About => WordObjectLibrary.GetWord(35);
                public string Word_Concerning => WordObjectLibrary.GetWord(36);
                public string Word_As => WordObjectLibrary.GetWord(37);
                public string Word_To => WordObjectLibrary.GetWord(38);
                public string Word_Showing => WordObjectLibrary.GetWord(39);
                public string Word_In => WordObjectLibrary.GetWord(40);
                public string Word_That => WordObjectLibrary.GetWord(41);
                public string Word_Given => WordObjectLibrary.GetWord(42);
                public string Word_Via => WordObjectLibrary.GetWord(43);
                public string Word_From => WordObjectLibrary.GetWord(44);
                public string Word_Within => WordObjectLibrary.GetWord(45);
                public string Word_On => WordObjectLibrary.GetWord(46);
                public string Word_For => WordObjectLibrary.GetWord(47);
                public string Word_Under => WordObjectLibrary.GetWord(48);

                // --- Cognitive Response Regions ---
                public string CognitiveFunction_Trust { get; init; } = "CognitiveFunction_Trust";
                public string CognitiveFunction_Affect { get; init; } = "CognitiveFunction_Affect";
                public string CognitiveFunction_Emotion { get; init; } = "CognitiveFunction_Emotion";
                public string CognitiveFunction_Belief { get; init; } = "CognitiveFunction_Belief";
                public string CognitiveFunction_Understanding { get; init; } = "CognitiveFunction_Understanding";
                public string CognitiveFunction_Question { get; init; } = "CognitiveFunction_Question";
                public string CognitiveFunction_Agreement { get; init; } = "CognitiveFunction_Agreement";
                public string CognitiveFunction_ShortTerm { get; init; } = "CognitiveFunction_ShortTerm";
                public string CognitiveFunction_LongTerm { get; init; } = "CognitiveFunction_LongTerm";
                public string CognitiveFunction_Calculation { get; init; } = "CognitiveFunction_Calculation";
                public string CognitiveFunction_Energy { get; init; } = "CognitiveFunction_Energy";
                public string CognitiveFunction_Motive { get; init; } = "CognitiveFunction_Intent";
                public string CognitiveFunction_Engagement { get; init; } = "CognitiveFunction_Engagement";
                public string CognitiveFunction_Sensory { get; init; } = "CognitiveFunction_Sensory";
                public string CognitiveFunction_Logic { get; init; } = "CognitiveFunction_Logic";
                public string CognitiveFunction_SelfAwareness { get; init; } = "CognitiveFunction_SelfAwareness";


                // COGNITIVE REGION VARIABLES WHICH DIRECTLY CALL FROM EXTERNAL FUNCTIONS

                public string cognitiveobject_believeditem =>
                    string.Join("\n", BeliefSchemas.Learned_and_Believed_Items ?? Enumerable.Empty<string>());

                public string cogobject_logicconclusionitem =>
                    string.Join(", ", LearnedItemRetrieval.core_logical_conclusion ?? Enumerable.Empty<string>());

                public string memorycategory => "TODO MemCat"; // TODO: needs to be changed to a proper memory category

                public string cognitiveobject_motiveconclusion => Cognitive_MotiveAssessment.CombinedMotiveText;

                // Statement agreement properties (keeping your custom logic for Brianna)
                public string mem_not_found_object => string.Join(", ", ThingRegistryLookup.not_found_in_memory_words);

                public string mem_aware_object => string.Join(", ", ThingRegistryLookup.memory_aware_words); // TODO: Does this exist anywhere?

                public string cognitiveobject_agreementitem => AffectiveState_Agreement.CombinedAgreementText;

                public string agreement_invoked_objects => AffectiveState_Agreement.CombinedInvokedText;

                public string cognitiveobject_trustdescriptor => string.Join(" ", AffectiveState_Trust.TrustDescriptor);

                public string trustbasis => string.Join(" ", AffectiveState_Trust.TrustSource);

                public string cognitiveobject_affectivestate => string.Join(", ", AffectiveState_Definitions.TriggeredAffectiveStates);

                public string triggersource => string.Join(", ", AffectiveState_Definitions.TriggerSources);

                public string BeliefBasis =>
                    BeliefSchemas.belief_item.Count > 0
                        ? string.Join(" ", BeliefSchemas.belief_item)
                        : "[NO_DB_BELIEF]";

                public string cognitiveobject_triggeredemotion => string.Join(" ", EmotionTrigger.EmotionTriggerType);

                public string emotiontriggerbasis => string.Join(" ", EmotionTrigger.EmotionTriggerSource);

                public string cognitiveobject_QuestionAnswer => MemoryIndex_QuestionSearch.QuestionLookupResult;

                public string answerformulation => string.Join(" ", QuestionComprehension.QuestionFormulation);

                public string energysource => string.Join(", ", EnergySystem.EnergySource);

                public string motive_basis => string.Join(" ", Cognitive_MotiveAssessment.motive_conclusion);

                public string cognitiveobject_calculatedresult => string.Join(" ", Cognitive_Calculation.CalculatedResult);

                public string calculationexpression => string.Join(" ", Cognitive_Calculation.CalculationExpression);

                public string cognitiveobject_understood { get; init; } = ThingRegistryLookup.CustomDefinition;

                public string understandingtrigger { get; init; } = ThingRegistryLookup.FoxDefinition;

                public string cognitiveobject_energydescriptor { get; init; } = EnergySystem.ActiveEnergyDescriptor;

                public string cognitiveobject_memoryrecallitem => string.Join(" ", "TODO");

                public string cognbject_sensoryitem => string.Join(" ", QueryParsing_Sensory.SensoryFocalItem);

                public string sensorycategory => string.Join(" ", QueryParsing_Sensory.SensoryCategory);

                public string logic_expression => string.Join(" ", LogicDefinitions.LogicConclusions.SelectMany(list => list));

                public string self_awareness_focus_object => string.Join(" ", "TODO");

                public string self_awareness_focal_source => string.Join(" ", "TODO");



            }

            /// <summary>
            /// Provides the centralized vocabulary and string variable registry 
            /// to both summary generation and candidate extraction functions.
            /// </summary>
            public static WordVocabulary WordObjectIndex()
            {
                return new WordVocabulary();
            }

            /* TEMP: TIPS:

                You can use the WordObjectIndex to manually uprank the CognitiveImpactScore,
                then run a query, and use the animal names returned in the front-end query to match it to item placement
                then match the DERs string text with the actual program powering it

            */

            public static void RuntimeCognitiveSummary()
            {
                var item = WordObjectIndex();

                // --- Triggered Affective State ---
                CognitiveResponseObjects.TriggeredAffectiveState = new List<(int CognitiveFunctionID, string CognitiveObject_AffectiveState, bool Active, string TriggerSource, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.TriggeredAffectiveState.Add((
                    82,                     // CognitiveFunctionID
                    item.cognitiveobject_affectivestate,            // CognitiveObject_AffectiveState
                    true,                   // Active
                    item.triggersource,             // TriggerSource
                    210,                    // IntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Affect,      // Group
                    0.82,                   // eUniverseIncrement
                    1120                    // CognitiveImpactScore
                ));

                // --- Communicating Source Trust ---
                CognitiveResponseObjects.CommunicatingSourceTrust = new List<(int CognitiveFunctionID, string CognitiveObject_TrustDescriptor, bool Active, string TrustBasis, int IntensityLevel, bool Flag, string Group, double Ratio, int CognitiveImpactScore)>();
                CognitiveResponseObjects.CommunicatingSourceTrust.Add((
                    95,                     // CognitiveFunctionID
                    item.cognitiveobject_trustdescriptor,            // CognitiveObject_TrustDescriptor
                    true,                   // Active
                    item.trustbasis,              // TrustBasis
                    450,                    // IntensityLevel
                    true,                   // Flag
                    item.CognitiveFunction_Trust,       // Group
                    0.95,                   // Ratio
                    1850                    // CognitiveImpactScore
                ));


                // --- Triggered Emotion ---
                CognitiveResponseObjects.TriggeredEmotion = new List<(int CognitiveFunctionID, string CognitiveObject_TriggeredEmotion, bool Active, string EmotionTrriggerBasis, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.TriggeredEmotion.Add((
                    89,                     // CognitiveFunctionID
                    item.cognitiveobject_triggeredemotion,           // CognitiveObject_TriggeredEmotion
                    true,                   // Active
                    item.emotiontriggerbasis,             // EmotionTrriggerBasis
                    240,                    // IntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Emotion,     // Group
                    0.89,                   // eUniverseIncrement
                    1150                    // CognitiveImpactScore
                ));

                // --- Believed Communication ---
                CognitiveResponseObjects.BelievedCommunication = new List<(int CognitiveFunctionID, string CognitiveObject_BelievedItem, bool IsNegated, string BeliefBasis, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.BelievedCommunication.Add((
                    84,                     // CognitiveFunctionID
                    item.cognitiveobject_believeditem,           // CognitiveObject_BelievedItem
                    false,                  // IsNegated
                    item.BeliefBasis,             // BeliefBasis
                    330,                    // IntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Belief,      // Group
                    0.99,                   // eUniverseIncrement
                    1000                    // CognitiveImpactScore
                ));

                // --- Understood Items ---
                CognitiveResponseObjects.UnderstoodItems = new List<(int CognitiveFunctionID, string CognitiveObject_Understood, bool IsNegated, string UnderstandingTrigger, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double UnderstoodRatio, int CognitiveImpactScore)>();
                CognitiveResponseObjects.UnderstoodItems.Add((
                    97,                     // CognitiveFunctionID
                    item.cognitiveobject_understood,             // CognitiveObject_Understood
                    false,                  // IsNegated
                    item.understandingtrigger,               // UnderstandingTrigger
                    460,                    // IntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Understanding,// Group
                    0.97,                   // UnderstoodRatio
                    1920                    // CognitiveImpactScore
                ));


                // --- Memory Recall Items ---
                CognitiveResponseObjects.MemoryRecallItems = new List<(int CognitiveFunctionID, string CognitiveObject_MemoryRecallItem, bool Active, string MemoryCategory, int MemoryIntensityLevel, bool IsCognitiveSystemOverride, string ShortTermOrLongTerm, double MemoryIncrementDistance, int CognitiveImpactScore)>();
                CognitiveResponseObjects.MemoryRecallItems.Add((
                    91,                     // CognitiveFunctionID
                    item.cognitiveobject_memoryrecallitem,             // CognitiveObject_MemoryRecallItem
                    true,                   // Active
                    item.memorycategory,               // MemoryCategory
                    300,                    // MemoryIntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_ShortTerm,   // ShortTermOrLongTerm
                    0.91,                   // MemoryIncrementDistance
                    1010                    // CognitiveImpactScore
                ));

                // --- Calculative Actions ---
                CognitiveResponseObjects.CalculativeActions = new List<(int CognitiveFunctionID, string CognitiveObject_CalculatedResult, bool CalculationReached, string CalculationExpression, int NumberOfOperations, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.CalculativeActions.Add((
                    88,                     // CognitiveFunctionID
                    item.cognitiveobject_calculatedresult,           // CognitiveObject_CalculatedResult
                    true,                   // CalculationReached
                    item.calculationexpression,              // CalculationExpression
                    270,                    // NumberOfOperations
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Calculation, // Group
                    0.88,                   // eUniverseIncrement
                    1450                    // CognitiveImpactScore
                ));

                // --- Energy Status ---
                CognitiveResponseObjects.EnergyStatus = new List<(int CognitiveFunctionID, string CognitiveObject_EnergyDescriptor, bool SystemAddedMemory, string EnergySource, int EnergyLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.EnergyStatus.Add((
                    83,                     // CognitiveFunctionID
                    item.cognitiveobject_energydescriptor,            // CognitiveObject_EnergyDescriptor
                    true,                   // SystemAddedMemory
                    item.energysource,            // EnergySource
                    500,                    // EnergyLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Energy,      // Group
                    0.96,                   // eUniverseIncrement
                    1780                    // CognitiveImpactScore
                ));

                // --- Self Awareness Category ---
                CognitiveResponseObjects.SelfAwarenessCategory = new List<(int CognitiveFunctionID, string CognitiveObject_SelfAwareness_Focus, bool Active, string InvokedObjectLocation, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.SelfAwarenessCategory.Add((
                    96,                     // CognitiveFunctionID
                    item.self_awareness_focus_object,            // Self Awareness Focus Object
                    true,                   // Active
                    item.self_awareness_focal_source,             // InvokedObjectLocation
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_SelfAwareness,      // Group
                    0.96,                   // eUniverseIncrement
                    1390                    // CognitiveImpactScore
                ));

                // --- Motive Assessment ("Intent") ---
                CognitiveResponseObjects.MotiveAssessment = new List<(int CognitiveFunctionID, string CognitiveObject_MotiveConclusion, bool Active, string MotiveBasis, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.MotiveAssessment.Add((
                    94,                     // CognitiveFunctionID
                    item.cognitiveobject_motiveconclusion,             // CognitiveObject_MotiveConclusion
                    true,                   // Active
                    item.motive_basis,             // Motive Basis (basis for intent conclusion)
                    390,                    // IntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Motive,      // Group
                    0.94,                   // eUniverseIncrement
                    1510                    // CognitiveImpactScore
                ));

                // --- Invoked Sensory Experiences ---
                CognitiveResponseObjects.InvokedSensoryExperiences = new List<(int CognitiveFunctionID, string CognitiveObject_SensoryItem, bool Active, string SensoryCategory, int SpatialLocation, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.InvokedSensoryExperiences.Add((
                    75,                     // CognitiveFunctionID
                    item.cognbject_sensoryitem,           // CognitiveObject_SensoryItem
                    true,                   // Active
                    item.sensorycategory,            // SensoryCategory
                    180,                    // SpatialLocation
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Sensory,     // Group
                    0.75,                   // eUniverseIncrement
                    1210                    // CognitiveImpactScore
                ));

                // --- Deduced Logic Results ---
                CognitiveResponseObjects.DeducedLogicResults = new List<(int CognitiveFunctionID, string CognitiveObject_LogicConclusionItem, bool Active, string LogicProblem, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.DeducedLogicResults.Add((
                    95,                     // CognitiveFunctionID
                    item.cogobject_logicconclusionitem,             // CognitiveObject_LogicConclusionItem
                    true,                   // Active
                    item.logic_expression,             // Logic Problem
                    410,                    // IntensityLevel
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Logic,       // Group
                    0.95,                   // eUniverseIncrement
                    9999                    // CognitiveImpactScore
                ));


                // --- Question Answer ---
                CognitiveResponseObjects.QuestionAnswer = new List<(int CognitiveFunctionID, string CognitiveObject_QuestionAnswer, bool Active, string answerformulation, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.QuestionAnswer.Add((
                    90,                     // CognitiveFunctionID
                    item.cognitiveobject_QuestionAnswer,             // CognitiveObject_QuestionAnswer
                    true,                   // Active
                    item.answerformulation,              // answerformulation
                    false,                  // IsCognitiveSystemOverride
                    item.CognitiveFunction_Question,    // Group
                    0.90,                   // eUniverseIncrement
                    1310                    // CognitiveImpactScore
                ));

                // --- Statement Agreement Status ---
                CognitiveResponseObjects.StatementAgreementStatus = new List<(int CognitiveFunctionID, string CognitiveObject_AgreementItem, bool IsNegated, string AgreementInvokedObjects, int IntensityLevel, bool IsCognitiveSystemOverride, string Group, double eUniverseIncrement, int CognitiveImpactScore)>();
                CognitiveResponseObjects.StatementAgreementStatus.Add((
                    93,                     // CognitiveFunctionID
                    item.cognitiveobject_agreementitem,             // CognitiveObject_AgreementItem
                    true,                   // IsNegated
                    item.agreement_invoked_objects,              // Agreement Invoked Objects i.e. "John", "Baseball", "Science", "Programming"
                    310,                    // IntensityLevel
                    true,                   // IsCognitiveSystemOverride
                    item.CognitiveFunction_Agreement,   // Group
                    0.93,                   // eUniverseIncrement
                    1581                    // CognitiveImpactScore
                ));
            }

            public static List<int> SelectedReactionRegions { get; set; } = new List<int>();

            public static List<(string Label, string Detail, string Template)> SelectedCandidates(int topCount = 7)
            {
                var words = WordObjectIndex();

                var weightedPool = new List<(int Score, int FunctionId, string Label, string Detail, string Template)>();

                void Extract<T>(IEnumerable<T> source, Func<T, (int score, int functionId, string label, string detail)> selector, string template)
                {
                    if (source != null)
                    {
                        foreach (var item in source)
                        {
                            var (score, functionId, label, detail) = selector(item);
                            weightedPool.Add((score, functionId, label, detail, template));
                        }
                    }
                }

                // TODO: Perhaps not in this function, but there needs to be a way to determine output order of ID's in SelectedReactionRegions
                // TODO: CURRENTLY DEFINES THE STRING FORMATTING OF ACTUAL TEXT OUTPUT, CHANGE
                // (!) THIS IS WHERE BASELINE STRING OUTPUT SHOULD BE DIRECTLY TETHERED TO COGNITIVE EVALUATION. TODO: AND IF IT ISN'T THIS FUNCTION, IT'S SOMEWHERE IN PREVIOUS SIMILAR FUNCTIONALITY

                Extract(
                    CognitiveResponseObjects.CommunicatingSourceTrust,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_TrustDescriptor, x.TrustBasis),
                    $"{words.Word_I} {words.Word_Trust} {{0}} {words.Word_Because} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.TriggeredAffectiveState,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_AffectiveState, x.TriggerSource),
                    $"{words.Word_My} {words.Word_State} {words.Word_Is} {{0}} {words.Word_DueTo} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.TriggeredEmotion,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_TriggeredEmotion, x.EmotionTrriggerBasis),
                    $"{words.Word_I} {words.Word_Feel} {{0}} {words.Word_Regarding} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.SelfAwarenessCategory,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_SelfAwareness_Focus, x.InvokedObjectLocation),
                    $"{words.Word_The} {words.Word_Category} {words.Word_Is} {{0}} {words.Word_Covering} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.BelievedCommunication,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_BelievedItem, x.BeliefBasis),
                    $"{words.Word_I} {words.Word_Believe} {{0}} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.CommmunicationEngagementDecision,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_FocalPoint, x.Text),
                    $"{words.Word_My} {words.Word_Focus} {words.Word_Is} {{0}} {words.Word_Concerning} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.UnderstoodItems,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_Understood, x.UnderstandingTrigger),
                    $"{words.Word_I} {words.Word_Understand} {{0}} {words.Word_As} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.QuestionAssessment,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_MotiveConclusion, x.Text),
                    $"{words.Word_Question} {words.Word_Assessment}: {{0}} {words.Word_Showing} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.QuestionAnswer,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_QuestionAnswer, x.answerformulation),
                    $"{words.Word_The} {words.Word_Question} {words.Word_Conclusion} {words.Word_Is} {{0}} {words.Word_In} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.StatementAgreementStatus,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_AgreementItem, x.AgreementInvokedObjects),
                    $"{words.Word_I} {words.Word_Agree} {words.Word_That} {{0}} {words.Word_Given} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.InvokedSensoryExperiences,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_SensoryItem, x.SensoryCategory),
                    $"{words.Word_I} {words.Word_Sense} {{0}} {words.Word_That} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.DeducedLogicResults,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_LogicConclusionItem, x.LogicProblem),
                    $"{{0}} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.MemoryRecallItems,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_MemoryRecallItem, x.MemoryCategory),
                    $"{words.Word_I} {words.Word_Via} {{0}} {words.Word_Within} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.CalculativeActions,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_CalculatedResult, x.CalculationExpression),
                    $"{words.Word_Calculation} {words.Word_Yielded} {{0}} {words.Word_On} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.EnergyStatus,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_EnergyDescriptor, x.EnergySource),
                    $"{words.Word_Energy} {words.Word_Is} {{0}} {words.Word_Regarding} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.FeelingsProfile,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_FeelingItem, x.FeelingTarget),
                    $"{words.Word_I} {words.Word_Strongly} {words.Word_Feel} {{0}} {words.Word_About} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.ImaginativeProfile,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_ImaginationItem, x.Category),
                    $"{words.Word_I} {words.Word_Imagine} {{0}} {words.Word_Under} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.SelfAwarenessAssessment,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_SelfAwareFocalObjct, x.Category),
                    $"{words.Word_SelfAwarenessNote}: {{0}} {words.Word_On} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.ObservationResults,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_ObservationObject, x.Category),
                    $"{words.Word_I} {words.Word_Observe} {{0}} {words.Word_In} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.SystemOverrides,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_OverrideItem, x.Category),
                    $"{words.Word_SystemOverride}: {{0}} {words.Word_For} {{1}}"
                );

                Extract(
                    CognitiveResponseObjects.MotiveAssessment,
                    x => (x.CognitiveImpactScore, x.CognitiveFunctionID, x.CognitiveObject_MotiveConclusion, x.MotiveBasis),
                    $"{words.Word_The} {words.Word_Motive} {words.Word_Is} {{0}} {words.Word_Showing} {{1}}"
                );

                var ranked = weightedPool
                    .OrderByDescending(x => x.Score)
                    .Take(topCount)
                    .ToList();

                SelectedReactionRegions = ranked
                    .Select(x => x.FunctionId)
                    .ToList();

                var topThoughts = ranked
                    .Select(x => (x.Label, x.Detail, x.Template))
                    .ToList();

                return topThoughts;
            }

            /// <summary>
            /// Preserves the original verbal-output entry point while delegating
            /// sentence construction to the dedicated sentence builder.
            /// </summary>
            public static void VerbalOutputSchema()
            {
                FrontendOutputProcessor.BuildOutput();
            }

            public static void COB()
            {
                // Optional: Clear old state first
                CognitiveResponseObjects.Clear();

                // 1. Populate the data lists
                RuntimeCognitiveSummary();

                // 2. Generate and commit the output schema
                VerbalOutputSchema();
            }
        }
    }
}