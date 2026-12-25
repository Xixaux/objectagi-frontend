using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server
{
    public class ApplicationDbContext_Messages : DbContext
    {
        public ApplicationDbContext_Messages(DbContextOptions<ApplicationDbContext_Messages> options)
            : base(options)
        {
        }

        public DbSet<MessengerMessage> MessengerMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MessengerMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.ChatId).IsRequired();
                entity.Property(e => e.ContactId).IsRequired();
                entity.Property(e => e.Value).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.ChatId);
            });
        }
    }
}