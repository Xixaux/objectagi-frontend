using System.ComponentModel.DataAnnotations;

namespace FrontEndObjectAGI.Server.DTOs
{
    /// <summary>
    /// DTO for user registration (Sign Up).
    /// Fields match the data received from the React frontend (firstName, lastName, email, password).
    /// </summary>
    public class RegisterRequestDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
        
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for user login (Sign In).
    /// </summary>
    public class LoginRequestDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
