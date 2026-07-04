namespace Bolt.Catalog.Application.DTOs
{
    public class ProductListingResponseDto
    {
        public List<ProductSummaryDto> Products { get; set; } = new();

        // Pagination metadata — consumed directly by Angular PaginationComponent
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }
}
