using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextSummaryWidgetMetrics : DbContext
    {
        public ApplicationDbContextSummaryWidgetMetrics(DbContextOptions<ApplicationDbContextSummaryWidgetMetrics> options)
            : base(options)
        {
        }

        public DbSet<SummaryWidgetConfig> SummaryWidgetConfigs { get; set; }
        public DbSet<SummaryWidgetMetrics> SummaryWidgetMetrics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SummaryWidgetConfig>(entity =>
            {
                entity.ToTable("SummaryWidgetConfig", schema: "analytics");

                // Mapping to exact PascalCase and Underscore names provided
                entity.HasKey(e => e.WidgetId);
                entity.Property(e => e.WidgetId).HasColumnName("WidgetId");
                entity.Property(e => e.WidgetName).HasColumnName("WidgetName");
                entity.Property(e => e.DataName).HasColumnName("DataName");
                entity.Property(e => e.ExtraName).HasColumnName("ExtraName");
                entity.Property(e => e.RangeLabelDY).HasColumnName("RangeLabel_DY");
                entity.Property(e => e.RangeLabelDT).HasColumnName("RangeLabel_DT");
                entity.Property(e => e.RangeLabelDTM).HasColumnName("RangeLabel_DTM");
                entity.Property(e => e.CurrentRange).HasColumnName("CurrentRange");
                entity.Property(e => e.DetailText).HasColumnName("DetailText");

                entity.HasIndex(c => c.WidgetName)
                    .IsUnique()
                    .HasDatabaseName("UQ_SummaryConfig_WidgetName");
            });

            modelBuilder.Entity<SummaryWidgetMetrics>(entity =>
            {
                entity.ToTable("SummaryWidgetMetrics", schema: "analytics");

                // Assuming MetricId is the PK for the metrics table
                entity.HasKey(e => e.MetricId);
                entity.Property(e => e.MetricId).HasColumnName("MetricId");
                entity.Property(e => e.WidgetConfigId).HasColumnName("WidgetConfigId");
                entity.Property(e => e.RangeKey).HasColumnName("RangeKey");
                entity.Property(e => e.DataCount).HasColumnName("DataCount");
                entity.Property(e => e.ExtraCount).HasColumnName("ExtraCount");

                entity.HasIndex(m => new { m.WidgetConfigId, m.RangeKey })
                    .IsUnique()
                    .HasDatabaseName("UQ_SummaryMetrics_Composite");

                entity.HasOne(m => m.WidgetConfig)
                    .WithMany(c => c.Metrics)
                    .HasForeignKey(m => m.WidgetConfigId);
            });
        }
    }
}