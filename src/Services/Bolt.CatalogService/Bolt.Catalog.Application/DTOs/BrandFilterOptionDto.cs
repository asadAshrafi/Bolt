namespace Bolt.Catalog.Application.DTOs
{
    /// <summary>
    /// Represents one brand checkbox option within the brand filter group.
    /// </summary>
    public class BrandFilterOptionDto
    {
        public Guid BrandId { get; set; }
        public string BrandName { get; set; }
    }
}
