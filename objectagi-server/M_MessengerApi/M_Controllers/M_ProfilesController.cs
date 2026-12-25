using FrontEndObjectAGI.Server.Models;
using M_Models.M_Dtos;
using M_Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace M_Controllers
{
    [Route("api/M_messenger/profiles")]
    [ApiController]
    public class M_ProfilesController : ControllerBase
    {
        private readonly M_IMessengerRepository M_repository;
        private readonly ApplicationDbContext_Profiles _profilesContext;

        public M_ProfilesController(M_IMessengerRepository M_repository, ApplicationDbContext_Profiles profilesContext)
        {
            this.M_repository = M_repository;
            this._profilesContext = profilesContext;
        }

        [HttpGet("me")]
        public async Task<ActionResult<M_ProfileDto>> M_GetCurrentProfile()
        {
            var authenticatedUserId = User?.Claims?.FirstOrDefault(c => c.Type == "sub")?.Value
                                   ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);

            // If user is a guest, return a clean default guest profile structure
            if (string.IsNullOrEmpty(authenticatedUserId))
            {
                if (Request.Headers.TryGetValue("X-Guest-Id", out var guestHeader))
                {
                    return Ok(new M_ProfileDto
                    {
                        M_Id = $"guest_{guestHeader}",
                        M_Name = "Guest User",
                        M_Email = "guest@objectagi.local",
                        M_Status = "online",
                        M_Avatar = "/assets/images/avatars/default.jpg",
                        M_About = "Anonymous Session"
                    });
                }
                return Unauthorized("Token claims or Guest ID could not be resolved.");
            }

            try
            {
                var connection = _profilesContext.Database.GetDbConnection();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT ""FirstName"", ""LastName"", ""Email"" 
                        FROM public.""AspNetUsers"" 
                        WHERE ""Id"" = @id";

                    var parameter = command.CreateParameter();
                    parameter.ParameterName = "@id";
                    parameter.Value = authenticatedUserId;
                    command.Parameters.Add(parameter);

                    if (connection.State != ConnectionState.Open)
                        await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return Ok(new M_ProfileDto
                            {
                                M_Id = authenticatedUserId,
                                M_Name = $"{reader.GetString(0)} {reader.GetString(1)}",
                                M_Email = reader.GetString(2),
                                M_Status = "online",
                                M_Avatar = "/assets/images/avatars/default.jpg",
                                M_About = "Active Session"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }

            return NotFound("User profile matching the token session ID was not found.");
        }

        [HttpGet("{M_id}")]
        public async Task<ActionResult<M_ProfileDto>> M_GetProfile(string M_id)
        {
            if (string.Equals(M_id, "me", StringComparison.OrdinalIgnoreCase))
            {
                return await M_GetCurrentProfile();
            }

            var M_profile = await M_repository.M_GetProfileAsync(M_id);
            return M_profile != null ? Ok(M_profile) : NotFound();
        }

        [HttpPut("{M_id}")]
        public async Task<IActionResult> M_UpdateProfile(string M_id, M_ProfileDto M_profileDto)
        {
            var authenticatedUserId = User?.Claims?.FirstOrDefault(c => c.Type == "sub")?.Value
                                   ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.Equals(M_id, "me", StringComparison.OrdinalIgnoreCase))
            {
                M_id = authenticatedUserId;
            }

            if (M_id != authenticatedUserId)
                return Forbid("You cannot modify another user's profile.");

            await M_repository.M_UpdateProfileAsync(M_profileDto);
            return NoContent();
        }
    }
}