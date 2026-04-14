using Application.Contracts.Catalogo;
using Application.Contracts.Ressources;
using Application.DTOs.Response.Trees;
using AutoMapper;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Catalogo
{
    public class CatalogoService(IUnitOfWork _unitOfWork, IMapper _mapper) : ICatalogo
    {
        public async Task<IEnumerable<CategoryTreeDTO>> GetCatalogTreeAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllWithIncludesAsync(
                c => c.Subcategories,
                c => c.Subcategories.Select(s => s.Subjects) 
            );

            return _mapper.Map<IEnumerable<CategoryTreeDTO>>(categories);
        }
    }
}
