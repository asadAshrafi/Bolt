namespace Bolt.Catalog.Application.DTOs
{
    /// <summary>
    /// Full filter sidebar payload for a single category page.
    /// Combines the two universal filters (Brand, Price) with the
    /// category's dynamic EAV specification filters (inherited + overridden).
    /// </summary>
    public class CategoryFilterResponseDto
    {
        /// <summary>
        /// Populated only when the resolved category is top-level (has subcategories).
        /// Empty when viewing a subcategory directly, since there's nothing
        /// deeper to navigate to in a 2-level tree.
        /// </summary>
        public List<CategorySummaryDto> SubCategories { get; set; } = new();

        public List<BrandFilterOptionDto> Brands { get; set; } = new();

        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }

        public List<SpecificationFilterDto> Specifications { get; set; } = new();
    }
}
