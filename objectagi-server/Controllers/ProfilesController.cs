using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfilesController : ControllerBase
    {
        private readonly ApplicationDbContext_Profiles _context;
        private readonly ILogger<ProfilesController> _logger;

        public ProfilesController(ApplicationDbContext_Profiles context, ILogger<ProfilesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(string id)
        {
            try
            {
                _logger.LogInformation($"Fetching profile with ID {id}.");
                var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.Id == id);
                _logger.LogInformation($"Query result for ID {id}: {(profile != null ? $"Found: {profile.Name}" : "Null")}");
                if (profile == null)
                {
                    _logger.LogWarning($"Profile with ID {id} not found.");
                    return NotFound(new { error = $"Profile with ID {id} not found" });
                }
                _logger.LogInformation($"Retrieved profile with ID {id}: {profile.Name}");
                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching profile with ID {Id}: {Message}", id, ex.Message);
                return StatusCode(500, new { error = $"Internal server error: {ex.Message}" });
            }
        }
    }
}