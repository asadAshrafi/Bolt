using Bolt.Catalog.Domain.Entites;

namespace Bolt.Catalog.Application.DTOs
{
    public static class CategoryMappingExtensions
    {
        public static CategorySummaryDto ToSummaryDto(this Category category)
        {
            return new CategorySummaryDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug
            };
        }

        public static CategoryTreeDto ToTreeDto(this Category category)
        {
            return new CategoryTreeDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                SubCategories = category.SubCategories
                    .Select(sc => sc.ToSummaryDto())
                    .ToList()
            };
        }

        public static CategoryDetailDto ToDetailDto(this Category category)
        {
            return new CategoryDetailDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                IsTopLevel = category.IsTopLevel,
                ParentName = category.ParentCategory?.Name,
                ParentSlug = category.ParentCategory?.Slug
            };
        }
    }
}
