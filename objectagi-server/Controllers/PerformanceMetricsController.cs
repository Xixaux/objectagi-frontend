// Controllers/PerformanceMetricsController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PerformanceMetricsController : ControllerBase
{
    private readonly DbContextClass_PerformanceMetrics _context;

    public PerformanceMetricsController(DbContextClass_PerformanceMetrics context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PerformanceMetrics>>> GetAll()
    {
        var data = await _context.PerformanceMetrics
            .AsNoTracking()
            .OrderByDescending(p => p.RecordedAt)
            .ToListAsync();

        return Ok(data);
    }
}