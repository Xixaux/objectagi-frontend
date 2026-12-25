using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ObjectAGI; 

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CognitiveModelViewController : ControllerBase
{
    private readonly DbContextClass_CognitiveModelView _context;

    public CognitiveModelViewController(DbContextClass_CognitiveModelView context)
    {
        _context = context;
    }

    // GET: api/CognitiveModelView?ehumanId={guid} → Returns brain regions for a specific eHuman
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CognitiveModelView>>> GetAll([FromQuery] Guid? ehumanId)
    {
        var query = _context.CognitiveModelView.AsQueryable();

        // Filter by eHuman if ID is provided
        if (ehumanId.HasValue)
        {
            query = query.Where(r => r.EHumanId == ehumanId.Value);
        }

        var regions = await query
            .OrderBy(r => r.Id)
            .ToListAsync();

        return Ok(regions);
    }

    // GET: api/CognitiveModelView/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CognitiveModelView>> GetById(int id)
    {
        var region = await _context.CognitiveModelView.FindAsync(id);

        if (region == null)
            return NotFound();

        return Ok(region);
    }

    // POST: api/CognitiveModelView → Register a new neural region for an eHuman
    [HttpPost]
    public async Task<ActionResult<CognitiveModelView>> Create([FromBody] CognitiveModelView region)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        region.CreatedAt = DateTime.UtcNow;
        region.UpdatedAt = DateTime.UtcNow;

        _context.CognitiveModelView.Add(region);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = region.Id }, region);
    }

    // PATCH: api/CognitiveModelView/{id}/telemetry → Update live load and status
    [HttpPatch("{id}/telemetry")]
    public async Task<ActionResult<CognitiveModelView>> UpdateTelemetry(int id, [FromBody] TelemetryUpdateRequest request)
    {
        var region = await _context.CognitiveModelView.FindAsync(id);
        if (region == null)
            return NotFound();

        region.Status = request.Status ?? region.Status;
        region.LoadPercentage = request.LoadPercentage ?? region.LoadPercentage;
        region.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(region);
    }

    // PUT: api/CognitiveModelView/{id} → Full update of spatial coordinates and rotation
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CognitiveModelView updatedRegion)
    {
        if (id != updatedRegion.Id)
            return BadRequest();

        var existing = await _context.CognitiveModelView.FindAsync(id);
        if (existing == null)
            return NotFound();

        // Update link and core info
        existing.EHumanId = updatedRegion.EHumanId;
        existing.RegionName = updatedRegion.RegionName;
        existing.Status = updatedRegion.Status;
        existing.LoadPercentage = updatedRegion.LoadPercentage;

        // Update 3D Spatial data
        existing.PosX = updatedRegion.PosX;
        existing.PosY = updatedRegion.PosY;
        existing.PosZ = updatedRegion.PosZ;
        existing.RotX = updatedRegion.RotX;
        existing.RotY = updatedRegion.RotY;
        existing.RotZ = updatedRegion.RotZ;

        // Update Metadata (JSONB)
        existing.Metadata = updatedRegion.Metadata;
        
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}

// DTO for partial telemetry updates
public class TelemetryUpdateRequest
{
    public string? Status { get; set; }
    public int? LoadPercentage { get; set; }
}