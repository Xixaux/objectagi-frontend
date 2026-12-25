using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.M_MessengerApi
{
    public class DBContext_AccountDataManagement : DbContext
    {
        public DBContext_AccountDataManagement(DbContextOptions<DBContext_AccountDataManagement> options)
            : base(options)
        {
        }

        public DbSet<DataManagementSettings> DataManagementSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DataManagementSettings>(entity =>
            {
                entity.ToTable("DataManagementSettings", "appsettings");
                entity.HasKey(e => e.DataManagementSettingsId);
            });
        }
    }
}