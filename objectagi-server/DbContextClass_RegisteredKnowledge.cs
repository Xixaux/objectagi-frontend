using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_RegisteredKnowledge : DbContext
{
    public DbSet<RegisteredKnowledge> RegisteredKnowledge { get; set; } = null!;

    public DbContextClass_RegisteredKnowledge(DbContextOptions<DbContextClass_RegisteredKnowledge> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RegisteredKnowledge>(entity =>
        {
            // Updated table name after rename
            entity.ToTable("RegisteredKnowledge", "interface");

            entity.HasKey(e => e.Id);

            // Explicit column mappings
            entity.Property(e => e.Id)
                  .HasColumnName("id")
                  .UseIdentityColumn();           // serial4 / auto-increment

            entity.Property(e => e.Category)
                  .HasColumnName("category")
                  .IsRequired();                  // NOT NULL

            entity.Property(e => e.Author).HasColumnName("author");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.PackageName).HasColumnName("package_name");
            entity.Property(e => e.Version).HasColumnName("version");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.AcquireDate).HasColumnName("acquire_date");

            // Optional: Keep the check constraint reference (updated name)
            // If you renamed the constraint in SQL, update it here too:
            entity.HasCheckConstraint("RegisteredKnowledge_valid_category", 
                "category = ANY (ARRAY['assigned_ehuman', 'knowledge_package', 'installed_skill', 'iq_metric'])");
        });
    }
}