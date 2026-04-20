using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Interfaces;
using Bolt.Catalog.Application.Validators;
using Bolt.Catalog.Domain.Entites;
using FluentValidation;

namespace Bolt.Catalog.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(
            IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> CreateAsync(CreateProductDto request)
        {
            request.ValidateAndThrow(new CreateProductValidator());
            var product = new Product(
                request.Name,
                request.Description,
                request.Price.Value,
                request.CategoryId,
                request.BrandId
            );

            await _repository.AddAsync(product);

            return product.Id;
        }
    }
}
