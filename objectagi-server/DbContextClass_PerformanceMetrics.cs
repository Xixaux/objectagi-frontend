// DbContextClass_PerformanceMetrics.cs

using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_PerformanceMetrics : DbContext
{
    public DbSet<PerformanceMetrics> PerformanceMetrics { get; set; } = null!;

    public DbContextClass_PerformanceMetrics(DbContextOptions<DbContextClass_PerformanceMetrics> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PerformanceMetrics>(entity =>
        {
            entity.ToTable("PerformanceMetrics", "interface");
            entity.HasKey(e => e.Id);

            // All column mappings (including newly added ones)
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RecordedAt).HasColumnName("recorded_at");
            entity.Property(e => e.EntityType).HasColumnName("entity_type");
            entity.Property(e => e.EntityName).HasColumnName("entity_name");
            entity.Property(e => e.SocialStability).HasColumnName("social_stability");
            entity.Property(e => e.FriendshipRatio).HasColumnName("friendship_ratio");
            entity.Property(e => e.WillpowerForceUsageKn).HasColumnName("willpower_force_usage_kn");
            entity.Property(e => e.OutstandingConflicts).HasColumnName("outstanding_conflicts");
            entity.Property(e => e.SurvivalRating).HasColumnName("survival_rating");
            entity.Property(e => e.EhumanCollaborations).HasColumnName("ehuman_collaborations");
            entity.Property(e => e.UptimeHours).HasColumnName("uptime_hours");
            entity.Property(e => e.LongestEffortHours).HasColumnName("longest_effort_hours");
            entity.Property(e => e.FlaggedTerm).HasColumnName("flagged_term");
            entity.Property(e => e.PolicyCategory).HasColumnName("policy_category");
            entity.Property(e => e.Severity).HasColumnName("severity");
            entity.Property(e => e.PolicyStatus).HasColumnName("policy_status");
            entity.Property(e => e.Hits).HasColumnName("hits");
            entity.Property(e => e.TotalWillpowerForceKn).HasColumnName("total_willpower_force_kn");
            entity.Property(e => e.AvgSurvivalRating).HasColumnName("avg_survival_rating");
            entity.Property(e => e.TotalOutstandingConflicts).HasColumnName("total_outstanding_conflicts");
            entity.Property(e => e.MaxUptimeHours).HasColumnName("max_uptime_hours");
            entity.Property(e => e.SharedItems).HasColumnName("shared_items");
            entity.Property(e => e.SocialStabilityAvg).HasColumnName("social_stability_avg");
            entity.Property(e => e.Notes).HasColumnName("notes");
        });
    }
}