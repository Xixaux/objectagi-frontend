using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server
{
    public class DbContextClass_GeneralSettings : DbContext
    {
        public DbContextClass_GeneralSettings(DbContextOptions<DbContextClass_GeneralSettings> options)
            : base(options)
        {
        }

        public DbSet<GeneralSettings> GeneralSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GeneralSettings>(entity =>
            {
                // Explicitly point to your Postgres schema and table name
                entity.ToTable("GeneralSettings", "appsettings");

                // Set your primary key (adjust "Id" if your primary key property has a different name)
                entity.HasKey(e => e.Id);
            });
        }
    }
}