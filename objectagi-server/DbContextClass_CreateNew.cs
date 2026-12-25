using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using Microsoft.SqlServer.Server;

namespace FrontEndObjectAGI.Server
{
    public class ApplicationDbContext_CreateNew : DbContext
    {
    public ApplicationDbContext_CreateNew(DbContextOptions<ApplicationDbContext_CreateNew> options)
        : base(options)
		{
		}

        public DbSet<CreateNew> CreateNew { get; set; }
    }
}