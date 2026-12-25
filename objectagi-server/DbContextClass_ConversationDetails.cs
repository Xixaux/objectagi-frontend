using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using Microsoft.SqlServer.Server;

namespace FrontEndObjectAGI.Server
{
    public class ApplicationDbContext_ConversationDetails : DbContext
    {
    public ApplicationDbContext_ConversationDetails(DbContextOptions<ApplicationDbContext_ConversationDetails> options)
        : base(options)
		{
		}

        public DbSet<FormData> FormData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
            modelBuilder.Entity<FormData>().ToTable("FormData");
            modelBuilder.Entity<FormData>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd(); // Add this to make Id auto-increment
                entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Message).HasColumnType("TEXT").IsRequired();
            });
        }
    }
}