using FrontEndObjectAGI.Server.Models;
using IntelligenceAnalytics.Models;
using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_Conversations : DbContext
    {
        public ApplicationDbContext_Conversations(DbContextOptions<ApplicationDbContext_Conversations> options)
            : base(options)
        {
        }

        public DbSet<MessengerChat> Chats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Age>(entity => {
				entity.ToTable("Age", schema: "analytics");
				entity.Property(e => e.RecordId).HasColumnName("record_id");
				entity.Property(e => e.UniqueVisitors).HasColumnName("unique_visitors");
				entity.Property(e => e.SegmentLabel).HasColumnName("segment_label");
				entity.Property(e => e.PercentageValue).HasColumnName("percentage_value");
				entity.Property(e => e.RecordDate).HasColumnName("record_date");
			});
        }
    }
}