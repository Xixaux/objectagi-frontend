// File: Models/ApplicationDbContext_SetNotifications.cs
using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_SetNotifications : DbContext
    {
        public ApplicationDbContext_SetNotifications(DbContextOptions<ApplicationDbContext_SetNotifications> options)
            : base(options)
        {
        }

        public DbSet<SetNotifications> SetNotifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SetNotifications>(entity =>
            {
                entity.ToTable("SetNotifications");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Communication).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.Security).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.Meetups).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.Comments).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.Mention).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.Follow).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.Inquiry).IsRequired().HasDefaultValue(false);
            });
        }
    }
}