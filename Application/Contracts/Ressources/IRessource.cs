using Application.DTOs.Request.Ressources;
using Application.DTOs.Response.Pagination;
using Application.DTOs.Response.Ressource;


namespace Application.Contracts.Ressources
{
    public interface IRessource
    {
        Task<RessourceResponseDTO?> CreateResourceAsync(int userId, RessourceCreateRequest request);
        Task<PagedResponse<RessourceResponseDTO>> GetAllResourcesPublicAsync(RessourceFilterParameters filter);
        Task<RessourceResponseDTO?> GetResourceByIdAsync(int id);
        Task<bool> DeleteResourceAsync(int resourceId, int userId);
    }
}
