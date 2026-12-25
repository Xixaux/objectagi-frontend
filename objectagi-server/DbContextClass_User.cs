using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;



public class ApplicationDbContext_U : DbContext
{
    public DbSet<User> Users { get; set; }

    public ApplicationDbContext_U(DbContextOptions<ApplicationDbContext_U> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .ToTable("Users")
            .HasKey(u => u.Id);

        modelBuilder.Entity<User>()
            .Property(u => u.Name)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<User>()
            .Property(u => u.Age)
            .IsRequired();

        modelBuilder.Entity<User>()
            .HasCheckConstraint("CK_Users_Age", "Age >= 0 AND Age <= 150");
    }
}