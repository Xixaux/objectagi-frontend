// File: Models/ApplicationDbContext_TeamMembers.cs
using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_Defaults : DbContext
    {
        public ApplicationDbContext_Defaults(DbContextOptions<ApplicationDbContext_Defaults> options)
            : base(options)
        {
        }

        public DbSet<TeamMembers> TeamMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TeamMembers>(entity =>
            {
                entity.ToTable("TeamMembers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Avatar).HasMaxLength(500);
            });
        }
    }
}