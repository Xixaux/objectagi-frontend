// Controllers/ObjectLibraryController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ObjectLibraryController : ControllerBase
{
    private readonly DbContextClass_ObjectLibrary _context;

    public ObjectLibraryController(DbContextClass_ObjectLibrary context)
    {
        _context = context;
    }

    // GET: api/ObjectLibrary  → Returns all records
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ObjectLibrary>>> GetAll()
    {
        var data = await _context.ObjectLibrary
            .AsNoTracking()
            .OrderByDescending(o => o.System_Date_Time)
            .ToListAsync();

        return Ok(data);
    }
}