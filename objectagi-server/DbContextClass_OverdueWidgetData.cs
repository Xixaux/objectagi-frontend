using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextOverdueWidgetData : DbContext
    {
        public ApplicationDbContextOverdueWidgetData(DbContextOptions<ApplicationDbContextOverdueWidgetData> options)
            : base(options)
        {
        }

        // Renamed from OverdueWidgetData to Overdue to match the working Issues DbSet pattern
        public DbSet<OverdueWidgetData> Overdue { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OverdueWidgetData>(entity =>
            {
                entity.ToTable("OverdueWidgetData", schema: "analytics");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.UserId).HasColumnName("UserId").IsRequired();
                entity.Property(e => e.WidgetName).HasColumnName("WidgetName");
                entity.Property(e => e.Title).HasColumnName("Title");
                entity.Property(e => e.DataName).HasColumnName("DataName");
                entity.Property(e => e.DataCount).HasColumnName("DataCount");
                entity.Property(e => e.ExtraName).HasColumnName("ExtraName");
                entity.Property(e => e.ExtraCount).HasColumnName("ExtraCount");
                entity.Property(e => e.DetailText).HasColumnName("DetailText");

                // Composite unique index allowing different users to use the same widget names
                entity.HasIndex(e => new { e.UserId, e.WidgetName })
                    .IsUnique()
                    .HasDatabaseName("idx_overdue_widget_user_name");

                // Performance index for tenant isolation filtering
                entity.HasIndex(e => e.UserId)
                    .HasDatabaseName("idx_overdue_widget_userid");
            });
        }
    }
}