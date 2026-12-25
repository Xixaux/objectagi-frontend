using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server
{
    public class DBContext_AccountPrivacy : DbContext
    {
        public DBContext_AccountPrivacy(DbContextOptions<DBContext_AccountPrivacy> options)
            : base(options)
        {
        }

        public DbSet<PrivacySettings> PrivacySettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PrivacySettings>(entity =>
            {
                entity.ToTable("PrivacySettings", "appsettings");
                entity.HasKey(e => e.PrivacySettingsId);
            });
        }
    }
}