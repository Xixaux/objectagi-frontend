using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration; // 👈 Added for dynamic configuration overrides

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // TODO: ALSO INSERTS QUESTIONS, NOT JUST STATEMENTS. EXAMPLE. IF YOU NEED IT TO JUST BE STATEMENTS HERE'S THE VARIABLE Declarations.query_is_question

    public class Memory_KnowledgeIndex
    {
        private readonly IConfiguration _configuration;

        // Fallback parameterless constructor for seamless local/production environment splitting
        public Memory_KnowledgeIndex()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }

        // Keep this for Dependency Injection context compatibility if used elsewhere
        public Memory_KnowledgeIndex(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static string ADescriptor_SQL { get; set; } = TempInsertValue;
        public static string AboutDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AccessDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AccuracyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ActionCause_SQL { get; set; } = TempInsertValue;
        public static string ActionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ActionEffect_SQL { get; set; } = TempInsertValue;
        public static string ActionMethod_SQL { get; set; } = TempInsertValue;
        public static string ActionObject_SQL { get; set; } = TempInsertValue;
        public static string ActionPurpose_SQL { get; set; } = TempInsertValue;
        public static string ActiveStatus_SQL { get; set; } = TempInsertValue;
        public static string AffirmationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AgeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AllDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AlsoDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AlthoughDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AlphabetSymbol_SQL { get; set; } = TempInsertValue;
        public static string AmDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AnDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AndDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AngleDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AnyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AnythingDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AreaPositionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AreDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ArrivalDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ArrivalPointDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AsDescriptor_SQL { get; set; } = TempInsertValue;
        public static string AtDescriptor_SQL { get; set; } = TempInsertValue;
        public static string BackDescriptor_SQL { get; set; } = TempInsertValue;
        public static string BeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string BecauseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string BecomeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string BelongsToCategory_SQL { get; set; } = TempInsertValue;
        public static string BirtherStatus_SQL { get; set; } = TempInsertValue;
        public static string ButDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ByDescriptor_SQL { get; set; } = TempInsertValue;
        public static string CalculationOperation_SQL { get; set; } = TempInsertValue;
        public static string CanDescriptor_SQL { get; set; } = TempInsertValue;
        public static string CATCHALLUnknown_SQL { get; set; } = null;
        public static string CognitiveDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ColorDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ComeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ComparisonDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ComplexityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ComplianceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ConnectivityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ContainmentDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ControlDescriptor_SQL { get; set; } = TempInsertValue;
        public static string CouldDescriptor_SQL { get; set; } = TempInsertValue;
        public static string CreationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string CreatorTitle_SQL { get; set; } = TempInsertValue;
        public static string DescriptionObject_SQL { get; set; } = TempInsertValue;
        public static string DesignationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string DidDescriptor_SQL { get; set; } = TempInsertValue;
        public static string Dimension_SQL { get; set; } = TempInsertValue;
        public static string DirectEntryCommand_SQL { get; set; } = TempInsertValue;
        public static string DirectionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string DistanceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string DoDescriptor_SQL { get; set; } = TempInsertValue;
        public static string DoesDescriptor_SQL { get; set; } = TempInsertValue;
        public static string DoneDescriptor_SQL { get; set; } = TempInsertValue;
        public static string DragDescriptor_SQL { get; set; } = TempInsertValue;
        public static string Duration_SQL { get; set; } = TempInsertValue;
        public static string EitherDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ElseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EmotionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EndDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EnvironmentDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EqualityDescriptor_SQL { get; set; } = TempInsertValue;
        public static int eUniverseIncrement_SQL { get; set; } = 1;
        public static string EvenDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EventDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EventMarkerDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EveryDescriptor_SQL { get; set; } = TempInsertValue;
        public static string EverythingDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ExistentialStatus_SQL { get; set; } = TempInsertValue;
        public static string FamilyRelationshipDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ForceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ForDescriptor_SQL { get; set; } = TempInsertValue;
        public static string FromDescriptor_SQL { get; set; } = TempInsertValue;
        public static string FullUserQueryStringInput_SQL { get; set; } = TempInsertValue;
        public static string FunctionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string FunctionalityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string GenderDescriptor_SQL { get; set; } = TempInsertValue;
        public static string GeneralIdentityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string GetDescriptor_SQL { get; set; } = TempInsertValue;
        public static string GiveDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HasDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HaveDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HeightDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HereDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HierarchyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string HowDescriptor_SQL { get; set; } = TempInsertValue;
        public static string IdentityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string IDescriptor_SQL { get; set; } = TempInsertValue;
        public static string IfDescriptor_SQL { get; set; } = TempInsertValue;
        public static string InclusionStatusDescriptor_SQL { get; set; } = TempInsertValue;
        public static string IncrementDescriptor_SQL { get; set; } = TempInsertValue;
        public static string InformationRequestDescriptor_SQL { get; set; } = TempInsertValue;
        public static string InDescriptor_SQL { get; set; } = TempInsertValue;
        public static string InPosessionOf_SQL { get; set; } = TempInsertValue;
        public static string IntelligenceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string IntoDescriptor_SQL { get; set; } = TempInsertValue;
        public static int IntegerValue_SQL { get; set; } = 1;
        public static string IsDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ItDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ItsDescriptor_SQL { get; set; } = TempInsertValue;
        public static string JustDescriptor_SQL { get; set; } = TempInsertValue;
        public static string LengthDescriptor_SQL { get; set; } = TempInsertValue;
        public static string LikeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string LocationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MakeDescriptor_SQL { get; set; } = TempInsertValue;
        public static Guid MasterAIID_SQL { get; set; } = Guid.Parse("3acb10c1-6a39-4d7e-a453-ecff42f9c173");
        public static string MathValue_SQL { get; set; } = TempInsertValue;
        public static string MaturityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MeasurementAction_SQL { get; set; } = TempInsertValue;
        public static string MeasurementScale_SQL { get; set; } = TempInsertValue;
        public static string MeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MetaCreator_SQL { get; set; } = TempInsertValue;
        public static string MetaphysicalDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MethodDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MoralDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MortalityStatus_SQL { get; set; } = TempInsertValue;
        public static string MotionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MotionMeasurement_SQL { get; set; } = TempInsertValue;
        public static string MovementDescriptor_SQL { get; set; } = TempInsertValue;
        public static string MovementRelativityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string NeitherDescriptor_SQL { get; set; } = TempInsertValue;
        public static string NoneDescriptor_SQL { get; set; } = TempInsertValue;
        public static string NotDescriptor_SQL { get; set; } = TempInsertValue;
        public static string NothingDescriptor_SQL { get; set; } = TempInsertValue;
        public static string NounObject_SQL { get; set; } = TempInsertValue;
        public static string NumberDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ObjectArrangementAction_SQL { get; set; } = TempInsertValue;
        public static string ObjectEntryStatus_SQL { get; set; } = TempInsertValue;
        public static string ObjectFamily_SQL { get; set; } = TempInsertValue;
        public static string ObjectModificationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ObjectName_SQL { get; set; } = TempInsertValue;
        public static string ObjectRetrievalDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ObjectSensationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OccurenceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OfDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OnDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OneDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OnlyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OrderDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OrDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OtherwiseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OtherDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OurDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OutDescriptor_SQL { get; set; } = TempInsertValue;
        public static string OverDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PermissionConsentDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PersonReferenceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PhysicalObjectInteractionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PhysicalSensationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PhysicalStatus_SQL { get; set; } = TempInsertValue;
        public static string PolarPositionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PortionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PossibilityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PossibleActions_SQL { get; set; } = TempInsertValue;
        public static string PotentialityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PowerDescriptor_SQL { get; set; } = TempInsertValue;
        public static string PresenceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ProbabilityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ProgressionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string Propulsion_SQL { get; set; } = TempInsertValue;
        public static string PurposeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string QuantityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string QuestionLookupResult { get; set; } = string.Empty;
        public static string QuestionLookupSQLCommand { get; set; } = string.Empty;
        public static string Radius_SQL { get; set; } = TempInsertValue;
        public static string RealityDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ReasonDescriptor_SQL { get; set; } = TempInsertValue;
        public static string RelativePosition_SQL { get; set; } = TempInsertValue;
        public static string ReplicateDescriptor_SQL { get; set; } = TempInsertValue;
        public static string RequirementDescriptor_SQL { get; set; } = TempInsertValue;
        public static string RotationDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ScaleDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SelectionDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SensoryDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SequenceDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ShapeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SheDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ShouldDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SimiliaryDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SizeDescriptor_SQL { get; set; } = null;
        public static string SoDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SomeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SomethingDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SortDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SpeciesDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SpeedDescriptor_SQL { get; set; } = TempInsertValue;
        public static string StartDescriptor_SQL { get; set; } = TempInsertValue;
        public static string StructuralDescriptor_SQL { get; set; } = TempInsertValue;
        public static string SymbolItem_SQL { get; set; } = TempInsertValue;
        private const string TempInsertValue = "todo: temp insert value";
        public static string TextDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThanDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThatDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TheirDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThemDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThenDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThereDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TheseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TheyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThisDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThoughDescriptor_SQL { get; set; } = TempInsertValue;
        public static string ThoseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TimeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TimeFrequencyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TimeTense_SQL { get; set; } = TempInsertValue;
        public static string ToDescriptor_SQL { get; set; } = TempInsertValue;
        public static string TrueFalseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string UnderDescriptor_SQL { get; set; } = TempInsertValue;
        public static string UniversalLawDescriptor_SQL { get; set; } = TempInsertValue;
        public static string UseDescriptor_SQL { get; set; } = TempInsertValue;
        public static string UsDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WasDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WayDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WeDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WeightDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WhatDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WhenDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WhereDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WhichDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WhoDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WhyDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WidthDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WillDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WithDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WorthValueDescriptor_SQL { get; set; } = TempInsertValue;
        public static string WouldDescriptor_SQL { get; set; } = TempInsertValue;
        public static string YouDescriptor_SQL { get; set; } = TempInsertValue;
        public static string YourDescriptor_SQL { get; set; } = TempInsertValue;

        // Map your database column names directly to their corresponding arrays in Declarations
        private static readonly Dictionary<string, IEnumerable<string>> DescriptorMappings = new()
        {
            { "ReplicateDescriptor", Declarations.Replicate_Descriptor },

            { "IsDescriptor", Declarations.is_object_list },
            { "TheDescriptor", Declarations.the_object_list },
            { "InDescriptor", Declarations.in_object_list },
            { "LocationDescriptor", Declarations.Location_Descriptor },
            { "NounObject", MemoryIndex_QuestionSearch.NounObjects }
           /* TODO: UPDATE ALL REFERENCES
          { "WouldDescriptor", Declarations.Would_Descriptor },
          { "CouldDescriptor", Declarations.Could_Descriptor },
          { "ShouldDescriptor", Declarations.Should_Descriptor },
          { "IDescriptor", Declarations.I_Descriptor },
          { "RotationDescriptor", Declarations.Rotation_Descriptor },
          { "ScaleDescriptor", Declarations.Scale_Descriptor },
          { "SelectionDescriptor", Declarations.Selection_Descriptor },
          { "SequenceDescriptor", Declarations.Sequence_Descriptor },           
          { "HasDescriptor", Declarations.Has_Descriptor },
          { "RequirementDescriptor", Declarations.Requirement_Descriptor },
          { "ShapeDescriptor", Declarations.Shape_Descriptor },
          { "HaveDescriptor", Declarations.Have_Descriptor },
          { "JustDescriptor", Declarations.Just_Descriptor },
          { "OfDescriptor", Declarations.Of_Descriptor },
          { "FromDescriptor", Declarations.From_Descriptor },
          { "AtDescriptor", Declarations.At_Descriptor },
          { "ByDescriptor", Declarations.By_Descriptor },
          { "WhatDescriptor", Declarations.What_Descriptor },
          { "WithDescriptor", Declarations.With_Descriptor },
          { "WhenDescriptor", Declarations.When_Descriptor },
          { "WhereDescriptor", Declarations.Where_Descriptor },
          { "HowDescriptor", Declarations.How_Descriptor },
          { "WhoDescriptor", Declarations.Who_Descriptor },
          { "YouDescriptor", Declarations.You_Descriptor },
          { "YourDescriptor", Declarations.Your_Descriptor },
          { "WeDescriptor", Declarations.We_Descriptor },
          { "OurDescriptor", Declarations.Our_Descriptor },
          { "MeDescriptor", Declarations.Me_Descriptor },
          { "HeDescriptor", Declarations.He_Descriptor },
          { "SheDescriptor", Declarations.She_Descriptor },
          { "TheirDescriptor", Declarations.Their_Descriptor },
          { "TheyDescriptor", Declarations.They_Descriptor },
          { "ThemDescriptor", Declarations.Them_Descriptor },
          { "ThanDescriptor", Declarations.Than_Descriptor },
          { "ItDescriptor", Declarations.It_Descriptor },
          { "WasDescriptor", Declarations.Was_Descriptor },
          { "NothingDescriptor", Declarations.Nothing_Descriptor },
          { "NotDescriptor", Declarations.Not_Descriptor },
          { "EverythingDescriptor", Declarations.Everything_Descriptor },
          { "SomethingDescriptor", Declarations.Something_Descriptor },
          { "AnythingDescriptor", Declarations.Anything_Descriptor },
          { "SomeDescriptor", Declarations.Some_Descriptor },
          { "NoneDescriptor", Declarations.None_Descriptor },
          { "AllDescriptor", Declarations.All_Descriptor },
          { "WhichDescriptor", Declarations.Which_Descriptor },
          { "EitherDescriptor", Declarations.Either_Descriptor },
          { "NeitherDescriptor", Declarations.Neither_Descriptor },
          { "ThereDescriptor", Declarations.There_Descriptor },
          { "OrDescriptor", Declarations.Or_Descriptor },
          { "ThisDescriptor", Declarations.This_Descriptor },
          { "ThatDescriptor", Declarations.That_Descriptor },
          { "DidDescriptor", Declarations.Did_Descriptor },
          { "WillDescriptor", Declarations.Will_Descriptor },
          { "DoDescriptor", Declarations.Do_Descriptor },
          { "DoneDescriptor", Declarations.Done_Descriptor },
          { "AmDescriptor", Declarations.Am_Descriptor },
          { "CanDescriptor", Declarations.Can_Descriptor },
          { "BeDescriptor", Declarations.Be_Descriptor },
          { "IfDescriptor", Declarations.If_Descriptor },
          { "ElseDescriptor", Declarations.Else_Descriptor },
          { "ThenDescriptor", Declarations.Then_Descriptor },
          { "WhyDescriptor", Declarations.Why_Descriptor },
          { "OtherwiseDescriptor", Declarations.Otherwise_Descriptor },
          { "ThoughDescriptor", Declarations.Though_Descriptor },
          { "AlthoughDescriptor", Declarations.Although_Descriptor },
          { "ThereforeDescriptor", Declarations.Therefore_Descriptor },
          { "ButDescriptor", Declarations.But_Descriptor },
          { "SoDescriptor", Declarations.So_Descriptor },
          { "BecauseDescriptor", Declarations.Because_Descriptor },
          { "ADescriptor", Declarations.A_Descriptor },
          { "AnDescriptor", Declarations.An_Descriptor },
          { "AreDescriptor", Declarations.Are_Descriptor },
          { "ToDescriptor", Declarations.To_Descriptor },
          { "ThoseDescriptor", Declarations.Those_Descriptor },
          { "UsDescriptor", Declarations.Us_Descriptor },
          { "DoesDescriptor", Declarations.Does_Descriptor },
          { "AndDescriptor", Declarations.And_Descriptor },
          { "EveryDescriptor", Declarations.Every_Descriptor },
          { "OnlyDescriptor", Declarations.Only_Descriptor },
          { "AnyDescriptor", Declarations.Any_Descriptor },
          { "HereDescriptor", Declarations.Here_Descriptor },
          { "TheseDescriptor", Declarations.These_Descriptor },
          { "BecomeDescriptor", Declarations.Become_Descriptor },
          { "AboutDescriptor", Declarations.About_Descriptor },
          { "AlsoDescriptor", Declarations.Also_Descriptor },
          { "AsDescriptor", Declarations.As_Descriptor },
          { "BackDescriptor", Declarations.Back_Descriptor },
          { "ComeDescriptor", Declarations.Come_Descriptor },
          { "EvenDescriptor", Declarations.Even_Descriptor },
          { "ForDescriptor", Declarations.For_Descriptor },
          { "GetDescriptor", Declarations.Get_Descriptor },
          { "GiveDescriptor", Declarations.Give_Descriptor },
          { "IntoDescriptor", Declarations.Into_Descriptor },
          { "ItsDescriptor", Declarations.Its_Descriptor },
          { "LikeDescriptor", Declarations.Like_Descriptor },
          { "MakeDescriptor", Declarations.Make_Descriptor },
          { "OnDescriptor", Declarations.On_Descriptor },
          { "OneDescriptor", Declarations.One_Descriptor },
          { "OtherDescriptor", Declarations.Other_Descriptor },
          { "OutDescriptor", Declarations.Out_Descriptor },
          { "OverDescriptor", Declarations.Over_Descriptor },
          { "UnderDescriptor", Declarations.Under_Descriptor },
          { "WayDescriptor", Declarations.Way_Descriptor },
          { "UseDescriptor", Declarations.Use_Descriptor },
          { "AccessDescriptor", Declarations.Access_Descriptor },
          { "AccuracyDescriptor", Declarations.Accuracy_Descriptor },
          { "ActionCause", Declarations.ActionCause_Descriptor },
          { "ActionEffect", Declarations.ActionEffect_Descriptor },
          { "ActionMethod", Declarations.ActionMethod_Descriptor },
          { "ActionPurpose", Declarations.ActionPurpose_Descriptor },
          { "ActionDescriptor", Declarations.Action_Descriptor },
          { "ActiveStatus", Declarations.ActiveStatus_Descriptor },
          { "AgeDescriptor", Declarations.Age_Descriptor },
          { "AngleDescriptor", Declarations.Angle_Descriptor },
          { "AreaPositionDescriptor", Declarations.AreaPosition_Descriptor },
          { "ArrivalDescriptor", Declarations.Arrival_Descriptor },
          { "ArrivalPointDescriptor", Declarations.ArrivalPoint_Descriptor },
          { "EnvironmentDescriptor", Declarations.Environment_Descriptor },
          { "BirtherStatus", Declarations.BirtherStatus_Descriptor },
          { "TrueFalseDescriptor", Declarations.TrueFalse_Descriptor },
          { "CATCHALLUnknown", Declarations.CATCHALLUnknown_Descriptor },
          { "CalculationOperation", Declarations.CalculationOperation_Descriptor },
          { "UniversalLawDescriptor", Declarations.UniversalLaw_Descriptor },
          { "AlphabetSymbol", Declarations.AlphabetSymbol_Descriptor },
          { "PowerDescriptor", Declarations.Power_Descriptor },
          { "ColorDescriptor", Declarations.Color_Descriptor },
          { "ComparisonDescriptor", Declarations.Comparison_Descriptor },
          { "ComplexityDescriptor", Declarations.Complexity_Descriptor },
          { "ComplianceDescriptor", Declarations.Compliance_Descriptor },
          { "ContainmentDescriptor", Declarations.Containment_Descriptor },
          { "CreationDescriptor", Declarations.Creation_Descriptor },
          { "CreatorTitle", Declarations.CreatorTitle_Descriptor },
          { "ControlDescriptor", Declarations.Control_Descriptor },
          { "DesignationDescriptor", Declarations.Designation_Descriptor },
          { "Dimension", Declarations.Dimension_Descriptor },
          { "DirectEntryCommand", Declarations.DirectEntryCommand_Descriptor },
          { "DirectionDescriptor", Declarations.Direction_Descriptor },
          { "DistanceDescriptor", Declarations.Distance_Descriptor },
          { "DragDescriptor", Declarations.Drag_Descriptor },
          { "Duration", Declarations.Duration_Descriptor },
          { "EqualityDescriptor", Declarations.Equality_Descriptor },
          { "EventDescriptor", Declarations.Event_Descriptor },
          { "ExistentialStatus", Declarations.ExistentialStatus_Descriptor },
          { "ForceDescriptor", Declarations.Force_Descriptor },
          { "FunctionDescriptor", Declarations.Function_Descriptor },
          { "PurposeDescriptor", Declarations.Purpose_Descriptor },
          { "SpeciesDescriptor", Declarations.Species_Descriptor },
          { "GenderDescriptor", Declarations.Gender_Descriptor },
          { "FamilyRelationshipDescriptor", Declarations.FamilyRelationship_Descriptor },
          { "GeneralIdentityDescriptor", Declarations.GeneralIdentity_Descriptor },
          { "TextDescriptor", Declarations.Text_Descriptor },
          { "HeightDescriptor", Declarations.Height_Descriptor },
          { "IdentityDescriptor", Declarations.Identity_Descriptor },
          { "InPosessionOf", Declarations.InPosessionOf_Descriptor },
          { "InclusionStatusDescriptor", Declarations.InclusionStatus_Descriptor },
          { "IncrementDescriptor", Declarations.Increment_Descriptor },
          { "IntelligenceDescriptor", Declarations.Intelligence_Descriptor },
          { "CognitiveDescriptor", Declarations.Cognitive_Descriptor },
          { "EmotionDescriptor", Declarations.Emotion_Descriptor },
          { "LengthDescriptor", Declarations.Length_Descriptor },
          { "MathValue", Declarations.MathValue_Descriptor },
          { "MaturityDescriptor", Declarations.Maturity_Descriptor },
          { "MeasurementAction", Declarations.MeasurementAction_Descriptor },
          { "MeasurementScale", Declarations.MeasurementScale_Descriptor },
          { "MetaCreator", Declarations.MetaCreator_Descriptor },
          { "MetaphysicalDescriptor", Declarations.Metaphysical_Descriptor },
          { "MoralDescriptor", Declarations.Moral_Descriptor },
          { "MortalityStatus", Declarations.MortalityStatus_Descriptor },
          { "MotionDescriptor", Declarations.Motion_Descriptor },
          { "MotionMeasurement", Declarations.MotionMeasurement_Descriptor },
          { "MovementDescriptor", Declarations.Movement_Descriptor },
          { "MovementRelativityDescriptor", Declarations.MovementRelativity_Descriptor },
          { "FunctionalityDescriptor", Declarations.Functionality_Descriptor },
          { "WorthValueDescriptor", Declarations.WorthValue_Descriptor },
          { "ObjectFamily", Declarations.ObjectFamily_Descriptor },
          { "ObjectArrangementAction", Declarations.ObjectArrangementAction_Descriptor },
          { "ObjectEntryStatus", Declarations.ObjectEntryStatus_Descriptor },
          { "ObjectModificationDescriptor", Declarations.ObjectModification_Descriptor },
          { "ObjectName", Declarations.ObjectName_Descriptor },
          { "InformationRequestDescriptor", Declarations.InformationRequest_Descriptor },
          { "ObjectRetrievalDescriptor", Declarations.ObjectRetrieval_Descriptor },
          { "ObjectSensationDescriptor", Declarations.ObjectSensation_Descriptor },
          { "OccurenceDescriptor", Declarations.Occurence_Descriptor },
          { "OrderDescriptor", Declarations.Order_Descriptor },
          { "ConnectivityDescriptor", Declarations.Connectivity_Descriptor },
          { "HierarchyDescriptor", Declarations.Hierarchy_Descriptor },
          { "PersonReferenceDescriptor", Declarations.PersonReference_Descriptor },
          { "PermissionConsentDescriptor", Declarations.PermissionConsent_Descriptor },
          { "EventMarkerDescriptor", Declarations.EventMarker_Descriptor },
          { "PhysicalStatus", Declarations.PhysicalStatus_Descriptor },
          { "PhysicalObjectInteractionDescriptor", Declarations.PhysicalObjectInteraction_Descriptor },
          { "PhysicalSensationDescriptor", Declarations.PhysicalSensation_Descriptor },
          { "PolarPositionDescriptor", Declarations.PolarPosition_Descriptor },
          { "PortionDescriptor", Declarations.Portion_Descriptor },
          { "PossibilityDescriptor", Declarations.Possibility_Descriptor },
          { "PossibleActions", Declarations.PossibleActions_Descriptor },
          { "PotentialityDescriptor", Declarations.Potentiality_Descriptor },
          { "PresenceDescriptor", Declarations.Presence_Descriptor },
          { "SymbolItem", Declarations.SymbolItem_Descriptor },
          { "ProbabilityDescriptor", Declarations.Probability_Descriptor },
          { "ProgressionDescriptor", Declarations.Progression_Descriptor },
          { "Propulsion", Declarations.Propulsion_Descriptor },
          { "QuantityDescriptor", Declarations.Quantity_Descriptor },
          { "Radius", Declarations.Radius_Descriptor },
          { "RealityDescriptor", Declarations.Reality_Descriptor },
          { "AffirmationDescriptor", Declarations.Affirmation_Descriptor },
          { "RelativePosition", Declarations.RelativePosition_Descriptor },
          { "SimiliaryDescriptor", Declarations.Similiary_Descriptor },
          { "SizeDescriptor", Declarations.Size_Descriptor },
          { "StartDescriptor", Declarations.Start_Descriptor },
          { "EndDescriptor", Declarations.End_Descriptor },
          { "SortDescriptor", Declarations.Sort_Descriptor },
          { "NumberDescriptor", Declarations.Number_Descriptor },
          { "SensoryDescriptor", Declarations.Sensory_Descriptor },
          { "MethodDescriptor", Declarations.Method_Descriptor },
          { "SpeedDescriptor", Declarations.Speed_Descriptor },
          { "ReasonDescriptor", Declarations.Reason_Descriptor },
          { "StructuralDescriptor", Declarations.Structural_Descriptor },
          { "TimeDescriptor", Declarations.Time_Descriptor },
          { "TimeFrequencyDescriptor", Declarations.TimeFrequency_Descriptor },
          { "TimeTense", Declarations.TimeTense_Descriptor },
          { "BelongsToCategory", Declarations.BelongsToCategory_Descriptor },
          { "WeightDescriptor", Declarations.Weight_Descriptor },
          { "WidthDescriptor", Declarations.Width_Descriptor },
          { "ActionObject", Declarations.Action_Object },
          { "DescriptionObject", Declarations.Description_Object },
	              */
        };

        public void CoreConversationInserts()
        {
            try
            {
                // 1. Tokenize the runtime query string
                var queryTokens = Declarations.runtime_user_query_as_string?
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    ?? Array.Empty<string>();

                // 2. Automatically check which columns match words in the query tokens
                var matchedColumns = new Dictionary<string, string>();

                foreach (var mapping in DescriptorMappings)
                {
                    string columnName = mapping.Key;
                    IEnumerable<string> wordList = mapping.Value;

                    if (wordList == null) continue;

                    var matches = queryTokens
                        .Where(token => wordList.Contains(token, StringComparer.OrdinalIgnoreCase))
                        .ToList();

                    if (matches.Any())
                    {
                        matchedColumns[columnName] = string.Join(", ", matches);
                    }
                }

                // Check if any query token matches GeneralCountryLocations and assign to LocationDescriptor
                var countryMatches = queryTokens
                    .Where(token => MemoryIndex_QuestionSearch.GeneralCountryLocations.Contains(token, StringComparer.OrdinalIgnoreCase))
                    .ToList();

                if (countryMatches.Any())
                {
                    matchedColumns["LocationDescriptor"] = string.Join(", ", countryMatches);
                }

                // 3. Open database connection
                string connectionString = _configuration.GetConnectionString("CoreDictionaryConnection")
                    ?? "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();

                // 4. Base columns that every insert always includes
                var columns = new List<string> { "\"MasterAIID\"", "\"IntegerValue\"", "\"FullUserQueryStringInput\"", "\"eUniverseIncrement\"", "\"TIMESTAMP\"" };
                var parameters = new List<string> { "@MasterAIID", "@IntegerValue", "@FullUserQueryStringInput", "@eUniverseIncrement", "NOW()" };

                using var command = new NpgsqlCommand();
                command.Connection = connection;

                // Bind base parameters
                command.Parameters.AddWithValue("@MasterAIID", MasterAIID_SQL);
                command.Parameters.AddWithValue("@IntegerValue", IntegerValue_SQL);
                command.Parameters.AddWithValue("@FullUserQueryStringInput", Declarations.runtime_user_query_as_string ?? "(null)");
                command.Parameters.AddWithValue("@eUniverseIncrement", eUniverseProgression.nextIncrement);

                // 5. Append only the columns/parameters that matched during tokenization
                foreach (var match in matchedColumns)
                {
                    string paramName = $"@{match.Key}";
                    columns.Add($"\"{match.Key}\"");
                    parameters.Add(paramName);
                    command.Parameters.AddWithValue(paramName, match.Value);
                }

                // 6. Build and execute the dynamic insert query
                command.CommandText = $@"
                    INSERT INTO engine.""MemoryIndex"" (
                        {string.Join(",\n                        ", columns)}
                    ) VALUES (
                        {string.Join(",\n                        ", parameters)}
                    )";

                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"CoreConversationInserts completed. Rows affected: {rowsAffected}");
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"SQL error during CoreConversationInserts: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in CoreConversationInserts: {ex.Message}");
            }
        }

        // TODO: FOR REPORTING FILE, DETERMINE IF THIS IS THE BEST APPROACH
        public static Dictionary<string, string> GetMatchedColumnsForReporting()
        {
            var queryTokens = Declarations.runtime_user_query_as_string?
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                ?? Array.Empty<string>();

            var matchedColumns = new Dictionary<string, string>();

            foreach (var mapping in DescriptorMappings)
            {
                string columnName = mapping.Key;
                IEnumerable<string> wordList = mapping.Value;

                if (wordList == null) continue;

                var matches = queryTokens
                    .Where(token => wordList.Contains(token, StringComparer.OrdinalIgnoreCase))
                    .ToList();

                if (matches.Any())
                {
                    matchedColumns[columnName] = string.Join(", ", matches);
                }
            }

            var countryMatches = queryTokens
                .Where(token => MemoryIndex_QuestionSearch.GeneralCountryLocations.Contains(token, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (countryMatches.Any())
            {
                matchedColumns["LocationDescriptor"] = string.Join(", ", countryMatches);
            }

            return matchedColumns;
        }
    }
}