using Bolt.Catalog.Application.Common;
using Bolt.Catalog.Application.Interfaces;
using Bolt.Catalog.Domain.Entites;
using Bolt.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bolt.Catalog.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly CatalogDbContext _context;

        public CategoryRepository(CatalogDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetCategoryTreeAsync()
        {
            // Only fetch top-level categories; SubCategories collection is
            // eager-loaded so the menu can render the full 2-level tree
            // in a single query.
            return await _context.Categories
                .Where(c => c.ParentCategoryId == null)
                .Include(c => c.SubCategories)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category> GetBySlugAsync(string slug)
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .FirstOrDefaultAsync(c => c.Slug == slug);
        }

        public async Task<Category> GetByIdWithSpecificationsAndSubCategoriesAsync(Guid categoryId)
        {
            return await _context.Categories
                .Include(c => c.CategorySpecifications)
                    .ThenInclude(cs => cs.Specification)
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<Category> GetParentWithSpecificationsAsync(Guid categoryId)
        {
            var category = await _context.Categories
                .Include(c => c.ParentCategory)
                    .ThenInclude(p => p.CategorySpecifications)
                        .ThenInclude(cs => cs.Specification)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

            return category?.ParentCategory;
        }

        public async Task<List<Guid>> GetEffectiveCategoryIdsAsync(Guid categoryId)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (category is null)
                return new List<Guid>();

            // A category's products are determined by whether it currently
            // HAS CHILDREN - not by whether it's top-level. A childless
            // top-level category (e.g. "Webcams" before being split into
            // subcategories) can hold direct products. A parent that has
            // been split into subcategories defers to them instead.
            if (category.SubCategories.Any())
                return category.SubCategories.Select(sc => sc.Id).ToList();

            // No children: this category holds its own direct products.
            return new List<Guid> { category.Id };
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
