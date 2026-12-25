// File: Models/ApplicationDbContext_Information.cs
using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_Information : DbContext
    {
        public ApplicationDbContext_Information(DbContextOptions<ApplicationDbContext_Information> options)
            : base(options)
        {
        }

        public DbSet<Information> Information { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Information>(entity =>
            {
                entity.ToTable("Information");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CurrentPassword).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NewPassword).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TwoStepVerification).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.AskPasswordChange).IsRequired().HasDefaultValue(false);
            });
        }
    }
}