using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using Microsoft.SqlServer.Server;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server
{
    public class ApplicationDbContext_FrontEndStatistics : DbContext
    {
        public ApplicationDbContext_FrontEndStatistics(DbContextOptions<ApplicationDbContext_FrontEndStatistics> options)
            : base(options)
        {
        }

        public DbSet<FrontEndStatistics> FrontEndStatistics { get; set; }
    }
}