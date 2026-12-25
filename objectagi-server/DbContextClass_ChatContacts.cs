using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_ChatContacts : DbContext
    {
        public ApplicationDbContext_ChatContacts(DbContextOptions<ApplicationDbContext_ChatContacts> options)
            : base(options)
        {
        }

        public DbSet<ChatContact> ChatContacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ChatContact>(entity =>
            {
                entity.ToTable("chat_contacts");           // keep as-is if table name is lowercase
                entity.HasKey(e => new { e.ChatId, e.ContactId });
                entity.Property(e => e.ChatId).IsRequired();
                entity.Property(e => e.ContactId).IsRequired();
            });
        }
    }
}