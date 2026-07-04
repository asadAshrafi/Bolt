namespace Bolt.Catalog.Application.DTOs
{
    public class ProductSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string CategorySlug { get; set; }
    }
}
