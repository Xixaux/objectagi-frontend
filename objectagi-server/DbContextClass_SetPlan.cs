using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_SetPlan : DbContext
    {
        public ApplicationDbContext_SetPlan(DbContextOptions<ApplicationDbContext_SetPlan> options)
            : base(options)
        {
        }

        public DbSet<SetPlan> SetPlan { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SetPlan>(entity =>
            {
                entity.ToTable("SetPlan");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Plan).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CardHolder).HasMaxLength(100);
                entity.Property(e => e.CardNumber).HasMaxLength(20);
                entity.Property(e => e.CardExpiration).HasMaxLength(10);
                entity.Property(e => e.CardCVC).HasMaxLength(10);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.Zip).HasMaxLength(20);
            });
        }
    }
}