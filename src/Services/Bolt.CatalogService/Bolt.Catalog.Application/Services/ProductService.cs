using Bolt.Catalog.Application.Common;
using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Interfaces;

namespace Bolt.Catalog.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ProductListingResponseDto> GetProductListingAsync(ProductFilterRequestDto filters)
        {
            // 1. Resolve slug → category (throws 404 if not found)
            var category = await _categoryRepository.GetBySlugAsync(filters.CategorySlug);

            if (category is null)
                throw new ApiException(
                    "Category not found",
                    statusCode: 404,
                    errorCode: "CATEGORY_NOT_FOUND");

            // 2. Expand to effective category IDs:
            //    - parent with children → all subcategory IDs
            //    - childless category → just its own ID
            var effectiveCategoryIds = await _categoryRepository
                .GetEffectiveCategoryIdsAsync(category.Id);

            // 3. Guard: no effective categories means something went wrong
            //    (e.g. a parent with all soft-deleted subcategories)
            if (!effectiveCategoryIds.Any())
                return new ProductListingResponseDto
                {
                    Page = filters.Page,
                    PageSize = filters.PageSize
                };

            // 4. Clamp page/pageSize to safe values
            filters.Page = Math.Max(1, filters.Page);
            filters.PageSize = Math.Clamp(filters.PageSize, 1, 50);

            // 5. Run the filtered, paginated query
            var (products, totalCount) = await _productRepository
                .GetFilteredProductsAsync(effectiveCategoryIds, filters);

            // 6. Map to response DTOs
            var productDtos = products.Select(p => new ProductSummaryDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                BrandName = p.Brand?.Name,
                CategoryName = p.Category?.Name,
                CategorySlug = p.Category?.Slug
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)filters.PageSize);

            return new ProductListingResponseDto
            {
                Products = productDtos,
                TotalCount = totalCount,
                Page = filters.Page,
                PageSize = filters.PageSize,
                TotalPages = totalPages
            };
        }
    }
}
