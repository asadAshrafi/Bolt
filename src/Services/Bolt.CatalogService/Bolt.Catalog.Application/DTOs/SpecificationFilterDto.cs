namespace Bolt.Catalog.Application.DTOs
{
    /// <summary>
    /// Represents one filterable specification (e.g. "RAM") and the distinct
    /// values available for it within the current category's products,
    /// rendered as a checkbox group on the frontend.
    /// </summary>
    public class SpecificationFilterDto
    {
        public Guid SpecificationId { get; set; }
        public string SpecificationName { get; set; }
        public int DisplayOrder { get; set; }
        public List<string> Values { get; set; } = new();
    }
}
