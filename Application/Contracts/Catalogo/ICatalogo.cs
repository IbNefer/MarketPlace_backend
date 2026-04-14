using Application.DTOs.Response.Trees;

namespace Application.Contracts.Catalogo
{
    public interface ICatalogo
    {
        Task<IEnumerable<CategoryTreeDTO>> GetCatalogTreeAsync();
    }
}
