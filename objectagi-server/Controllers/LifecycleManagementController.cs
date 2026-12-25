// Controllers/LifecycleManagementController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LifecycleManagementController : ControllerBase
{
    private readonly DbContextClass_LifecycleManagement _context;

    public LifecycleManagementController(DbContextClass_LifecycleManagement context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LifecycleManagement>>> GetAll()
    {
        var data = await _context.LifecycleManagement
            .AsNoTracking()
            .OrderByDescending(l => l.ActionTimestamp ?? l.CreatedAt)
            .ToListAsync();

        return Ok(data);
    }
}