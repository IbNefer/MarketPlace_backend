using Application.DTOs.Response.SystemStats;

namespace Application.Contracts.Stats
{
    public interface IPublicSystemService
    {
        Task<PublicSystemStatsDTO> GetPublicSystemStatsAsync();
    }
}
