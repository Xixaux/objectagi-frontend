using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_Profiles : DbContext
    {
        public ApplicationDbContext_Profiles(DbContextOptions<ApplicationDbContext_Profiles> options)
            : base(options)
        {
        }

        public DbSet<MessengerProfile> Profiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MessengerProfile>(entity =>
            {
                entity.ToTable("messenger_profiles");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.Status).HasMaxLength(20);
                entity.Property(e => e.Avatar).HasMaxLength(100);
                entity.Property(e => e.About).HasMaxLength(255);
            });
        }
    }
}