using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Data
{
    public class UI_NotificationsContext : DbContext
    {
        public UI_NotificationsContext(DbContextOptions<UI_NotificationsContext> options)
            : base(options)
        {
        }

        public DbSet<UI_Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UI_Notification>(entity =>
            {
                // Map table and schema
                entity.ToTable("UI_Notifications", "interface");

                // Primary Key & Column Mappings
                entity.HasKey(e => e.NotificationId);
                entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
                entity.Property(e => e.Title).HasColumnName("Title");
                entity.Property(e => e.Message).HasColumnName("Message");
                entity.Property(e => e.Category).HasColumnName("Category");
                entity.Property(e => e.Author).HasColumnName("Author");
                entity.Property(e => e.InitiateDate).HasColumnName("InitiateDate");
                entity.Property(e => e.EndDate).HasColumnName("EndDate");
                entity.Property(e => e.Status).HasColumnName("Status").HasDefaultValue("Active");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}