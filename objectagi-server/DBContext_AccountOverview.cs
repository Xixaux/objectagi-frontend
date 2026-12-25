using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.M_MessengerApi
{
    public class DBContext_AccountOverview : DbContext
    {
        public DBContext_AccountOverview(DbContextOptions<DBContext_AccountOverview> options)
            : base(options)
        {
        }

        public DbSet<SQLModel_AccountOverview> AccountOverviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SQLModel_AccountOverview>(entity =>
            {
                entity.ToTable("AccountOverview", "appsettings");
                entity.HasKey(e => e.AccountOverviewId);
            });
        }
    }
}