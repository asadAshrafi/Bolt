using Bolt.Catalog.API.Common;
using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bolt.Catalog.API.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _categoryService;
        private readonly CategoryFilterService _categoryFilterService;

        public CategoriesController(
            CategoryService categoryService,
            CategoryFilterService categoryFilterService)
        {
            _categoryService = categoryService;
            _categoryFilterService = categoryFilterService;
        }

        /// <summary>
        /// GET /api/categories/tree
        /// Returns the full 2-level category tree for the nav menu.
        /// </summary>
        [HttpGet("tree")]
        public async Task<ActionResult<ApiResponse<List<CategoryTreeDto>>>> GetTree()
        {
            var tree = await _categoryService.GetCategoryTreeAsync();
            return Ok(ApiResponse<CategoryTreeResponseDto>.SuccessResponse(tree, "Category tree retrieved successfully"));
        }

        /// <summary>
        /// GET /api/categories/{slug}
        /// Resolves a category by slug, including parent info for breadcrumbs.
        /// Throws ApiException (404) if not found - handled by global middleware.
        /// </summary>
        [HttpGet("{slug}")]
        public async Task<ActionResult<ApiResponse<CategoryDetailDto>>> GetBySlug(string slug)
        {
            var category = await _categoryService.GetCategoryBySlugAsync(slug);
            return Ok(ApiResponse<CategoryDetailDto>.SuccessResponse(category, "Category retrieved successfully"));
        }

        /// <summary>
        /// GET /api/categories/{slug}/filters
        /// Returns the merged filter sidebar payload (Brand, Price, and
        /// inherited+overridden specification filters) for a category page.
        /// </summary>
        [HttpGet("{slug}/filters")]
        public async Task<ActionResult<ApiResponse<CategoryFilterResponseDto>>> GetFilters(string slug)
        {
            var category = await _categoryService.GetCategoryBySlugAsync(slug);
            var filters = await _categoryFilterService.GetFiltersForCategoryAsync(category.Id);
            return Ok(ApiResponse<CategoryFilterResponseDto>.SuccessResponse(filters, "Filters retrieved successfully"));
        }
    }
}
