namespace ObjectAGI;

public class eHumanLibrary
{
    public int AILibraryID { get; set; }

    public string? AI_FirstName { get; set; }
    public string? AI_LastName { get; set; }

    public string? Skills { get; set; }
    public string? Aggregated_Skill_Level { get; set; }
    public string? ObjectiveCategory { get; set; }
    public string? AllowedActions { get; set; }
    public string? ProtectionLevel { get; set; }
    public string? Status { get; set; }
    public DateTime? DateCreated { get; set; }

    // Optional extras
    public string? AI_IQ { get; set; }
    public string? PersonalityType { get; set; }
    public string? Notes { get; set; }
}