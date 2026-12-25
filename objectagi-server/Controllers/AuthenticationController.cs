using FrontEndObjectAGI.Server.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ObjectAGI.Backend.Models;
using Resend;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    public class LoginRequestDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequestDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class ForgotPasswordRequestDTO
    {
        public string Email { get; set; }
    }

    public class ResetPasswordRequestDTO
    {
        public string Email { get; set; }
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Users> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IResend _resend;

        public AuthController(
            UserManager<Users> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            IResend resend)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _resend = resend;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized(new { message = "Login failed: Invalid credentials." });
            }

            var tokenString = await GenerateJwtToken(user);
            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                message = "Login successful.",
                userId = user.Id,
                email = user.Email,
                firstName = user.FirstName,
                lastName = user.LastName,
                role = roles,
                token = tokenString
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
        {
            if (!await _roleManager.RoleExistsAsync("user"))
            {
                var role = new IdentityRole("user");
                var roleResult = await _roleManager.CreateAsync(role);
                if (!roleResult.Succeeded)
                {
                    var roleErrors = roleResult.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { message = "Failed to create role", errors = roleErrors });
                }
            }

            var user = new Users
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "user");

                var tokenString = await GenerateJwtToken(user);
                var roles = await _userManager.GetRolesAsync(user);
                return Ok(new
                {
                    message = "Registration successful.",
                    userId = user.Id,
                    email = user.Email,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    role = roles,
                    token = tokenString
                });
            }

            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { message = "Registration failed", errors });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request?.Email))
            {
                return BadRequest(new { message = "Email is required." });
            }

            var user = await _userManager.FindByEmailAsync(request.Email);

            // Security best practice: Always return 200 OK even if the email doesn't exist
            // to prevent user enumeration attacks.
            if (user == null)
            {
                return Ok(new { message = "If an account exists with this email, you will receive password reset instructions shortly." });
            }

            // Generate an Identity password reset token built into ASP.NET Core
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Base64 encode the token safely for url query usage
            var encodedToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(token));
            var frontendUrl = _configuration["FrontendUrl"] ?? "http://localhost:3000";
            var resetLink = $"{frontendUrl}/reset-password?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(encodedToken)}";

            try
            {
                await _resend.EmailSendAsync(new EmailMessage()
                {
                    From = "onboarding@resend.dev",
                    To = user.Email,
                    Subject = "Reset Your Password",
                    HtmlBody = $"<p>You requested a password reset for your ObjectAGI workspace.</p><p><a href='{resetLink}'>Click here to reset your password</a></p><p>This link is valid for a limited time.</p>"
                });
            }
            catch (Exception ex)
            {
                // Log the email failure if needed, but still return OK to the client for safety
                Console.WriteLine($"Failed to send password reset email: {ex.Message}");
            }

            return Ok(new { message = "If an account exists with this email, you will receive password reset instructions shortly." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request?.Email) || string.IsNullOrWhiteSpace(request?.Token) || string.IsNullOrWhiteSpace(request?.NewPassword))
            {
                return BadRequest(new { message = "Invalid password reset parameters." });
            }

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                // Security: return generic error to prevent user enumeration
                return BadRequest(new { message = "Invalid password reset request." });
            }

            // Decode the token from Base64
            string decodedToken;
            try
            {
                var decodedBytes = Convert.FromBase64String(request.Token);
                decodedToken = Encoding.UTF8.GetString(decodedBytes);
            }
            catch
            {
                decodedToken = request.Token;
            }

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);
            if (result.Succeeded)
            {
                return Ok(new { message = "Password has been successfully reset. You can now sign in with your new password." });
            }

            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { message = "Password reset failed.", errors });
        }

        [HttpGet("AuthUser/email/{email}")]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound();
            }
            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                id = user.Id,
                email = user.Email,
                firstName = user.FirstName,
                lastName = user.LastName,
                role = roles,
                displayName = $"{user.FirstName} {user.LastName}".Trim(),
                photoURL = "",
                shortcuts = new List<string>(),
                settings = new Dictionary<string, object>(),
                loginRedirectUrl = "/dashboards/project"
            });
        }

        private async Task<string> GenerateJwtToken(Users user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("FirstName", user.FirstName ?? string.Empty),
                new Claim("LastName", user.LastName ?? string.Empty)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key (Jwt:Key) not set in configuration.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var durationString = _configuration["Jwt:DurationInMinutes"] ?? "60";
            double durationMinutes = double.TryParse(durationString, out double result) ? result : 60;

            var expiry = DateTime.UtcNow.AddMinutes(durationMinutes);
            var notBefore = DateTime.UtcNow;

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: notBefore,
                expires: expiry,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}