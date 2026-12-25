// File: Controllers/SetNotificationsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetNotificationsController : ControllerBase
    {
        private readonly ApplicationDbContext_SetNotifications _context;

        public SetNotificationsController(ApplicationDbContext_SetNotifications context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var settings = await _context.SetNotifications.FirstOrDefaultAsync();
            if (settings == null)
            {
                return NotFound("No notification settings found.");
            }
            return Ok(settings);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SetNotifications form)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                _context.SetNotifications.Add(form);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Notification settings submitted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to save settings", error = ex.Message });
            }
        }
    }
}