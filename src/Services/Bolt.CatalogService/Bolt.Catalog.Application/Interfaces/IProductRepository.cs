using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Domain.Entites;

namespace Bolt.Catalog.Application.Interfaces
{
    public interface IProductRepository
    {
        /// <summary>
        /// Returns the distinct (BrandId, BrandName) pairs for all non-deleted
        /// products across the given category Ids.
        /// </summary>
        Task<List<(Guid BrandId, string BrandName)>> GetDistinctBrandsByCategoryAsync(List<Guid> categoryIds);

        /// <summary>
        /// Returns the (min, max) price across all non-deleted products in the
        /// given category Ids. Returns (0, 0) if no products are found.
        /// </summary>
        Task<(decimal MinPrice, decimal MaxPrice)> GetPriceRangeByCategoryAsync(List<Guid> categoryIds);

        /// <summary>
        /// Returns distinct ProductSpecification values grouped by SpecificationId,
        /// for all non-deleted products across the given category Ids.
        /// </summary>
        Task<Dictionary<Guid, List<string>>> GetDistinctSpecValuesByCategoryAsync(List<Guid> categoryIds);

        /// <summary>
        /// Returns a paginated, filtered list of products across the given
        /// category Ids, applying brand/price/spec filters and sorting.
        /// Also returns the total unfiltered count for pagination metadata.
        /// </summary>
        Task<(List<Product> Products, int TotalCount)> GetFilteredProductsAsync(
            List<Guid> categoryIds,
            ProductFilterRequestDto filters);
    }
}
