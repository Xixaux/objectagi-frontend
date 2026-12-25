// Controllers/OperationsViewController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OperationsViewController : ControllerBase
{
    private readonly DbContextClass_OperationsView _context;

    public OperationsViewController(DbContextClass_OperationsView context)
    {
        _context = context;
    }

    // GET: api/OperationsView  → Returns all records for React Flow
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OperationsView>>> GetAll()
    {
        var data = await _context.OperationsView
            .AsNoTracking()
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/OperationsView/{eHumanName}  → Single record
    [HttpGet("{eHumanName}")]
    public async Task<ActionResult<OperationsView>> GetByName(string eHumanName)
    {
        var item = await _context.OperationsView
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.eHumanName == eHumanName);

        if (item == null)
            return NotFound();

        return Ok(item);
    }
}