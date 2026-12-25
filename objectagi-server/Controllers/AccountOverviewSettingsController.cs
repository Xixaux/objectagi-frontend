using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using FrontEndObjectAGI.Server.M_MessengerApi;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/GeneralSettings")]
    public class AccountOverviewSettingsController : ControllerBase
    {
        private readonly DBContext_AccountOverview _context;
        private readonly ILogger<AccountOverviewSettingsController> _logger;

        public AccountOverviewSettingsController(
            DBContext_AccountOverview context,
            ILogger<AccountOverviewSettingsController> logger)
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

        // GET: api/GeneralSettings/overview
        [HttpGet("overview")]
        public async Task<IActionResult> GetAccountOverview()
        {
            try
            {
                var targetUserGuid = await ResolveAuthenticatedUserGuidAsync();

                if (!targetUserGuid.HasValue)
                {
                    _logger.LogWarning("GetAccountOverview: Could not resolve user GUID from token claims.");
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var record = await _context.AccountOverviews
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (record == null)
                {
                    return Ok(new SQLModel_AccountOverview
                    {
                        UserGuid = targetUserGuid.Value
                    });
                }

                return Ok(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching AccountOverview.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/GeneralSettings
        [HttpPost]
        public async Task<IActionResult> SaveAccountOverview([FromBody] SQLModel_AccountOverview incomingData)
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
                    return Unauthorized(new { success = false, message = "Unable to resolve authenticated user." });
                }

                var existingRecord = await _context.AccountOverviews
                    .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);

                if (existingRecord == null)
                {
                    // Resolve matching integer UserId if needed before inserting
                    var resolvedUserId = incomingData.UserId;
                    if (resolvedUserId <= 0)
                    {
                        var fallbackExisting = await _context.AccountOverviews
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.UserGuid == targetUserGuid.Value);
                        resolvedUserId = fallbackExisting?.UserId ?? 1;
                    }

                    incomingData.AccountOverviewId = 0;
                    incomingData.UserId = resolvedUserId;
                    incomingData.UserGuid = targetUserGuid.Value;
                    incomingData.CreatedAt = DateTime.UtcNow;
                    incomingData.UpdatedAt = null;

                    _context.AccountOverviews.Add(incomingData);
                }
                else
                {
                    existingRecord.Name = incomingData.Name;
                    existingRecord.Username = incomingData.Username;
                    existingRecord.Title = incomingData.Title;
                    existingRecord.Company = incomingData.Company;
                    existingRecord.Notes = incomingData.Notes;
                    existingRecord.Email = incomingData.Email;
                    existingRecord.PhoneNumber = incomingData.PhoneNumber;
                    existingRecord.Country = incomingData.Country;
                    existingRecord.Language = incomingData.Language;
                    existingRecord.PrimaryUse = incomingData.PrimaryUse;
                    existingRecord.Industry = incomingData.Industry;
                    existingRecord.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Account overview settings saved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving AccountOverview.");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}