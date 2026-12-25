using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;

public class ApplicationDbContext5 : DbContext
{
    public DbSet<Logs> Logs { get; set; }

    public ApplicationDbContext5(DbContextOptions<ApplicationDbContext5> options)
        : base(options)
    {
    }
}