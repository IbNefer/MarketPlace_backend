using Application.DTOs.Request.Users;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;

namespace Application.Contracts.Account
{
    public interface IAccount
    {
        Task<UserResponseDTO?> GetProfileAsync(int userId);
        Task<bool> UpdateProfileAsync(int userId, UpdateUserDTO request);
        Task<WalletResponse?> GetWalletDetailsAsync(int userId);
        Task<bool> UpdateAvatarUrlAsync(int userId, string avatarUrl);
    }
}
