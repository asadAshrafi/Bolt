namespace Bolt.Catalog.Application.DTOs
{
    /// <summary>
    /// Full detail for a single resolved category (by slug),
    /// including parent info needed to render a breadcrumb.
    /// ParentName/ParentSlug are null when the category is top-level.
    /// </summary>
    public class CategoryDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool IsTopLevel { get; set; }

        public string? ParentName { get; set; }
        public string? ParentSlug { get; set; }
    }
}
