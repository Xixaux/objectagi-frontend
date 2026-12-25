// File: Controllers/InformationController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InformationController : ControllerBase
    {
        private readonly ApplicationDbContext_Information _context;

        public InformationController(ApplicationDbContext_Information context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var settings = await _context.Information.FirstOrDefaultAsync();
            if (settings == null)
            {
                return NotFound();
            }
            return Ok(settings);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Information form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Information.Add(form);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Security settings submitted successfully" });
        }
    }
}