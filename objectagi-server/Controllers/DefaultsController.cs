// File: Controllers/TeamMembersController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamMembersController : ControllerBase
    {
        private readonly ApplicationDbContext_Defaults _context;

        public TeamMembersController(ApplicationDbContext_Defaults context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var members = await _context.TeamMembers.ToListAsync();
            return Ok(members);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TeamMembers member)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                _context.TeamMembers.Add(member);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Team member added successfully", member });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to add team member", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] TeamMembers member)
        {
            if (id != member.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                var existing = await _context.TeamMembers.FindAsync(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Team member not found" });
                }

                existing.Name = member.Name;
                existing.Email = member.Email;
                existing.Role = member.Role;
                existing.Avatar = member.Avatar;

                await _context.SaveChangesAsync();
                return Ok(new { message = "Team member updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update team member", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var member = await _context.TeamMembers.FindAsync(id);
                if (member == null)
                {
                    return NotFound(new { message = "Team member not found" });
                }

                _context.TeamMembers.Remove(member);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Team member deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete team member", error = ex.Message });
            }
        }
    }
}