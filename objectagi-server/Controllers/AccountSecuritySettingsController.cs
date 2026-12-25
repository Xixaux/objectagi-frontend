using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.M_MessengerApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/FailsafeControls")]
    public class AccountSecuritySettingsController : ControllerBase
    {
        private readonly DBContext_AccountSecurity _context;
        private readonly ILogger<AccountSecuritySettingsController> _logger;

        public AccountSecuritySettingsController(
            DBContext_AccountSecurity context,
            ILogger<AccountSecuritySettingsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private async Task<Guid?> ResolveAuthenticatedUserGuidAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                              ?? User.FindFirstValue("sub")
                              ?? User.FindFirstValue("id");

            if (Guid.TryParse(userIdClaim, out var parsedGuid))
            {
                return parsedGuid;
            }

            var emailOrName = userIdClaim
                              ?? User.FindFirstValue(ClaimTypes.Email)
                              ?? User.FindFirstValue(ClaimTypes.Name);

            if (!string.IsNullOrWhiteSpace(emailOrName))
            {
                var dbUserId = await _context.Database
                    .SqlQueryRaw<string>(
                        $@"SELECT ""Id"" FROM public.""AspNetUsers"" WHERE ""Email"" = {{0}} OR ""UserName"" = {{0}}",
                        emailOrName)
                    .FirstOrDefaultAsync();

                if (Guid.TryParse(dbUserId, out var resolvedGuid))
                {
                    return resolvedGuid;
                }
            }

            return null;
        }

        // GET: api/FailsafeControls/overview
        [HttpGet("overview")]
        public async Task<IActionResult> GetFailsafeControls()
        {
            try
            {
                var targetUserGuid = await ResolveAuthenticatedUserGuidAsync();

                if (!targetUserGuid.HasValue)
                {
                    _logger.LogWarning("GetFailsafeControls: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var record = await _context.AccountFailsafeControls
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (record == null)
                {
                    return Ok(new SQLModel_AccountSecurity
                    {
                        UserGuid = targetUserGuid.Value
                    });
                }

                return Ok(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching AccountFailsafeControls.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/FailsafeControls
        [HttpPost]
        public async Task<IActionResult> SaveFailsafeControls([FromBody] SQLModel_AccountSecurity incomingData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var targetUserGuid = await ResolveAuthenticatedUserGuidAsync();

                if (!targetUserGuid.HasValue)
                {
                    _logger.LogWarning("SaveFailsafeControls: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var existingRecord = await _context.AccountFailsafeControls
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (existingRecord == null)
                {
                    var resolvedUserId = incomingData.UserId;
                    if (resolvedUserId <= 0)
                    {
                        var fallbackExisting = await _context.AccountFailsafeControls
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);
                        resolvedUserId = fallbackExisting?.UserId ?? 1;
                    }

                    incomingData.FailsafeControlsId = 0;
                    incomingData.UserId = resolvedUserId;
                    incomingData.UserGuid = targetUserGuid.Value;
                    incomingData.CreatedAt = DateTime.UtcNow;
                    incomingData.UpdatedAt = null;

                    _context.AccountFailsafeControls.Add(incomingData);
                }
                else
                {
                    existingRecord.RevokeSelfModification = incomingData.RevokeSelfModification;
                    existingRecord.RevokeElevatedAccess = incomingData.RevokeElevatedAccess;
                    existingRecord.DisconnectAiToAiAccess = incomingData.DisconnectAiToAiAccess;
                    existingRecord.RemoveFromEnvironments = incomingData.RemoveFromEnvironments;
                    existingRecord.RemoveFromConversations = incomingData.RemoveFromConversations;
                    existingRecord.RevokeSpecificAiAccess = incomingData.RevokeSpecificAiAccess;
                    existingRecord.RevokeSelfAwareness = incomingData.RevokeSelfAwareness;
                    existingRecord.SuspendEhumans = incomingData.SuspendEhumans;
                    existingRecord.FullFailsafeActive = incomingData.FullFailsafeActive;
                    existingRecord.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Failsafe controls saved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving AccountFailsafeControls.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}