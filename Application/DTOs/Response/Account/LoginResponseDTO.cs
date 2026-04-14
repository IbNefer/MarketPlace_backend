using Application.DTOs.Response.Users;

namespace Application.DTOs.Response.Account
{
    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = "Login successful";
        public UserResponseDTO User { get; set; } = null!;
    }
}
