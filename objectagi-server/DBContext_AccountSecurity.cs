using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;

namespace FrontEndObjectAGI.Server.M_MessengerApi
{
    public class DBContext_AccountSecurity : DbContext
    {
        public DBContext_AccountSecurity(DbContextOptions<DBContext_AccountSecurity> options)
            : base(options)
        {
        }

        public DbSet<SQLModel_AccountSecurity> AccountFailsafeControls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SQLModel_AccountSecurity>(entity =>
            {
                entity.ToTable("AccountFailsafeControls", "appsettings");
                entity.HasKey(e => e.FailsafeControlsId);
            });
        }
    }
}