using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Account
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage = "Email or Name of the user required.")]
        public string EmailName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password required.")]
        public string Password { get; set; } = string.Empty;
    }
}
