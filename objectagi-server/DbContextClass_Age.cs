using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextAge : DbContext
    {
        public ApplicationDbContextAge(DbContextOptions<ApplicationDbContextAge> options)
            : base(options)
        {
        }
        
        public DbSet<Age> Ages { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Age>(entity =>
            {
                // 1. Tell EF Core to look in the "analytics" schema
                entity.ToTable("Age", schema: "analytics");

                // 2. Map the PascalCase C# properties to the snake_case Postgres columns
                entity.Property(e => e.RecordId).HasColumnName("record_id");
                entity.Property(e => e.UniqueVisitors).HasColumnName("unique_visitors");
                entity.Property(e => e.SegmentLabel).HasColumnName("segment_label");
                entity.Property(e => e.PercentageValue).HasColumnName("percentage_value");
                entity.Property(e => e.RecordDate).HasColumnName("record_date");

                // 3. Configure the unique constraint
                entity.HasIndex(a => new { a.SegmentLabel, a.RecordDate })
                    .IsUnique()
                    .HasDatabaseName("UQ_Age_Segment");
            });
        }
    }
}