namespace ObjectAGI;

public class SelfModification
{
    public int SelfModID { get; set; }

    // Updated to boolean (nullable because columns allow NULL)
    public bool? Is_Self_Aware { get; set; }
    public bool? Can_Write_Source_Code { get; set; }
    public bool? Can_Modify_Thought_Speed { get; set; }
    public bool? Can_Modify_Thought_Storage_Space { get; set; }
    public bool? Can_Modify_Other_AI { get; set; }
    public bool? Can_Modify_Memories { get; set; }
    public bool? Can_Modify_Skills_Learned { get; set; }
    public bool? Can_View_Own_Design { get; set; }
    public bool? Can_Modify_Own_Instincts { get; set; }

    // Other properties remain as string? (or whatever type is appropriate)
    public string? Self_Modification_Type { get; set; }
    public string? Category { get; set; }
    public string? Execution_Attribute { get; set; }
    public string? Location { get; set; }
    public string? Condition_To_Execute { get; set; }
    public string? Condition_To_Suspend { get; set; }
    public string? Revoke_SelfModification_Condition { get; set; }
    public DateTime? Date_Assigned { get; set; }
}