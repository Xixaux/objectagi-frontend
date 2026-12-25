using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using FrontEndObjectAGI; // Replace with your DbContext namespace

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FrontEndStatisticsController : ControllerBase
    {
        private readonly ApplicationDbContext_FrontEndStatistics _context; // Replace with your DbContext

        public FrontEndStatisticsController(ApplicationDbContext_FrontEndStatistics context)
        {
            _context = context;
        }

        [HttpGet("latest")]
        public async Task<ActionResult<FrontEndStatistics>> GetLatestStatistics()
        {
            var stats = await _context.FrontEndStatistics
                .OrderByDescending(s => s.Id) // Adjust ordering as needed
                .FirstOrDefaultAsync();
            
            if (stats == null)
            {
                return NotFound();
            }

            return Ok(stats);
        }
    }
}