using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Application.DTOs
{
    /// <summary>
    /// Minimal category representation used for nav menu entries
    /// (both top-level and subcategory rows).
    /// </summary>
    public class CategorySummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
    }
}
