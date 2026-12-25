// File: Controllers/SetPlanController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetPlanController : ControllerBase
    {
        private readonly ApplicationDbContext_SetPlan _context;

        public SetPlanController(ApplicationDbContext_SetPlan context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var settings = await _context.SetPlan.FirstOrDefaultAsync();
            if (settings == null)
            {
                return NotFound("No plan settings found.");
            }
            return Ok(settings);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SetPlan form)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                _context.SetPlan.Add(form);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Plan settings submitted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to save settings", error = ex.Message });
            }
        }
    }
}