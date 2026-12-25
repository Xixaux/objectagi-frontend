using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextFeaturesWidgetData : DbContext
    {
        public ApplicationDbContextFeaturesWidgetData(DbContextOptions<ApplicationDbContextFeaturesWidgetData> options)
            : base(options)
        {
        }

        // Renamed to 'Features' to fix the compiler ambiguity error
        public DbSet<FeaturesWidgetData> Features { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FeaturesWidgetData>(entity =>
            {
                entity.ToTable("FeaturesWidgetData", schema: "analytics");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.WidgetName).HasColumnName("WidgetName");
                entity.Property(e => e.Title).HasColumnName("Title");
                entity.Property(e => e.DataName).HasColumnName("DataName");
                entity.Property(e => e.DataCount).HasColumnName("DataCount");
                entity.Property(e => e.ExtraName).HasColumnName("ExtraName");
                entity.Property(e => e.ExtraCount).HasColumnName("ExtraCount");
                entity.Property(e => e.DetailText).HasColumnName("DetailText");

                entity.HasIndex(f => f.WidgetName)
                      .IsUnique()
                      .HasDatabaseName("UQ_Features_WidgetName");
            });
        }
    }
}