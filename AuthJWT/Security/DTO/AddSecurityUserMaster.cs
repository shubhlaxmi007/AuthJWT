using System.ComponentModel.DataAnnotations;
namespace AuthJWT.DTO.Security
{
    public class AddSecurityUserMaster
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}