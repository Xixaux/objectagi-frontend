using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextVisits : DbContext
    {
        public ApplicationDbContextVisits(DbContextOptions<ApplicationDbContextVisits> options)
            : base(options)
        {
        }
        
        public DbSet<Visits> Visits { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Visits>(entity =>
            {
                // 1. Map to the analytics schema
                entity.ToTable("Visits", schema: "analytics");

                // 2. Map properties to snake_case PostgreSQL columns
                entity.HasKey(e => e.VisitId);
                entity.Property(e => e.VisitId).HasColumnName("visit_id");
                entity.Property(e => e.VisitCount).HasColumnName("visit_count");
                entity.Property(e => e.TimePeriodLabel).HasColumnName("time_period_label");
                entity.Property(e => e.SummaryAmount).HasColumnName("summary_amount");
                entity.Property(e => e.RecordDate).HasColumnName("record_date");

                // 3. Configure the composite UNIQUE constraint
                entity.HasIndex(v => new { 
                    v.TimePeriodLabel, 
                    v.RecordDate 
                })
                .IsUnique()
                .HasDatabaseName("UQ_Visits_Period");
            });
        }
    }
}