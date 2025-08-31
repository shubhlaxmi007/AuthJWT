using System.ComponentModel.DataAnnotations;
namespace AuthJWT.Security.DTO
{
    public class AddUserDTO
    {
        // [Required]
        // public string FirstName { get; set; } = string.Empty;
        // [Required]
        // public string LastName { get; set; } = string.Empty;
        // [Required]
        // public string Gender { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}