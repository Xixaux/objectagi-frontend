using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextGithubIssueDailySeries : DbContext
    {
        public ApplicationDbContextGithubIssueDailySeries(DbContextOptions<ApplicationDbContextGithubIssueDailySeries> options)
            : base(options)
        {
        }

        // Using 'GithubDailySeries' (or 'GithubIssueDailySeries') DbSet property name matching your pattern
        public DbSet<GithubIssueDailySeries> GithubIssueDailySeries { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GithubIssueDailySeries>(entity =>
            {
                entity.ToTable("GithubIssueDailySeries", schema: "analytics");

                entity.HasKey(e => e.SeriesDataId);
                entity.Property(e => e.SeriesDataId).HasColumnName("series_data_id");
                entity.Property(e => e.UserId).HasColumnName("UserId").IsRequired();
                entity.Property(e => e.TimeRangeKey).HasColumnName("time_range_key");
                entity.Property(e => e.DayLabel).HasColumnName("day_label");
                entity.Property(e => e.SeriesName).HasColumnName("series_name");
                entity.Property(e => e.IssueCount).HasColumnName("issue_count");
                entity.Property(e => e.RecordDate).HasColumnName("record_date");

                // Composite unique constraint including UserId for multi-tenant safety
                entity.HasIndex(g => new
                {
                    g.UserId,
                    g.TimeRangeKey,
                    g.DayLabel,
                    g.SeriesName,
                    g.RecordDate
                })
                .IsUnique()
                .HasDatabaseName("UQ_GithubDaily_UserPeriod");

                // Performance index for tenant isolation filtering
                entity.HasIndex(g => g.UserId)
                    .HasDatabaseName("idx_github_daily_userid");
            });
        }
    }
}