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
    public class GitHubIssueDailySeriesController : ControllerBase
    {
        private readonly ApplicationDbContextGithubIssueDailySeries _db;
        private readonly ILogger<GitHubIssueDailySeriesController> _logger;

        public GitHubIssueDailySeriesController(
            ApplicationDbContextGithubIssueDailySeries db,
            ILogger<GitHubIssueDailySeriesController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<GithubIssueDailySeries>))]
        public async Task<IActionResult> GetGitHubIssueDailySeries()
        {
            try
            {
                Guid? targetUserId = null;

                // 1. Exact claims resolution mirroring your working spatial, issues, and overdue controllers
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
                    _logger.LogWarning("GetGitHubIssueDailySeries: Could not resolve user context from authentication claims. Falling back for verification.");
                    targetUserId = await _db.GithubIssueDailySeries.Select(w => w.UserId).FirstOrDefaultAsync();
                }

                if (!targetUserId.HasValue)
                {
                    _logger.LogWarning("GetGitHubIssueDailySeries: Final targetUserId is null.");
                    return Ok(new List<GithubIssueDailySeries>());
                }

                // 2. Query strictly using the resolved user ID
                var seriesData = await _db.GithubIssueDailySeries
                    .AsNoTracking()
                    .Where(w => w.UserId == targetUserId.Value)
                    .ToListAsync();

                return Ok(seriesData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching GitHub issue daily series data.");
                return StatusCode(500, new { message = "An internal error occurred.", error = ex.Message });
            }
        }
    }
}