using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Application.DTOs
{
    /// <summary>
    /// Top-level category with its subcategories nested inside.
    /// This is the shape the frontend nav menu consumes directly.
    /// </summary>
    public class CategoryTreeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public List<CategorySummaryDto> SubCategories { get; set; } = new();
    }
}
