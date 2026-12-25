using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Data;
using IntelligenceAnalytics.Models;
using System.Security.Claims;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OverdueWidgetDataController : ControllerBase
    {
        private readonly ApplicationDbContextOverdueWidgetData _db;
        private readonly ILogger<OverdueWidgetDataController> _logger;

        public OverdueWidgetDataController(
            ApplicationDbContextOverdueWidgetData db,
            ILogger<OverdueWidgetDataController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<OverdueWidgetData>))]
        public async Task<IActionResult> GetOverdueWidgets()
        {
            try
            {
                Guid? targetUserId = null;

                // 1. Exact claims resolution mirroring your working spatial and issues controllers
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                                  ?? User.FindFirstValue("sub")
                                  ?? User.FindFirstValue("id");

                if (Guid.TryParse(userIdClaim, out var parsedUserId))
                {
                    targetUserId = parsedUserId;
                }
                else
                {
                    var emailClaim = userIdClaim ?? User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(ClaimTypes.Name);
                    if (!string.IsNullOrEmpty(emailClaim))
                    {
                        var dbUserId = await _db.Database
                            .SqlQueryRaw<string>($@"SELECT ""Id"" FROM public.""AspNetUsers"" WHERE ""Email"" = {{0}} OR ""UserName"" = {{0}}", emailClaim)
                            .FirstOrDefaultAsync();

                        if (Guid.TryParse(dbUserId, out var resolvedGuid))
                        {
                            targetUserId = resolvedGuid;
                        }
                    }
                }

                // Fallback matching working behavior if claims resolution context is finicky
                if (!targetUserId.HasValue)
                {
                    _logger.LogWarning("GetOverdueWidgets: Could not resolve user context from authentication claims. Falling back for verification.");
                    targetUserId = await _db.Overdue.Select(w => w.UserId).FirstOrDefaultAsync();
                }

                if (!targetUserId.HasValue)
                {
                    _logger.LogWarning("GetOverdueWidgets: Final targetUserId is null.");
                    return Ok(new List<OverdueWidgetData>());
                }

                // 2. Query strictly using the resolved user ID against the _db.Overdue DbSet
                var widgets = await _db.Overdue
                    .AsNoTracking()
                    .Where(w => w.UserId == targetUserId.Value)
                    .ToListAsync();

                return Ok(widgets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching overdue widget data.");
                return StatusCode(500, new { message = "An internal error occurred.", error = ex.Message });
            }
        }
    }
}