using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    // New DbContext class based on the table name
    public class ApplicationDbContextVisitorsVsPageViewsConfig : DbContext
    {
        public ApplicationDbContextVisitorsVsPageViewsConfig(DbContextOptions<ApplicationDbContextVisitorsVsPageViewsConfig> options)
            : base(options)
        {
        }
        
        // DbSet property for the VisitorsVsPageViewsConfig table
        public DbSet<VisitorsVsPageViewsConfig> VisitorsVsPageViewsConfig { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration for the VisitorsVsPageViewsConfig table
            modelBuilder.Entity<VisitorsVsPageViewsConfig>(entity =>
            {
                entity.ToTable("VisitorsVsPageViewsConfig", schema: "analytics");

                // Mapping specifically to the PascalCase column names provided
                entity.HasKey(e => e.WidgetId);
                entity.Property(e => e.WidgetId).HasColumnName("WidgetId");
                entity.Property(e => e.WidgetName).HasColumnName("WidgetName");
                entity.Property(e => e.OverallScore).HasColumnName("OverallScore");
                entity.Property(e => e.AverageRatio).HasColumnName("AverageRatio");
                entity.Property(e => e.PredictedRatio).HasColumnName("PredictedRatio");

                // Configures the UNIQUE constraint for [WidgetName] ASC
                entity.HasIndex(v => v.WidgetName)
                    .IsUnique()
                    .HasDatabaseName("UQ_VisitorsVsPageViews_WidgetName");
            });
        }
    }
}