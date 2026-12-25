// Controllers/MemoryManagementController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MemoryManagementController : ControllerBase
{
    private readonly DbContextClass_MemoryManagement _context;

    public MemoryManagementController(DbContextClass_MemoryManagement context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemoryManagement>>> GetAll()
    {
        var data = await _context.MemoryManagement
            .AsNoTracking()
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();

        return Ok(data);
    }
}