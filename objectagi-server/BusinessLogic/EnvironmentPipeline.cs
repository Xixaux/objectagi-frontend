using FrontEndObjectAGI.Server.BusinessLogic.API;
using FrontEndObjectAGI.Server.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// Static utility class responsible for the main message processing pipeline.
    /// Takes raw user input → tokenizes → classifies → enriches with DB data → detects patterns → builds reports.
    /// All runtime state is stored in static fields of the <see cref="Declarations"/> class.
    /// </summary>
    public static class EnvironmentPipeline
    {
        /// <summary>Original raw input from user (trimmed)</summary>
        public static string InitialInput = null;

        /// <summary>Final output string returned to caller (usually set by downstream pipeline steps)</summary>
        public static string FinalOutput = null;

        /// <summary>Currently unused / legacy field (possibly for main comment storage)</summary>
        public static string MainUserComment;

        /// <summary>Active chat ID for the current message processing cycle</summary>
        public static Guid? ActiveChatId { get; set; }

        /// <summary>Active eHuman/contact ID for the current message processing cycle</summary>
        public static Guid? ActiveEHumanContactId { get; set; }

        /// <summary>
        /// Core entry point: processes a raw user message through the entire classification and enrichment pipeline.
        /// </summary>
        /// <param name="inputMessage">Raw text input from the user (may contain leading/trailing whitespace)</param>
        /// <param name="chatId">The active chat ID (from controller or repository)</param>
        /// <param name="eHumanContactId">The active eHuman/contact ID (from controller or repository)</param>
        /// <returns>The final processed output string (set by later pipeline steps)</returns>
        public static string ProcessMessage(string inputMessage, Guid? chatId = null, Guid? eHumanContactId = null)
        {
            ActiveChatId = chatId; 
            ActiveEHumanContactId = eHumanContactId;

            InitialInput = inputMessage?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(InitialInput)) 
            { 
                FinalOutput = "No input provided."; 
                return FinalOutput; 
            }

            // ╪ THE KEY IS STRUCTURING ALL THESE CLASSES AND CALL THEM IN A MASTER HIERARCHY ORDER. TURN THEM INTO NODES ╪

            new TestActionCommands().TAC();

            // ╪

            new API_Index().APII();

			new HomeData_API().H_API();  // TODO: Why both?

			new Declarations().DECL(); 

			new Failsafe().FailsafeSettings();

			new FrontEndReactDataLibrary().DataDisplay();

			new CommunicationSources().UpdateForActiveContext();

			new EnvironmentCoreFramework().ObjectRegistration(); // todo: finish the calls

			new eUniverseLaw().LawDefinitions();

			eUniverseProgression.IncrementCurrentIncrement();

			new eUniverseObjects().ObjectLibrary();

			new eHumanPhysicalBodyDef().PhysicalObjectDefinition();

			new Physical_Objects().ObjectsDefinition();

			new Physical_eHumanBody().PhysicalBodyDefinition();

			new VirtualConsciousness().MetaFrameworkConsciousness();

			new EnergySystem().VirtualEnergy();

			new DreamFramework().DreamEngine();

			new VirtualSensory_Hearing().Hearing(); // ┤

			new VirtualSensory_Sight().Sight(); // ┤

			new VirtualSensory_Taste().Taste(); // ┤

			new VirtualSensory_Touch().Touch(); // ┤

			new VirtualSensory_Smell().Smell(); // ┤

			new InitialQueryOperations().IUQ();

			new BinaryOpposites().BinaryIndex();

			new QueryParsing_SentenceStructure().CognitiveSentenceRecognition(); // ┤

			new QueryParsing_SubjectOfSentence().ParseUserQuery(); // ┤

			// QueryIndexRangeCache.GetRanges();

			CognitiveInputOutputFramework.InOutGridRules();

			QueryParsing_WordObjectRelationships.AnalyzeWordNeighbors();

			QueryParsing_WordObjectRelationships.CollectWordsAroundLogicalOperators();

			QueryParsing_WordObjectRelationships.SaveOperatorDescriptorsToMemoryCategoryAllocation();

			LogicRulesFramework.InferredConclusions();

			new QueryParsing_Cognitive().CognitiveDefinition();

			new QueryParsing_Physical().PhysicalDefinition();

			new QueryParsing_PhysicalIdentifier().PhysicalObjectsInQuery();

			new QueryParsing_Sensory().QP_SensoryDefinition();

			new QueryParsing_State().QP_S();

            QueryParsing_WordObjectRelationships.NounDescriptorDetection();

            QueryParsing_WordObjectRelationships.NounDetection();

            QueryParsing_WordObjectRelationships.VerbDetection();

            new QueryParsing_Possession().QP_P();

			new HierarchyTraversalProcessing().HTP();

			new QueryParsing_Definitions().QP_D();

			new QueryParsing_Order().QP_O();

			new QueryParsing_Location().QP_L();

			new QueryParsing_CategoricalMeaning().DerivedMeaning();

			new QueryParsing_PosBasedMeaning().SequenceMeaning();

			new QueryParsing_NumberIdentification().IntegerContext();

			new QueryParsing_Elements().GeneralElements(); // ┤

			new QueryParsing_ReferenceFinder().IdentifyReferences(); // ┤

			new QueryParsing_Movement().MovementIdentifiers(); // ┤

			new CoreHierarchyOperations().SchemaEvolution();

			new HierarchyComprehension().CognitiveHierarchyBuilder(); // ┤

            new HierarchyComprehension().CognitiveHierarchyBuilder(); // ┤

            new HierarchyComprehension().CognitiveHierarchyIdentification(); // ┤

            new HierarchyComprehension().QueryBasedHierarchyInsert(); // ┤

            new LanguageExpressionInterpretation().ConvertExpressions(); // ┤

			new CoreMeaningTranslator().MapToCore();// ┤

			CoreWordInterpreter.BuildMappedSequence();

			new ContextIdentification().IdentifyReferences();

			new QueryParsing_ActionExtraction().DescriptionOfPhysicalAction();

			new CognitiveParser().TypeAllocation();

			new FunctionWords().Grammatical();

			new QuantityIdentification().ReferencedQuantities();

			new QueryActionExtraction().ResolutionActions();

			new CognitiveTimeTense().StreamingTimePerception();

			new CoreSpatialActions().ActionMethods();

			new TemporalPerspective().SpacialProgression();

			new VirtualizedThoughtMechanics().ConceptCodeFramework(); // The order is important here as, architecturally, the automatic query passing functions that interpret meaning, are needed before the cognitive framework functions can work with anything. TODO: or something like this, examine.

			new GrammaticalTense().WordObjectTimeIdentification();

			new Willpower().CoreForceAttributes();

            CategoryIdentification.IdentifyCategories();

            new PhysicalHierarchy().PhysHierachyLevels();

			new ObjectProperties().ObjectRequirementsSequenceCheck();

            new ObjectProperties().ObjectStateEvaluation();

			new MemoryObjectHierarchy().HierarchyAllocation();

            CognitiveProcessRouter.InferredConclusions();

            // No 'new' needed for either if both are static
            CognitiveFoundationalUnderstanding.FoundationCheck();

			CognitiveFoundationalUnderstanding.HierarchyKnowledgeObjects();

			new LearningWordObjectSemantics().LearnedObjectDefinitions();

			new FoundationalLearning().AcquiredProceduralLearning();

			new SequentialUnderstanding().UnderstandingAggregator();

			new CognitiveConstructSensitivity().NaturalSensitivityLevels();

            // ConclusionUnderstanding.DetectIntent();  TODO: Check Cognitive_GrammaticalPersonConversion.cs for correct call

            new Cognitive_ReasonIdentification().CRI();

			new CognitiveActionTrigger().GetActionTriggerMatches();

			new ActiveCognitiveDatasetOperation();

            ObjectOntologyMatrix.SemanticRegistry();

            QueryPerceptionSource.DetectFlatteredPhrases();

			PerspectiveConversationWordObject.ConvertPerspective();

			new CognitiveExecutiveFunctions().InternalCognitiveControl(); // ┤

			new CognitiveAction_Listening().CAL(); // ┤

			new CognitiveAction_Counting().IncrementPerception(); // ┤

			new Cognitive_NoticingSimilarity().NS(); // ┤

			new PatternRecognition().OverservedPatterns(); // ┤

			CategoryPatternDetection.DetectSpecialPatterns(); // ┤

			new CognitivePatternDetection().PatternObserver(); // ┤

			new Cognitive_EventExpectation().CauseEffectPerception(); // ┤

			ThingRegistryLookup.ProcessComprehension(); // ┤

			ThingRegistryLookup.QuestionResolutionObjects(); // ┤

			new Cognitive_MotiveAssessment().Motive_Determination();
	
			new MeaningInterpretation().DerivedCommunicationMeaning();

			new QuestionComprehension().QueryOrderActions(); // ┤

			new CognitiveReferObjectCompre().ReferenceIdentification();

			new InformationSummaryUnderstanding().LinkMeaning();

			new CognitiveConstructSensitivity().NaturalSensitivityLevels();

			new ObservationalIntelligence().DerivedObservation();

			new QueryConclusionExtraction().PerceptionConclusions();

            new VirtualFeelingServer().FeelingHashLibrary();

			new InstinctDefinitions().InstintDefinitionsLibrary();

			new Instinct_Reciprocation().IR();

			new Instinct_CompletingSequences().ICS();

			new InstinctExecution().ActionsExecutor();

			new Instinct_Trust().TrustDefinition();

            SelfAwarenessFramework.ExecuteAndDeepCopy(new AffectiveState_Agreement(), nameof(AffectiveState_Agreement.AS_A));

            new ComputationalProcessing().MathPerception();

			new BeliefSchemas().BeliefProcessing();

			new Subconscious_CommunicationSelection().CommSelectionDefinition();

			new SubconsciousDriver().SubconsciousRepository();

            new CognitiveActionReference().RecordReferencedCognitiveActions();

            new AffectiveState_Definitions().Definitions();

			new AffectiveState_Want().Want_Definition();

			new AffectiveState_Confused().ConfusionTrigger();

			new AffectiveState_Agreement().AS_A();

            new CommandExtrapolation().ExtractCommandType();

			new CommandCommunication().IdentifyComCommands();

			new ActiveStateCommands().CommandMode_Repeat();

			new ActiveStateCommands().CheckRepeatResponse();

            ActiveStateCommands.RunAllCommands();

            new CommandExecution().ExtractCommandType(); 

			new CommandInterpreter().QueryTextActions();

			// new BehavioralActionLearning().ActiveMomentMemory(); // TODO: UPDATE

			new MemoryObjectHierarchy().HierarchyAllocation();

            new MemoryIndex_QuestionSearch().QuestionLookup();

            new Memory_KnowledgeIndex().CoreConversationInserts();

            new MemoryLinearObjectStorage().TextObjectsExperienced();

            new CognitiveMemoryMain().InsertNewMemoryEntry(); // TODO: Ensure right architectural placement 1/3

            new MemoryCoreWordStorage().SaveMemory(); // TODO: Ensure right architectural placement 2/3

			new Memory_Sensory().SensoryDefinition();

			new Memory_ImplicitUnconscious().UnconsciousDefinition();

			new Memory_EpisodicEvents().EpisodicDefinition();

			new Memory_Abstract_Concepts_Ideas().IdeasDefinition();

			new MemoryRecallSchema().MemorySearch(); // TODO: Check if this call is complete

			new MemoryRecall_Spatial().SimilaritySchema();  // TODO: Check if this call is complete

            new Memory_FadeSchema().FadeConfiguration();

			new Memory_Communication().LoadCommunicationComparisonFromLatestEntry();

			new Memory_Association().CognitiveAssociation();

			new Memory_Conversation().CommunicationHistoryRecollection();

            new ContextIdentification().IdentifyReferences();

			new LearnedItemRetrieval().CoreStringMatching();

            new LearnedItemRetrieval().GetLearnedItem();

			new InputOutputRegistry().RunLogicPipeline();

            new LogicDefinitions.LogicDetection().LawofIdentityDetection();
            new LogicDefinitions.LogicDetection().DisjunctiveSyllogismDetection();
            new LogicDefinitions.LogicDetection().ProcessLawsOfThought();
            new LogicDefinitions.LogicDetection().ProcessBasicEquivalences();
            new LogicDefinitions.LogicDetection().ProcessDeMorgansLaws();
            new LogicDefinitions.LogicDetection().ProcessAlgebraicLaws();
            new LogicDefinitions.LogicDetection().ProcessImplicationLaws();
            new LogicDefinitions.LogicDetection().ProcessInferenceRules();
            new LogicDefinitions.LogicDetection().ProcessCategoricalReasoning();
            new LogicDefinitions.LogicDetection().ProcessLogicalFallacies();

            new SelectionLogicProcess().ObjectRoles();

			new InferenceRules().LoadLatestRegisteredObjectsFromQueryOrder(); // ┤

			new InferenceRules().CognitiveGeneralLogic(); // ┤

			new InferenceRules().ApplyRule_IfXorYAndNotX_SameObject(); // ┤

			new GeneralReasoningOperations().ReasoningSchema();

			new FeelingServer().FeelingCategoryIdentification();

			EmotionTypeIdentification.IdentifyEmotions();

			new EmotionTrigger().TriggerSchema();

			new AffectiveState_Confidence().AC();

			new AffectiveState_Definitions().Definitions();

			new ThoughtTraversal().BuildAndTraverseThoughtNodes();

			new ChoiceNodes().PhysicalChoiceOptions();

			new DecisionSelection().ActiveIncrementChoiceSet();
			
			WordObjectSequenceActions.SetMatchFlag();

			new PerceptionFramework().CognitivePropertiesPerception();

            new CognitiveSystemIdentification().CSI();

            new CognitiveOutputOrder().OrderQueue();

            CognitiveResponseSignals.CognitiveIslandAuditor.COB();

            new eUniverseEffectProcess().EnvironmentImpact();

            new UI_SystemDataReporting().DER();
		
			new UI_CognitiveSummary().ChatCS();

			new UI_ThoughtStream().ChatTS();

			FinalOutput = Declarations.AI_Output_string ?? string.Empty;

			return FinalOutput;
        }
    }
}