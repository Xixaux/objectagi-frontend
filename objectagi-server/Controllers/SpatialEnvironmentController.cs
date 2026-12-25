using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using FrontEndObjectAGI.Server.Data;
using System.Security.Claims;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SpatialEnvironmentController : ControllerBase
    {
        private readonly DbContextClass_SpatialEnvironment _db;
        private readonly ILogger<SpatialEnvironmentController> _logger;

        public SpatialEnvironmentController(DbContextClass_SpatialEnvironment db, ILogger<SpatialEnvironmentController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet("markers")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SpatialMarkerDto>))]
        public async Task<IActionResult> GetMarkers()
        {
            try
            {
                Guid? targetUserId = null;

                // 1. Exact claims resolution mirroring your working Account Health Monitor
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

                if (!targetUserId.HasValue)
                {
                    _logger.LogWarning("GetMarkers: Could not resolve user context from authentication claims.");
                    return Ok(new List<SpatialMarkerDto>());
                }

                // 2. Query strictly using the resolved user ID against your spatial entity
                var entities = await _db.SpatialMarkers
                    .AsNoTracking()
                    .Where(e => e.UserId == targetUserId.Value)
                    .ToListAsync();

                // 3. Map Entity → DTO
                var markers = entities.Select(e => new SpatialMarkerDto
                {
                    Id = e.Id,
                    ShapeType = e.ShapeType,
                    Label = e.Label,
                    X = e.X,
                    Y = e.Y,
                    Z = e.Z,
                    Size = e.Size,
                    ColorHex = e.ColorHex
                }).ToList();

                return Ok(markers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching spatial markers.");
                return StatusCode(500, new { message = "An internal error occurred.", error = ex.Message });
            }
        }
    }
}