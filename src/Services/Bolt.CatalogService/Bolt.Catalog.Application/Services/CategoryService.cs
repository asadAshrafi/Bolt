using Bolt.Catalog.Application.Common;
using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Interfaces;

namespace Bolt.Catalog.Application.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryTreeResponseDto> GetCategoryTreeAsync()
        {
            var categories = await _categoryRepository.GetCategoryTreeAsync();
            return new CategoryTreeResponseDto
            {
                Categories = categories.Select(c => c.ToTreeDto()).ToList()
            };
        }       

        public async Task<CategoryDetailDto> GetCategoryBySlugAsync(string slug)
        {
            var category = await _categoryRepository.GetBySlugAsync(slug);

            if (category is null)
            {
                throw new ApiException(
                    "Category not found",
                    statusCode: 404,
                    errorCode: "CATEGORY_NOT_FOUND");
            }

            return category.ToDetailDto();
        }
    }
}
