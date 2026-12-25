// Controllers/GlobalVariableController.cs
using Microsoft.AspNetCore.Mvc;



namespace FrontEndObjectAGI.Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UserAPIController : ControllerBase
    {
        private readonly ApplicationDbContext_UserAPI _context;

        public UserAPIController(ApplicationDbContext_UserAPI context)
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