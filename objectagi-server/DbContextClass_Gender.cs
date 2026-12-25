using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextGender : DbContext
    {
        public ApplicationDbContextGender(DbContextOptions<ApplicationDbContextGender> options)
            : base(options)
        {
        }
        
        public DbSet<Gender> Genders { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Gender>(entity =>
            {
                // 1. Map to the analytics schema
                entity.ToTable("Gender", schema: "analytics");

                // 2. Map PascalCase properties to snake_case PostgreSQL columns
                entity.Property(e => e.RecordId).HasColumnName("record_id");
                entity.Property(e => e.UniqueVisitors).HasColumnName("unique_visitors");
                entity.Property(e => e.SegmentLabel).HasColumnName("segment_label");
                entity.Property(e => e.PercentageValue).HasColumnName("percentage_value");
                entity.Property(e => e.RecordDate).HasColumnName("record_date");

                // 3. Configure the unique constraint
                entity.HasIndex(g => new { g.SegmentLabel, g.RecordDate })
                    .IsUnique()
                    .HasDatabaseName("UQ_Gender_Segment");
            });
        }
    }
}