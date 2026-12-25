using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Data
{
    public class DbContextClass_SpatialEnvironment : DbContext
    {
        public DbContextClass_SpatialEnvironment(DbContextOptions<DbContextClass_SpatialEnvironment> options)
            : base(options)
        {
        }

        public DbSet<SpatialEnvironment> SpatialMarkers { get; set; }

        // Mapped cleanly so we can query users without raw SQL failures
        public DbSet<ApplicationUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SpatialEnvironment>(entity =>
            {
                entity.ToTable("spatialenvironment_three", "spatial");
                entity.HasIndex(e => new { e.X, e.Y, e.Z });
            });

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("AspNetUsers", "public");
                entity.HasKey(e => e.Id);
            });
        }
    }

    /// <summary>
    /// Lightweight model representing public.AspNetUsers for safe LINQ lookups.
    /// </summary>
    [Table("AspNetUsers", Schema = "public")]
    public class ApplicationUser
    {
        [Key]
        [Column("Id")]
        public string Id { get; set; } = string.Empty;

        [Column("Email")]
        public string? Email { get; set; }

        [Column("UserName")]
        public string? UserName { get; set; }
    }
}