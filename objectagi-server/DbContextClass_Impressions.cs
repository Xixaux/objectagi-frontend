using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextImpressions : DbContext
    {
        public ApplicationDbContextImpressions(DbContextOptions<ApplicationDbContextImpressions> options)
            : base(options)
        {
        }
        
        public DbSet<Impressions> Impressions { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Impressions>(entity =>
            {
                // Map to the analytics schema
                entity.ToTable("Impressions", schema: "analytics");

                // Map properties to snake_case PostgreSQL columns
                entity.HasKey(e => e.ImpressionId);
                entity.Property(e => e.ImpressionId).HasColumnName("impression_id");
                entity.Property(e => e.ImpressionCount).HasColumnName("impression_count");
                entity.Property(e => e.TimePeriodLabel).HasColumnName("time_period_label");
                entity.Property(e => e.SummaryAmount).HasColumnName("summary_amount");
                entity.Property(e => e.RecordDate).HasColumnName("record_date");

                // Configure the composite UNIQUE constraint
                entity.HasIndex(i => new { 
                    i.TimePeriodLabel, 
                    i.RecordDate 
                })
                .IsUnique()
                .HasDatabaseName("UQ_Impressions_Period");
            });
        }
    }
}