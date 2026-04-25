using Application.Contracts.Catalogo;
using Application.Contracts.Ressources;
using Application.DTOs.Response.Trees;
using AutoMapper;
using Domain.Interfaces;
using Infrastructure.Data;

namespace Application.Services.Catalogo

{
    public class CatalogoService(IUnitOfWork _unitOfWork, IMapper _mapper) : ICatalogo
    {
        public async Task<IEnumerable<CategoryTreeDTO>> GetCatalogTreeAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllWithIncludesAsync(
                "Subcategories.Subjects"
            );

            return _mapper.Map<IEnumerable<CategoryTreeDTO>>(categories);
        }
    }
}
