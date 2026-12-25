// Controllers/GlobalVariableController.cs
using Microsoft.AspNetCore.Mvc;



namespace FrontEndObjectAGI.Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class eHumanDirectoryController : ControllerBase
    {
        private readonly ApplicationDbContext_eHumanDirectory _context;

        public eHumanDirectoryController(ApplicationDbContext_eHumanDirectory context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitForm([FromBody] FormData form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            _context.Add(form);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Form submitted successfully" });
        }
    

	}
}