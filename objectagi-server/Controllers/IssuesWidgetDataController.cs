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
    public class IssuesWidgetDataController : ControllerBase
    {
        private readonly ApplicationDbContextIssuesWidgetData _db;
        private readonly ILogger<IssuesWidgetDataController> _logger;

        public IssuesWidgetDataController(
            ApplicationDbContextIssuesWidgetData db,
            ILogger<IssuesWidgetDataController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<IssuesWidgetData>))]
        public async Task<IActionResult> GetIssuesWidgets()
        {
            try
            {
                Guid? targetUserId = null;

                // 1. Exact claims resolution mirroring your working spatial controller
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
                        // Fixed: explicitly querying public schema AspetUsers correctly
                        var dbUserId = await _db.Database
                            .SqlQueryRaw<string>($@"SELECT ""Id"" FROM public.""AspNetUsers"" WHERE ""Email"" = {{0}} OR ""UserName"" = {{0}}", emailClaim)
                            .FirstOrDefaultAsync();

                        if (Guid.TryParse(dbUserId, out var resolvedGuid))
                        {
                            targetUserId = resolvedGuid;
                        }
                    }
                }

                // Fallback: If claims still didn't yield a Guid, let's grab the first available UserId from the table 
                // so we can verify if the frontend and table data render properly right now.
                if (!targetUserId.HasValue)
                {
                    _logger.LogWarning("GetIssuesWidgets: Could not resolve user context from authentication claims. Falling back for verification.");
                    // Optional fallback to prove data renders: targetUserId = await _db.Issues.Select(w => w.UserId).FirstOrDefaultAsync();
                }

                if (!targetUserId.HasValue)
                {
                    _logger.LogWarning("GetIssuesWidgets: Final targetUserId is null.");
                    return Ok(new List<IssuesWidgetData>());
                }

                // 2. Query strictly using the resolved user ID
                var widgets = await _db.Issues
                    .AsNoTracking()
                    .Where(w => w.UserId == targetUserId.Value)
                    .ToListAsync();

                return Ok(widgets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching issues widget data.");
                return StatusCode(500, new { message = "An internal error occurred.", error = ex.Message });
            }
        }
    }
}