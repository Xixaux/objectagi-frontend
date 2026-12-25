using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_eHumanLibrary : DbContext
{
    public DbSet<eHumanLibrary> eHumanLibrary { get; set; } = null!;

    public DbContextClass_eHumanLibrary(DbContextOptions<DbContextClass_eHumanLibrary> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<eHumanLibrary>(entity =>
        {
            // Correct table and schema
            entity.ToTable("eHumanLibrary", "engine");

            // Primary key matches the actual table
            entity.HasKey(e => e.AILibraryID);

            // Column mappings (Property in C# → Actual column name in PostgreSQL)
            entity.Property(e => e.AILibraryID).HasColumnName("AILibraryID");

            entity.Property(e => e.AI_FirstName).HasColumnName("AI_FirstName");
            entity.Property(e => e.AI_LastName).HasColumnName("AI_LastName");

            entity.Property(e => e.Skills).HasColumnName("Skills");
            entity.Property(e => e.Aggregated_Skill_Level).HasColumnName("Aggregated_Skill_Level");
            entity.Property(e => e.ObjectiveCategory).HasColumnName("ObjectiveCategory");
            entity.Property(e => e.AllowedActions).HasColumnName("AllowedActions");
            entity.Property(e => e.ProtectionLevel).HasColumnName("ProtectionLevel");
            entity.Property(e => e.Status).HasColumnName("Status");
            entity.Property(e => e.DateCreated).HasColumnName("DateCreated");

            // Optional fields you might want later
            entity.Property(e => e.AI_IQ).HasColumnName("AI_IQ");
            entity.Property(e => e.PersonalityType).HasColumnName("PersonalityType");
            entity.Property(e => e.Notes).HasColumnName("Notes");
        });
    }
}