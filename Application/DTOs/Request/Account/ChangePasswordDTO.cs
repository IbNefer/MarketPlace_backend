using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Account
{
    public class ChangePasswordDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string OldPassword { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
