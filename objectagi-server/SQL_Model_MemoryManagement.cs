namespace ObjectAGI;

public class MemoryManagement
{
    public int MemoryID { get; set; }

    public string? AI_Mindstate_Type { get; set; }
    public string? Mindstate_Reason { get; set; }
    public string? Mindstate_Data_Item { get; set; }
    public string? Mindstate_Source_Identity { get; set; }
    public string? Mindstate_Duration { get; set; }           // was int? → now string?
    public decimal? Mindstate_Absolve_Rate { get; set; }      // numeric → decimal?
    public decimal? Mindstate_Intensity { get; set; }         // numeric → decimal?

    public string? Emotion_Type { get; set; }
    public string? Emotion_Reason { get; set; }
    public string? Emotion_Data_Item { get; set; }
    public string? Emotion_Source_Identity { get; set; }
    public string? Emotion_Duration { get; set; }             // was int? → now string?
    public decimal? Emotion_Absolve_Rate { get; set; }        // numeric → decimal?
    public decimal? Emotion_Intensity { get; set; }           // numeric → decimal?

    public string? WordObjectStringMemory { get; set; }
    public int? Word_Count { get; set; }
    public string? PartOfSentence { get; set; }
    public string? TypeCategory { get; set; }
    public string? MemoryOf_Statementofsentence { get; set; }
    public string? MemoryOf_Sel_Physical_Feeling { get; set; }
    public string? MemoryOf_Sel_Emotion { get; set; }
    public string? MemoryOf_Sel_Mindstate { get; set; }
    public string? MemoryOf_LocationofEvent { get; set; }
    public string? MemoryOf_ThoughtOfbject { get; set; }
    public string? MemoryOf_IdentityofPerception { get; set; }
    public string? MemoryOf_Size { get; set; }
    public string? MemoryOf_Shape { get; set; }
    public string? MemoryOf_Dimension { get; set; }
    public string? MemoryOf_Length { get; set; }
    public string? MemoryOf_Width { get; set; }
    public string? MemoryOf_Height { get; set; }
    public string? MemoryOf_Texture { get; set; }
    public string? MemoryOf_Speed { get; set; }
    public string? MemoryOf_Direction { get; set; }
    public string? MemoryOf_Location { get; set; }
    public string? MemoryOf_Color { get; set; }
    public string? MemoryOf_Sound { get; set; }
    public string? MemoryOf_Taste { get; set; }
    public string? MemoryOf_Scent { get; set; }
    public string? MemoryOf_Touch { get; set; }
    public string? MemoryOf_AssociatedEvent { get; set; }
    public string? IsMemory_Internal_External { get; set; }

    public decimal? Value { get; set; }                       // numeric → decimal?
    public DateTime? Timestamp { get; set; }
}