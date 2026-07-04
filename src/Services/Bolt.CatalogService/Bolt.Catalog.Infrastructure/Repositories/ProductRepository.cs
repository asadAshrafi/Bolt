using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Interfaces;
using Bolt.Catalog.Domain.Entites;
using Bolt.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Bolt.Catalog.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogDbContext _context;

        public ProductRepository(CatalogDbContext context)
        {
            _context = context;
        }

        public async Task<List<(Guid BrandId, string BrandName)>> GetDistinctBrandsByCategoryAsync(List<Guid> categoryIds)
        {
            var brands = await _context.Products
                .Where(p => categoryIds.Contains(p.CategoryId))
                .Select(p => new { p.BrandId, p.Brand.Name })
                .Distinct()
                .ToListAsync();

            return brands.Select(b => (b.BrandId, b.Name)).ToList();
        }

        public async Task<(decimal MinPrice, decimal MaxPrice)> GetPriceRangeByCategoryAsync(List<Guid> categoryIds)
        {
            var hasProducts = await _context.Products
                .AnyAsync(p => categoryIds.Contains(p.CategoryId));

            if (!hasProducts)
                return (0, 0);

            var min = await _context.Products
                .Where(p => categoryIds.Contains(p.CategoryId))
                .MinAsync(p => p.Price);

            var max = await _context.Products
                .Where(p => categoryIds.Contains(p.CategoryId))
                .MaxAsync(p => p.Price);

            return (min, max);
        }

        public async Task<Dictionary<Guid, List<string>>> GetDistinctSpecValuesByCategoryAsync(List<Guid> categoryIds)
        {
            var specValues = await _context.Products
                .Where(p => categoryIds.Contains(p.CategoryId))
                .SelectMany(p => p.Specifications)
                .Select(ps => new { ps.SpecificationId, ps.Value })
                .Distinct()
                .ToListAsync();

            return specValues
                .GroupBy(sv => sv.SpecificationId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Value).ToList()
                );
        }

        public async Task<(List<Product> Products, int TotalCount)> GetFilteredProductsAsync(
            List<Guid> categoryIds,
            ProductFilterRequestDto filters)
        {
            // Start with the base query — global IsDeleted filter applies automatically.
            var query = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => categoryIds.Contains(p.CategoryId))
                .AsQueryable();

            // --- Brand filter ---
            // OR logic: product must belong to ANY of the selected brands.
            if (filters.BrandIds.Any())
                query = query.Where(p => filters.BrandIds.Contains(p.BrandId));

            // --- Price range filter ---
            if (filters.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filters.MinPrice.Value);

            if (filters.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filters.MaxPrice.Value);

            // --- Spec filters ---
            // Logic: AND across different specs, OR within the same spec.
            // Example: (RAM = 16GB OR 32GB) AND (Color = Black)
            // i.e. a product must satisfy ALL selected spec groups, but within
            // each group any one of the selected values is sufficient.
            if (filters.SpecFilters.Any())
            {
                foreach (var (specId, selectedValues) in filters.SpecFilters)
                {
                    // For each spec group, keep only products that have at least
                    // one ProductSpecification matching this SpecificationId
                    // with a value in the selectedValues list.
                    query = query.Where(p =>
                        p.Specifications.Any(ps =>
                            ps.SpecificationId == specId &&
                            selectedValues.Contains(ps.Value)));
                }
            }

            // --- Total count (before pagination, after filtering) ---
            // Needed for Angular PaginationComponent to calculate TotalPages.
            var totalCount = await query.CountAsync();

            // --- Sorting ---
            query = filters.SortBy switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderByDescending(p => p.CreatedAt) // newest first
            };

            // --- Pagination ---
            var skip = (filters.Page - 1) * filters.PageSize;
            var products = await query
                .Skip(skip)
                .Take(filters.PageSize)
                .ToListAsync();

            return (products, totalCount);
        }
    }
}
