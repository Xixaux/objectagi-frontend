using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server
{
    public class DBContext_AccountHealthMonitor : DbContext
    {
        public DBContext_AccountHealthMonitor(DbContextOptions<DBContext_AccountHealthMonitor> options)
            : base(options)
        {
        }

        public DbSet<SQLModel_AccountHealthMonitor> AccountHealthMonitors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SQLModel_AccountHealthMonitor>(entity =>
            {
                entity.ToTable("AccountHealthMonitor", "interface");
                entity.HasKey(e => e.MonitorID);

                entity.Property(e => e.MonitorID)
                      .HasDefaultValueSql("gen_random_uuid()");

                entity.Property(e => e.RecordedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}