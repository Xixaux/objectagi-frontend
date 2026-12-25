using FrontEndObjectAGI.Server.Models;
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
    [Route("api/PrivacySettings")]
    public class AccountPrivacySettingsController : ControllerBase
    {
        private readonly DBContext_AccountPrivacy _context;
        private readonly ILogger<AccountPrivacySettingsController> _logger;

        public AccountPrivacySettingsController(
            DBContext_AccountPrivacy context,
            ILogger<AccountPrivacySettingsController> logger)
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

        // GET: api/PrivacySettings/overview
        [HttpGet("overview")]
        public async Task<IActionResult> GetPrivacySettings()
        {
            try
            {
                var targetUserGuid = await ResolveAuthenticatedUserGuidAsync();

                if (!targetUserGuid.HasValue)
                {
                    _logger.LogWarning("GetPrivacySettings: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var record = await _context.PrivacySettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (record == null)
                {
                    return Ok(new PrivacySettings
                    {
                        UserGuid = targetUserGuid.Value
                    });
                }

                return Ok(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching PrivacySettings.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/PrivacySettings
        [HttpPost]
        public async Task<IActionResult> SavePrivacySettings([FromBody] PrivacySettings incomingData)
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
                    _logger.LogWarning("SavePrivacySettings: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var existingRecord = await _context.PrivacySettings
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (existingRecord == null)
                {
                    var resolvedUserId = incomingData.UserId;
                    if (resolvedUserId <= 0)
                    {
                        var fallbackExisting = await _context.PrivacySettings
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);
                        resolvedUserId = fallbackExisting?.UserId ?? 1;
                    }

                    incomingData.PrivacySettingsId = 0;
                    incomingData.UserId = resolvedUserId;
                    incomingData.UserGuid = targetUserGuid.Value;
                    incomingData.CreatedAt = DateTime.UtcNow;
                    incomingData.UpdatedAt = null;

                    _context.PrivacySettings.Add(incomingData);
                }
                else
                {
                    existingRecord.IsAgiPublic = incomingData.IsAgiPublic;
                    existingRecord.AllowEhumansPublic = incomingData.AllowEhumansPublic;
                    existingRecord.HideCreatedObjects = incomingData.HideCreatedObjects;
                    existingRecord.HideTerminatedUsers = incomingData.HideTerminatedUsers;
                    existingRecord.HideCreatedUsers = incomingData.HideCreatedUsers;
                    existingRecord.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Privacy settings saved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving PrivacySettings.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}