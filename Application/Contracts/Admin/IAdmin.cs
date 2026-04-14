using Application.DTOs.Request.Admin;
using Application.DTOs.Request.Ressources;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Contributors;
using Application.DTOs.Response.Pagination;
using Application.DTOs.Response.Ressource;
using Application.DTOs.Response.SystemStats;
using Application.DTOs.Response.Transaction;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;


namespace Application.Contracts.Admin
{
    public interface IAdminService
    {
        Task<UserResponseDTO?> ChangeRoleAsync(ChangeUserRoleDTO request);
        Task<UserResponseDTO?> DeactivateUserAsync(DesactivateUserDTO request);
        Task<bool> EliminateUserAsync(int userId);
        Task<PagedResponse<UserResponseDTO>> GetAllUsersAsync(PaginationParameter filter);
        Task<UserResponseDTO?> GetUserByIdAsync(int id);
        Task<IEnumerable<ContributorResponse>> GetAllContributorsAsync();
        Task<ContributorResponse?> GetContributorByIdAsync(int userId);
        Task<bool> ToggleResourceStatusAsync(int resourceId, int statusId);
        Task<IEnumerable<TransactionResponse>> GetPlatformTransactionsAsync();
        Task<SystemStatsDTO> GetSystemStatsAsync();
        Task<PagedResponse<RessourceResponseDTO>> GetAllResourcesForAdminAsync(RessourceFilterParameters filter);
        Task<WalletResponse> ProcessTransactionAsync(AdminWalletActionRequest request, string type);
    }
}
