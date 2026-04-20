using Bolt.Catalog.API.Common;
using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bolt.Catalog.API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(
            ProductService productService)
        {
            _productService = productService;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetProducts()
        //{
        //    var products = await _getHandler.Handle();

        //    var response = ApiResponse<object>.SuccessResponse(
        //        products,
        //        "Products fetched successfully"
        //    );

        //    return Ok(response);
        //}

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto request)
        {
            var id = await _productService.CreateAsync(request);

            var response = ApiResponse<Guid>.SuccessResponse(
                id,
                "Product created successfully"
            );

            return Ok(response);
        }
    }
}
