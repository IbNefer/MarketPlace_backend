using Application.Contracts.Category;
using Application.DTOs.Request.Categories;
using Application.DTOs.Response.Category;
using AutoMapper;
using Domain.Interfaces;


namespace Application.Services.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryResponse>>(categories);
        }

        public async Task<CategoryDetailResponse?> GetCategoryByIdAsync(int id)
        {
            var categories = await _unitOfWork.Categories.GetCategoriesWithSubcategoriesAsync();
            var selected = categories.FirstOrDefault(c => c.Id == id);

            if (selected == null) return null;

            return _mapper.Map<CategoryDetailResponse>(selected);
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CategoryCreateRequest request)
        {
            var category = _mapper.Map<Domain.Entity.Category>(request);

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveAsync();

            return _mapper.Map<CategoryResponse>(category);
        }

        public async Task<bool> UpdateCategoryAsync(CategoryUpdateRequest request)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);

            if (category == null) return false;

            _mapper.Map(request, category);

            _unitOfWork.Categories.Update(category);
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null) return false;

            await _unitOfWork.Categories.DeleteAsync(category.Id);

            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}