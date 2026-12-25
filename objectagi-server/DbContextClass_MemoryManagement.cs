// DbContextClass_MemoryManagement.cs

using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_MemoryManagement : DbContext
{
    public DbSet<MemoryManagement> MemoryManagement { get; set; } = null!;

    public DbContextClass_MemoryManagement(DbContextOptions<DbContextClass_MemoryManagement> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MemoryManagement>(entity =>
        {
            entity.ToTable("Memory_CognitiveProperties", "engine");

            entity.HasKey(e => e.MemoryID);

            entity.Property(e => e.MemoryID).HasColumnName("MemoryID");
            entity.Property(e => e.AI_Mindstate_Type).HasColumnName("AI_Mindstate_Type");
            entity.Property(e => e.Mindstate_Reason).HasColumnName("Mindstate_Reason");
            entity.Property(e => e.Mindstate_Data_Item).HasColumnName("Mindstate_Data_Item");
            entity.Property(e => e.Mindstate_Source_Identity).HasColumnName("Mindstate_Source_Identity");
            entity.Property(e => e.Mindstate_Duration).HasColumnName("Mindstate_Duration");
            entity.Property(e => e.Mindstate_Absolve_Rate).HasColumnName("Mindstate_Absolve_Rate");
            entity.Property(e => e.Mindstate_Intensity).HasColumnName("Mindstate_Intensity");
            entity.Property(e => e.Emotion_Type).HasColumnName("Emotion_Type");
            entity.Property(e => e.Emotion_Reason).HasColumnName("Emotion_Reason");
            entity.Property(e => e.Emotion_Data_Item).HasColumnName("Emotion_Data_Item");
            entity.Property(e => e.Emotion_Source_Identity).HasColumnName("Emotion_Source_Identity");
            entity.Property(e => e.Emotion_Duration).HasColumnName("Emotion_Duration");
            entity.Property(e => e.Emotion_Absolve_Rate).HasColumnName("Emotion_Absolve_Rate");
            entity.Property(e => e.Emotion_Intensity).HasColumnName("Emotion_Intensity");
            entity.Property(e => e.WordObjectStringMemory).HasColumnName("WordObjectStringMemory");
            entity.Property(e => e.Word_Count).HasColumnName("Word_Count");
            entity.Property(e => e.PartOfSentence).HasColumnName("PartOfSentence");
            entity.Property(e => e.TypeCategory).HasColumnName("TypeCategory");
            entity.Property(e => e.MemoryOf_Statementofsentence).HasColumnName("MemoryOf_Statementofsentence");
            entity.Property(e => e.MemoryOf_Sel_Physical_Feeling).HasColumnName("MemoryOf_Sel_Physical_Feeling");
            entity.Property(e => e.MemoryOf_Sel_Emotion).HasColumnName("MemoryOf_Sel_Emotion");
            entity.Property(e => e.MemoryOf_Sel_Mindstate).HasColumnName("MemoryOf_Sel_Mindstate");
            entity.Property(e => e.MemoryOf_LocationofEvent).HasColumnName("MemoryOf_LocationofEvent");
            entity.Property(e => e.MemoryOf_ThoughtOfbject).HasColumnName("MemoryOf_ThoughtOfbject");
            entity.Property(e => e.MemoryOf_IdentityofPerception).HasColumnName("MemoryOf_IdentityofPerception");
            entity.Property(e => e.MemoryOf_Size).HasColumnName("MemoryOf_Size");
            entity.Property(e => e.MemoryOf_Shape).HasColumnName("MemoryOf_Shape");
            entity.Property(e => e.MemoryOf_Dimension).HasColumnName("MemoryOf_Dimension");
            entity.Property(e => e.MemoryOf_Length).HasColumnName("MemoryOf_Length");
            entity.Property(e => e.MemoryOf_Width).HasColumnName("MemoryOf_Width");
            entity.Property(e => e.MemoryOf_Height).HasColumnName("MemoryOf_Height");
            entity.Property(e => e.MemoryOf_Texture).HasColumnName("MemoryOf_Texture");
            entity.Property(e => e.MemoryOf_Speed).HasColumnName("MemoryOf_Speed");
            entity.Property(e => e.MemoryOf_Direction).HasColumnName("MemoryOf_Direction");
            entity.Property(e => e.MemoryOf_Location).HasColumnName("MemoryOf_Location");
            entity.Property(e => e.MemoryOf_Color).HasColumnName("MemoryOf_Color");
            entity.Property(e => e.MemoryOf_Sound).HasColumnName("MemoryOf_Sound");
            entity.Property(e => e.MemoryOf_Taste).HasColumnName("MemoryOf_Taste");
            entity.Property(e => e.MemoryOf_Scent).HasColumnName("MemoryOf_Scent");
            entity.Property(e => e.MemoryOf_Touch).HasColumnName("MemoryOf_Touch");
            entity.Property(e => e.MemoryOf_AssociatedEvent).HasColumnName("MemoryOf_AssociatedEvent");
            entity.Property(e => e.IsMemory_Internal_External).HasColumnName("IsMemory_Internal_External");
            entity.Property(e => e.Value).HasColumnName("Value");
            entity.Property(e => e.Timestamp).HasColumnName("Timestamp");
        });
    }
}