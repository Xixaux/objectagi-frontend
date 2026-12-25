// DbContextClass_ObjectLibrary.cs

using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_ObjectLibrary : DbContext
{
    public DbSet<ObjectLibrary> ObjectLibrary { get; set; } = null!;

    public DbContextClass_ObjectLibrary(DbContextOptions<DbContextClass_ObjectLibrary> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ObjectLibrary>(entity =>
        {
            entity.ToTable("ThingAttributes", "engine");

            // No primary key in model (we removed OID), so we mark it as keyless for safety
            entity.HasNoKey();

            // Map column names exactly as they appear in PostgreSQL
            entity.Property(e => e.ObjectName).HasColumnName("ObjectName");
            entity.Property(e => e.IsPhysical).HasColumnName("IsPhysical");
            entity.Property(e => e.PhysicalObjectType).HasColumnName("PhysicalObjectType");
            entity.Property(e => e.TotalSize).HasColumnName("TotalSize");
            entity.Property(e => e.AmountOfSubjObjects).HasColumnName("AmountOfSubjObjects");
            entity.Property(e => e.Color).HasColumnName("Color");
            entity.Property(e => e.Sound).HasColumnName("Sound");
            entity.Property(e => e.Taste).HasColumnName("Taste");
            entity.Property(e => e.Texture).HasColumnName("Texture");
            entity.Property(e => e.Scent).HasColumnName("Scent");
            entity.Property(e => e.CreatedBy).HasColumnName("CreatedBy");
            entity.Property(e => e.Length).HasColumnName("Length");
            entity.Property(e => e.Height).HasColumnName("Height");
            entity.Property(e => e.Width).HasColumnName("Width");
            entity.Property(e => e.Weight).HasColumnName("Weight");
            entity.Property(e => e.ShapeDescriptor).HasColumnName("ShapeDescriptor");
            entity.Property(e => e.Dimension).HasColumnName("Dimension");
            entity.Property(e => e.X_coordinates).HasColumnName("X_coordinates");
            entity.Property(e => e.Y_coordinates).HasColumnName("Y_coordinates");
            entity.Property(e => e.Z_coordinates).HasColumnName("Z_coordinates");
            entity.Property(e => e.Age).HasColumnName("Age");
            entity.Property(e => e.Existential_Status).HasColumnName("Existential_Status");
            entity.Property(e => e.Descriptor).HasColumnName("Descriptor");
            entity.Property(e => e.Action).HasColumnName("Action");
            entity.Property(e => e.Conditionalif).HasColumnName("Conditionalif");
            entity.Property(e => e.ConditionalAction).HasColumnName("ConditionalAction");
            entity.Property(e => e.ConditionalStatement).HasColumnName("ConditionalStatement");
            entity.Property(e => e.AttributeName).HasColumnName("AttributeName");
            entity.Property(e => e.AttributeDescriptor).HasColumnName("AttributeDescriptor");
            entity.Property(e => e.System_Date_Time).HasColumnName("System_Date_Time");
        });
    }
}