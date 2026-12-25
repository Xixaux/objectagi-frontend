// Controllers/GlobalVariableController.cs
using Microsoft.AspNetCore.Mvc;



namespace FrontEndObjectAGI.Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ConversationDetailsController : ControllerBase
    {
        private readonly ApplicationDbContext_ConversationDetails _context;

        public ConversationDetailsController(ApplicationDbContext_ConversationDetails context)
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