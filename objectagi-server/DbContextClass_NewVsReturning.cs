using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextNewVsReturning : DbContext
    {
        public ApplicationDbContextNewVsReturning(DbContextOptions<ApplicationDbContextNewVsReturning> options)
            : base(options)
        {
        }
        
        public DbSet<NewVsReturning> NewVsReturning { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NewVsReturning>(entity =>
            {
                // Map to the analytics schema
                entity.ToTable("NewVsReturning", schema: "analytics");

                // Map properties to snake_case PostgreSQL columns
                entity.Property(e => e.RecordId).HasColumnName("record_id");
                entity.Property(e => e.UniqueVisitors).HasColumnName("unique_visitors");
                entity.Property(e => e.SegmentLabel).HasColumnName("segment_label");
                entity.Property(e => e.PercentageValue).HasColumnName("percentage_value");
                entity.Property(e => e.RecordDate).HasColumnName("record_date");

                // Configure the composite UNIQUE constraint
                entity.HasIndex(n => new { 
                    n.SegmentLabel, 
                    n.RecordDate 
                })
                .IsUnique()
                .HasDatabaseName("UQ_NewVsReturning_Segment");
            });
        }
    }
}