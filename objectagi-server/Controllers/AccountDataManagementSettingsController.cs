using FrontEndObjectAGI.Server.M_MessengerApi;
using FrontEndObjectAGI.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/SetDataManagement")]
    public class AccountDataManagementSettingsController : ControllerBase
    {
        private readonly DBContext_AccountDataManagement _context;
        private readonly ILogger<AccountDataManagementSettingsController> _logger;

        public AccountDataManagementSettingsController(
            DBContext_AccountDataManagement context,
            ILogger<AccountDataManagementSettingsController> logger)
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

        // GET: api/SetDataManagement/overview
        [HttpGet("overview")]
        public async Task<IActionResult> GetDataManagement()
        {
            try
            {
                var targetUserGuid = await ResolveAuthenticatedUserGuidAsync();

                if (!targetUserGuid.HasValue)
                {
                    _logger.LogWarning("GetDataManagement: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var record = await _context.DataManagementSettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (record == null)
                {
                    return Ok(new DataManagementSettings
                    {
                        UserGuid = targetUserGuid.Value
                    });
                }

                return Ok(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching DataManagementSettings.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/SetDataManagement
        [HttpPost]
        public async Task<IActionResult> SaveDataManagement([FromBody] JsonElement incomingData)
        {
            try
            {
                var targetUserGuid = await ResolveAuthenticatedUserGuidAsync();

                if (!targetUserGuid.HasValue)
                {
                    _logger.LogWarning("SaveDataManagement: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                string autoDelete = incomingData.TryGetProperty("AutoDeleteAfterDays", out var adProp) && adProp.ValueKind == JsonValueKind.String
                    ? adProp.GetString()!
                    : "never";

                string visibility = incomingData.TryGetProperty("DefaultDataVisibility", out var visProp) && visProp.ValueKind == JsonValueKind.String
                    ? visProp.GetString()!
                    : "team";

                int timeout = incomingData.TryGetProperty("SessionTimeoutHours", out var toProp) && toProp.TryGetInt32(out var parsedTimeout)
                    ? parsedTimeout
                    : 24;

                int? delegateUserId = null;
                if (incomingData.TryGetProperty("DelegateUserId", out var delElement))
                {
                    if (delElement.ValueKind == JsonValueKind.Number && delElement.TryGetInt32(out int numId))
                    {
                        delegateUserId = numId;
                    }
                    else if (delElement.ValueKind == JsonValueKind.String && int.TryParse(delElement.GetString(), out int strId))
                    {
                        delegateUserId = strId;
                    }
                }

                var existingRecord = await _context.DataManagementSettings
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (existingRecord == null)
                {
                    int resolvedUserId = 1;
                    if (incomingData.TryGetProperty("UserId", out var uidProp) && uidProp.ValueKind == JsonValueKind.Number && uidProp.TryGetInt32(out int parsedUid) && parsedUid > 0)
                    {
                        resolvedUserId = parsedUid;
                    }
                    else
                    {
                        var anyUserRow = await _context.DataManagementSettings
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);
                        if (anyUserRow != null)
                        {
                            resolvedUserId = anyUserRow.UserId;
                        }
                    }

                    var newRecord = new DataManagementSettings
                    {
                        UserId = resolvedUserId,
                        UserGuid = targetUserGuid.Value,
                        AutoDeleteAfterDays = autoDelete,
                        DefaultDataVisibility = visibility,
                        SessionTimeoutHours = timeout,
                        DelegateUserId = delegateUserId,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = null
                    };

                    _context.DataManagementSettings.Add(newRecord);
                }
                else
                {
                    existingRecord.AutoDeleteAfterDays = autoDelete;
                    existingRecord.DefaultDataVisibility = visibility;
                    existingRecord.SessionTimeoutHours = timeout;
                    existingRecord.DelegateUserId = delegateUserId;
                    existingRecord.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Data Management settings saved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving DataManagementSettings.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}