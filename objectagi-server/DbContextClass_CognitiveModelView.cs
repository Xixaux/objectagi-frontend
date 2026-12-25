using Microsoft.EntityFrameworkCore;

namespace ObjectAGI;

public class DbContextClass_CognitiveModelView : DbContext
{
    public DbContextClass_CognitiveModelView(DbContextOptions<DbContextClass_CognitiveModelView> options)
        : base(options)
    {
    }

    // This connects the Model to the Controller's queries
    public DbSet<CognitiveModelView> CognitiveModelView { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // This ensures EF doesn't try to look for "CognitiveModelViews" (plural)
        modelBuilder.Entity<CognitiveModelView>()
            .ToTable("CognitiveModelView", schema: "interface");

        base.OnModelCreating(modelBuilder);
    }
}