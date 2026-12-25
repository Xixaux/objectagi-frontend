using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class eHumanLibraryController : ControllerBase
{
    private readonly DbContextClass_eHumanLibrary _context;

    public eHumanLibraryController(DbContextClass_eHumanLibrary context)
    {
        _context = context;
    }

    // GET: api/eHumanLibrary  → Returns all records for the frontend table
    [HttpGet]
    public async Task<ActionResult<IEnumerable<eHumanLibrary>>> GetAll()
    {
        var data = await _context.eHumanLibrary
            .AsNoTracking()
            .OrderByDescending(s => s.DateCreated)   // Changed to the actual date column
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/eHumanLibrary/{id}  → Single record by AILibraryID
    [HttpGet("{id}")]
    public async Task<ActionResult<eHumanLibrary>> GetById(int id)
    {
        var item = await _context.eHumanLibrary
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.AILibraryID == id);

        if (item == null)
            return NotFound();

        return Ok(item);
    }
}