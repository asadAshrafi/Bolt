using Bolt.Catalog.API.Common;
using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bolt.Catalog.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// GET /api/products
        ///   ?categorySlug=gaming-laptops
        ///   &brandIds=<guid>&brandIds=<guid>
        ///   &minPrice=50000&maxPrice=300000
        ///   &spec_<specId>=16GB&spec_<specId>=32GB
        ///   &sortBy=price_asc|price_desc|newest
        ///   &page=1&pageSize=12
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<ProductListingResponseDto>>> GetProducts(
            [FromQuery] string categorySlug,
            [FromQuery] List<Guid> brandIds,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string sortBy = "newest",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            // Parse dynamic spec_<guid>=value params from the raw query string
            // since ASP.NET Core model binding can't handle dynamic param names.
            var specFilters = new Dictionary<Guid, List<string>>();

            foreach (var (key, values) in Request.Query)
            {
                if (!key.StartsWith("spec_", StringComparison.OrdinalIgnoreCase))
                    continue;

                var specIdStr = key["spec_".Length..]; // everything after "spec_"

                if (!Guid.TryParse(specIdStr, out var specId))
                    continue; // silently skip malformed spec keys

                specFilters[specId] = values.ToList();
            }

            var filters = new ProductFilterRequestDto
            {
                CategorySlug = categorySlug,
                BrandIds = brandIds ?? new List<Guid>(),
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SpecFilters = specFilters,
                SortBy = sortBy ?? "newest",
                Page = page,
                PageSize = pageSize
            };

            var result = await _productService.GetProductListingAsync(filters);
            return Ok(ApiResponse<ProductListingResponseDto>.SuccessResponse(
                result,
                $"{result.TotalCount} products found"));
        }
    }
}
