// SQL_Model_LifecycleManagement.cs

namespace ObjectAGI;

public class LifecycleManagement
{
    public int LifecycleID { get; set; }
    public string AgentID { get; set; } = string.Empty;
    public string TriggerCondition { get; set; } = string.Empty;
    public string CurrentStatus { get; set; } = "Active";
    public string? LastAction { get; set; }
    public DateTime? ActionTimestamp { get; set; }
    public string? Reason { get; set; }
    public string? InitiatedBy { get; set; }
    public string? Notes { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}