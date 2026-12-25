using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // MemoryIndex Db ─► MemoryRecallSchema.cs

    // TODO: Works with an inactivate table, modify table to score usable AI ID and User ID connected memory 

    /* Integrate these as the basis for Similarity Scoring.

    /* SIMILARITY OVERVIEW: 
        Physical_Action_TextDescriptor
    Access_TextDescriptor
    Accuracy_TextDescriptor
    ActionCause_TextDescriptor
    ActionEffect_TextDescriptor
    ActionEvent_TextDescriptor
    ActionMethod_TextDescriptor
    ActionPurpose_TextDescriptor
    Action_TextDescriptor
    Active_Status_TextDescriptor
    Affirmation_TextDescriptor
    Age_TextDescriptor
    Angle_TextDescriptor
    Area_Position_TextDescriptor
    Arrival_TextDescriptor
    Arrival_Point_TextDescriptor
    Birther_Status_TextDescriptor
    Calculation_Operation_TextDescriptor
    Cognitive_TextDescriptor
    Comparison_TextDescriptor
    Complexity_TextDescriptor
    Compliance_TextDescriptor
    Connectivity_TextDescriptor
    Containment_TextDescriptor
    Control_TextDescriptor
    Creation_TextDescriptor
    Designation_TextDescriptor
    Direct_Entry_Command_TextDescriptor
    Direction_TextDescriptor
    Distance_TextDescriptor
    Emotion_TextDescriptor
    End_TextDescriptor
    Environment_TextDescriptor
    Equality_TextDescriptor
    Event_TextDescriptor
    Existential_TextDescriptor
    Force_TextDescriptor
    Force_object_TextDescriptor
    Function_TextDescriptor
    Gender_TextDescriptor
    General_Identity_TextDescriptor
    Geometrical_TextDescriptor
    Height_TextDescriptor
    Hierarchy_TextDescriptor
    I_TextDescriptor
    Identity_TextDescriptor
    Inclusion_Status_TextDescriptor
    Increment_TextDescriptor
    Information_Request_TextDescriptor
    Intelligence_TextDescriptor
    Length_TextDescriptor
    Location_TextDescriptor
    Math_Value_TextDescriptor
    Mature_TextDescriptor
    Meta_Creator_TextDescriptor
    Metaphysical_TextDescriptor
    Moral_TextDescriptor
    Mortality_Status_TextDescriptor
    Motion_Delivery_TextDescriptor
    Motion_TextDescriptor
    Movement_TextDescriptor
    Negate_Operator_TextDescriptor
    Object_Arrangement_Action_TextDescriptor
    Object_Entry_TextDescriptor
    Object_Entry_Status_TextDescriptor
    Object_Modification_TextDescriptor
    Object_Retrieval_TextDescriptor
    Object_Sensation_TextDescriptor
    Occurence_TextDescriptor
    Permission_Consent_TextDescriptor
    Person_Reference_TextDescriptor
    PhysicalStatus_TextDescriptor
    Physical_Sensation_TextDescriptor
    Polar_Position_TextDescriptor
    Portion_TextDescriptor
    Possibility_TextDescriptor
    Potentiality_TextDescriptor
    Power_TextDescriptor
    Presence_TextDescriptor
    Probability_TextDescriptor
    Progression_TextDescriptor
    Purpose_TextDescriptor
    Quantity_TextDescriptor
    Reality_TextDescriptor
    Relative_Position_TextDescriptor
    Replicate_TextDescriptor
    Requirement_TextDescriptor
    Rotation_TextDescriptor
    Scale_TextDescriptor
    Selection_TextDescriptor
    Sensory_TextDescriptor
    Sequence_TextDescriptor
    Shape_TextDescriptor
    Similarity_TextDescriptor
    Size_TextDescriptor
    Size_Progression_TextDescriptor
    Sort_TextDescriptor
    Species_TextDescriptor
    Speed_TextDescriptor
    Spritual_Meta_TextDescriptor
    Start_TextDescriptor
    Text_TextDescriptor
    Time_TextDescriptor
    Time_Frequency_TextDescriptor
    Time_Tense_TextDescriptor
    True_False_TextDescriptor
    US_cities_TextDescriptor
    Universal_Law_TextDescriptor
    Weight_TextDescriptor
    Width_TextDescriptor
    Worth_Value_TextDescriptor
    VowelObjects_TextDescriptor
    special_characters_TextDescriptor
    integer_objects_TextDescriptor
    text_number_objects_TextDescriptor
    BelongsToCategory_TextDescriptor
    Dimension_TextDescriptor
    Drag_TextDescriptor
    Duration_TextDescriptor
    HasA_TextDescriptor
    HasHeight_TextDescriptor
    HasLength_TextDescriptor
    HasStartPoint_TextDescriptor
    HasWidth_TextDescriptor
    shape_objects_TextDescriptor
    InPosessionOf_TextDescriptor
    Measurement_Action_TextDescriptor
    Measurement_Scale_TextDescriptor
    Movement_Relativity_TextDescriptor
    Object_BirthTime_TextDescriptor
    Object_DeathTime_TextDescriptor
    Object_Environment_Measurement_TextDescriptor
    Structural_TextDescriptor
    Sub_Object_To_TextDescriptor
    CATCH_ALL_word_TextDescriptor

     */

    public class MemoryRecallSchema
    {
        private readonly IConfiguration _configuration;

        public MemoryRecallSchema()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();
            _configuration = builder.Build();
        }

        public MemoryRecallSchema(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// List of raw, unsplit strings pulled from the previous 10 CommunicationMemory entries.
        /// </summary>
        public List<string> LastLoadedRawInputs { get; private set; } = new List<string>();

        /// <summary>
        /// List of active runtime perceptions.
        /// </summary>
        public List<string> ActiveRunTimePerception;

        /// <summary>
        /// Combined list of tokens from all loaded previous memory entries.
        /// </summary>
        public static List<string> MemoryComparisonObject = new List<string>();

        /// <summary>
        /// Space-delimited string representation of MemoryComparisonObject.
        /// </summary>
        public static string MemoryComparisonJoined =>
            MemoryComparisonObject != null ? string.Join(" ", MemoryComparisonObject) : string.Empty;

        /// <summary>
        /// Similarity score: number of words/tokens from ActiveRunTimePerception 
        /// that appear across the previous 10 memory inputs.
        /// </summary>
        public int memory_similarity_score_string = 0;

        public void MemorySearch()
        {
            ActiveRunTimePerception = Declarations.runtime_user_query;
        }


    }
}