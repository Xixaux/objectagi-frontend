using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_SelfModification : DbContext
{
    public DbSet<SelfModification> SelfModification { get; set; } = null!;

    public DbContextClass_SelfModification(DbContextOptions<DbContextClass_SelfModification> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SelfModification>(entity =>
        {
            entity.ToTable("SelfModificationProperties", "engine");

            entity.HasKey(e => e.SelfModID);

            entity.Property(e => e.SelfModID).HasColumnName("SelfModID");

            // Updated boolean properties
            entity.Property(e => e.Is_Self_Aware)
                  .HasColumnName("Is_Self_Aware")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Write_Source_Code)
                  .HasColumnName("Can_Write_Source_Code")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Modify_Thought_Speed)
                  .HasColumnName("Can_Modify_Thought_Speed")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Modify_Thought_Storage_Space)
                  .HasColumnName("Can_Modify_Thought_Storage_Space")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Modify_Other_AI)
                  .HasColumnName("Can_Modify_Other_AI")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Modify_Memories)
                  .HasColumnName("Can_Modify_Memories")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Modify_Skills_Learned)
                  .HasColumnName("Can_Modify_Skills_Learned")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_View_Own_Design)
                  .HasColumnName("Can_View_Own_Design")
                  .HasColumnType("boolean");

            entity.Property(e => e.Can_Modify_Own_Instincts)
                  .HasColumnName("Can_Modify_Own_Instincts")
                  .HasColumnType("boolean");

            // Other unchanged properties (keep as they are)
            entity.Property(e => e.Self_Modification_Type).HasColumnName("Self_Modification_Type");
            entity.Property(e => e.Category).HasColumnName("Category");
            entity.Property(e => e.Execution_Attribute).HasColumnName("Execution_Attribute");
            entity.Property(e => e.Location).HasColumnName("Location");
            entity.Property(e => e.Condition_To_Execute).HasColumnName("Condition_To_Execute");
            entity.Property(e => e.Condition_To_Suspend).HasColumnName("Condition_To_Suspend");
            entity.Property(e => e.Revoke_SelfModification_Condition).HasColumnName("Revoke_SelfModification_Condition");
            entity.Property(e => e.Date_Assigned).HasColumnName("Date_Assigned");
        });
    }
}