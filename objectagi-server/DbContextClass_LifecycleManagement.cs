// DbContextClass_LifecycleManagement.cs

using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_LifecycleManagement : DbContext
{
    public DbSet<LifecycleManagement> LifecycleManagement { get; set; } = null!;

    public DbContextClass_LifecycleManagement(DbContextOptions<DbContextClass_LifecycleManagement> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LifecycleManagement>(entity =>
        {
            entity.ToTable("LifecycleManagement", "interface");

            entity.HasKey(e => e.LifecycleID);

            entity.Property(e => e.LifecycleID).HasColumnName("LifecycleID");
            entity.Property(e => e.AgentID).HasColumnName("AgentID");
            entity.Property(e => e.TriggerCondition).HasColumnName("TriggerCondition");
            entity.Property(e => e.CurrentStatus).HasColumnName("CurrentStatus");
            entity.Property(e => e.LastAction).HasColumnName("LastAction");
            entity.Property(e => e.ActionTimestamp).HasColumnName("ActionTimestamp");
            entity.Property(e => e.Reason).HasColumnName("Reason");
            entity.Property(e => e.InitiatedBy).HasColumnName("InitiatedBy");
            entity.Property(e => e.Notes).HasColumnName("Notes");
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");
        });
    }
}