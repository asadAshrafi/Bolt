using Bolt.Catalog.Domain.Entites;

namespace Bolt.Catalog.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product product);

        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(Guid id);
    }
}
