using Application.DTOs.Request.Account;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Users;


namespace Application.Contracts.Auth
{
    public interface IAuth
    {
        Task<UserResponseDTO?> RegisterAsync(CreateUserDTO request);
        Task<string?> LoginAsync(LoginRequestDTO request);
        Task<bool> VerifyEmailAsync(string email);
        Task<bool> ChangePasswordAsync(int userIdFromToken, ChangePasswordDTO request);
        Task<bool> BecomeContributorAsync(int userId);
    }
}
