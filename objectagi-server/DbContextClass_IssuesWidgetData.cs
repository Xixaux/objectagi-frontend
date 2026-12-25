using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextIssuesWidgetData : DbContext
    {
        public ApplicationDbContextIssuesWidgetData(DbContextOptions<ApplicationDbContextIssuesWidgetData> options)
            : base(options)
        {
        }

        public DbSet<IssuesWidgetData> Issues { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IssuesWidgetData>(entity =>
            {
                entity.ToTable("IssuesWidgetData", schema: "analytics");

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
                entity.HasIndex(i => new { i.UserId, i.WidgetName })
                    .IsUnique()
                    .HasDatabaseName("idx_issues_widget_user_name");

                // Performance index for tenant isolation filtering
                entity.HasIndex(i => i.UserId)
                    .HasDatabaseName("idx_issues_widget_userid");
            });
        }
    }
}