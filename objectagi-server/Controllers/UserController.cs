// Filename: Controllers/UserController.cs
using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.Data;
using FrontEndObjectAGI.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext_U _context;
        private readonly ILogger<UserController> _logger;

        public UserController(ApplicationDbContext_U context, ILogger<UserController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var users = await _context.Users.ToListAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user with ID: {Id}", id);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userDto)
        {
            HomeData_API newHomeData_API = new HomeData_API();
            newHomeData_API.H_API();

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(new { errors });
            }

            try
            {
                var newUser = new User
                {
                    Name = userDto.Name,
                    Age = userDto.Age
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new user with ID: {Id}, Name: {Name}", newUser.Id, newUser.Name);

                return CreatedAtAction(nameof(Get), new { id = newUser.Id }, new
                {
                    HomeData_API.giant,
                    newUser.Id,
                    newUser.Name,
                    newUser.Age
                });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while creating user with Name: {Name}", userDto.Name);
                return StatusCode(500, new { error = "Database error occurred while creating user" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user with Name: {Name}", userDto.Name);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        // New endpoint to fetch HomeData_API.giant
        [HttpGet("giant")]
        public IActionResult GetGiant()
        {
            try
            {
                HomeData_API newHomeData_API = new HomeData_API();
                newHomeData_API.H_API();
                return Ok(new { giant = HomeData_API.giant });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving giant value");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }
}