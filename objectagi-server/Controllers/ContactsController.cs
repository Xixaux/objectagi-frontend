// Controllers/GlobalVariableController.cs
using Microsoft.AspNetCore.Mvc;



namespace FrontEndObjectAGI.Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CreateNewController : ControllerBase
    {
        private readonly ApplicationDbContext_CreateAI _context;

        public CreateNewController(ApplicationDbContext_CreateAI context)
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