using Bolt.Catalog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Application.Interfaces
{
    public interface ICategoryRepository
    {
        /// <summary>
        /// Fetches all top-level categories, each with their SubCategories loaded.
        /// Used for building the dynamic nav menu. Soft-deleted rows are excluded
        /// automatically via the global query filter.
        /// </summary>
        Task<List<Category>> GetCategoryTreeAsync();

        /// <summary>
        /// Fetches a single category by its slug, including ParentCategory
        /// (for breadcrumb resolution). Returns null if not found.
        /// </summary>
        Task<Category> GetBySlugAsync(string slug);

        /// <summary>
        /// Fetches a category by Id including its own CategorySpecifications
        /// (with Specification navigation loaded) AND its SubCategories
        /// (needed to detect top-level vs leaf, and to list subcategory links).
        /// Returns null if not found.
        /// </summary>
        Task<Category> GetByIdWithSpecificationsAndSubCategoriesAsync(Guid categoryId);

        /// <summary>
        /// Fetches the parent category (if any) of the given category,
        /// including its CategorySpecifications (with Specification navigation loaded).
        /// Returns null if the category has no parent (i.e. it's top-level).
        /// </summary>
        Task<Category> GetParentWithSpecificationsAsync(Guid categoryId);

        /// <summary>
        /// Resolves the "effective" set of category Ids whose products should
        /// be shown for the given category:
        /// - If the category is top-level, returns all of its (non-deleted)
        ///   subcategory Ids (since products are leaf-only, the parent itself
        ///   never has direct products).
        /// - If the category is a subcategory (leaf), returns just its own Id.
        /// Used by both the filters endpoint and the product listing endpoint
        /// so the "parent shows all children's products" rule lives in one place.
        /// </summary>
        Task<List<Guid>> GetEffectiveCategoryIdsAsync(Guid categoryId);

        Task AddAsync(Category category);
        void Update(Category category);
        Task SaveChangesAsync();
    }
}
