namespace Bolt.Catalog.Application.DTOs
{
    public class ProductFilterRequestDto
    {
        public string CategorySlug { get; set; }

        // Multi-select brand filter — ?brandIds=<guid>&brandIds=<guid>
        public List<Guid> BrandIds { get; set; } = new();

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Dynamic spec filters parsed from ?spec_<specId>=value1&spec_<specId>=value2
        // Key = SpecificationId, Value = list of selected values (OR within a spec,
        // AND across specs — e.g. RAM=16GB OR 32GB, AND Color=Black)
        public Dictionary<Guid, List<string>> SpecFilters { get; set; } = new();

        // price_asc | price_desc | newest
        public string SortBy { get; set; } = "newest";

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}
