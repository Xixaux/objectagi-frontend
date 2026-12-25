// Controllers/SelfModificationController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SelfModificationController : ControllerBase
{
    private readonly DbContextClass_SelfModification _context;

    public SelfModificationController(DbContextClass_SelfModification context)
    {
        _context = context;
    }

    // GET: api/SelfModification
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SelfModification>>> GetAll()
    {
        var data = await _context.SelfModification
            .AsNoTracking()
            .OrderByDescending(s => s.Date_Assigned)
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/SelfModification/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<SelfModification>> GetById(int id)
    {
        var item = await _context.SelfModification
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SelfModID == id);

        if (item == null)
            return NotFound();

        return Ok(item);
    }
}