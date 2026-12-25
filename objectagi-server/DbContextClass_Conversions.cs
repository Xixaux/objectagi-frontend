using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models; 

namespace IntelligenceAnalytics.Data
{
    // Renamed the DbContext from ApplicationDbContextConversations to the correct ApplicationDbContextConversions
    public class ApplicationDbContextConversions : DbContext
    {
        // Renamed the constructor type
        public ApplicationDbContextConversions(DbContextOptions<ApplicationDbContextConversions> options)
            : base(options)
        {
        }
        
        // DbSet for the Conversions table, using the corrected model name
        public DbSet<ConversionsWidget> ConversionsWidgets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration for the Conversions table, using the corrected model name
            modelBuilder.Entity<ConversionsWidget>()
                .HasIndex(c => new { c.TimePeriodLabel, c.RecordDate })
                .IsUnique()
                .HasDatabaseName("UQ_Conversions_Period");
        }
    }
}
