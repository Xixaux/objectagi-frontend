using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountHealthMonitorController : ControllerBase
    {
        private readonly DBContext_AccountHealthMonitor _context;

        public AccountHealthMonitorController(DBContext_AccountHealthMonitor context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLatestHealthMonitor([FromQuery] Guid? accountId, [FromQuery] Guid? userId)
        {
            var query = _context.AccountHealthMonitors.AsQueryable();

            // If explicit query params aren't passed, extract user identifier from JWT claims
            if (!accountId.HasValue && !userId.HasValue)
            {
                // Check multiple possible claim types where user ID or email might be stored
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                                  ?? User.FindFirstValue("sub")
                                  ?? User.FindFirstValue("id");

                if (Guid.TryParse(userIdClaim, out var parsedUserId))
                {
                    userId = parsedUserId;
                }
                else
                {
                    // If the claim is an email or username, resolve it to the User ID in AspNetUsers
                    var emailClaim = userIdClaim ?? User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(ClaimTypes.Name);
                    if (!string.IsNullOrEmpty(emailClaim))
                    {
                        var dbUserId = await _context.Database
                            .SqlQueryRaw<string>($@"SELECT ""Id"" FROM public.""AspNetUsers"" WHERE ""Email"" = {{0}} OR ""UserName"" = {{0}}", emailClaim)
                            .FirstOrDefaultAsync();

                        if (Guid.TryParse(dbUserId, out var resolvedGuid))
                        {
                            userId = resolvedGuid;
                        }
                    }
                }
            }

            if (accountId.HasValue)
            {
                query = query.Where(x => x.AccountId == accountId.Value);
            }
            else if (userId.HasValue)
            {
                query = query.Where(x => x.UserID == userId.Value);
            }
            else
            {
                return BadRequest(new { message = "Could not resolve user context from authentication claims." });
            }

            var monitorData = await query
                .OrderByDescending(x => x.RecordedAt)
                .FirstOrDefaultAsync();

            if (monitorData == null)
            {
                // Return 404 instead of falling back to another user's data
                return NotFound(new { message = $"No health monitor record found for UserID: {userId}" });
            }

            return Ok(monitorData);
        }
    }
}