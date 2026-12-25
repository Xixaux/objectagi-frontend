// SQL_Model_OperationsView.cs

namespace ObjectAGI;   // ← Change this namespace if your project uses a different one

public class OperationsView
{
    public string eHumanName { get; set; } = string.Empty;
    public string AccessLevel { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public string AssignTo { get; set; } = string.Empty;
    public int IQ { get; set; }
    public string[]? ActiveProjects { get; set; }
    public string[]? IndustrySkills { get; set; }
    public string[]? Languages { get; set; }
    public string? Location { get; set; }
    public string ComplianceLevel { get; set; } = string.Empty;
}