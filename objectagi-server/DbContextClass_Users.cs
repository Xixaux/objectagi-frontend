using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ObjectAGI.Backend.Models;

namespace ObjectAGI.Backend.Data
{
    // 1. Class name changed to ApplicationDBContext_Authentication
    public class ApplicationDBContext_Authentication : IdentityDbContext<Users>
    {
        // 2. Constructor parameter changed to the correct generic type
        public ApplicationDBContext_Authentication(DbContextOptions<ApplicationDBContext_Authentication> options)
            : base(options)
        {
        }
    }
}