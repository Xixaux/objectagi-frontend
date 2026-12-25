// Controllers/RegisteredKnowledgeController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ObjectAGI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RegisteredKnowledgeController : ControllerBase
{
    private readonly DbContextClass_RegisteredKnowledge _context;

    public RegisteredKnowledgeController(DbContextClass_RegisteredKnowledge context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RegisteredKnowledge>>> GetAll()
    {
        var data = await _context.RegisteredKnowledge
            .AsNoTracking()
            .Where(k => k.Category == "knowledge_package")   // Filter to only knowledge packages as shown in frontend
            .OrderBy(k => k.PackageName)
            .ToListAsync();

        return Ok(data);
    }
}