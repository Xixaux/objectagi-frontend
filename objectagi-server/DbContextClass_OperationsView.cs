// DbContextClass_OperationsView.cs

using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_OperationsView : DbContext
{
    public DbSet<OperationsView> OperationsView { get; set; } = null!;

    public DbContextClass_OperationsView(DbContextOptions<DbContextClass_OperationsView> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OperationsView>(entity =>
        {
            entity.HasNoKey();                          // It's a database VIEW
            entity.ToView("OperationsView", "interface");

            entity.Property(e => e.ActiveProjects).HasColumnType("text[]");
            entity.Property(e => e.IndustrySkills).HasColumnType("text[]");
            entity.Property(e => e.Languages).HasColumnType("text[]");
        });
    }
}