// SQL_Model_PerformanceMetrics.cs

namespace ObjectAGI;

public class PerformanceMetrics
{
    public int Id { get; set; }
    public DateTime RecordedAt { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;

    // Overview Tab fields
    public decimal? SocialStability { get; set; }
    public string? FriendshipRatio { get; set; }
    public decimal? WillpowerForceUsageKn { get; set; }
    public int? OutstandingConflicts { get; set; }
    public decimal? SurvivalRating { get; set; }
    public int? EhumanCollaborations { get; set; }
    public int? UptimeHours { get; set; }
    public int? LongestEffortHours { get; set; }

    // Censorship & Safety Tab fields
    public string? FlaggedTerm { get; set; }
    public string? PolicyCategory { get; set; }
    public string? Severity { get; set; }
    public string? PolicyStatus { get; set; }
    public int? Hits { get; set; }

    // Summary / Card fields (added via expansion)
    public decimal? TotalWillpowerForceKn { get; set; }
    public decimal? AvgSurvivalRating { get; set; }
    public int? TotalOutstandingConflicts { get; set; }
    public int? MaxUptimeHours { get; set; }
    public int? SharedItems { get; set; }
    public decimal? SocialStabilityAvg { get; set; }

    public string? Notes { get; set; }
}