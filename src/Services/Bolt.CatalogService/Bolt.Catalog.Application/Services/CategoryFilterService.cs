using Bolt.Catalog.Application.Common;
using Bolt.Catalog.Application.DTOs;
using Bolt.Catalog.Application.Interfaces;
using Bolt.Catalog.Domain.Entites;

namespace Bolt.Catalog.Application.Services
{
    public class CategoryFilterService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryFilterService(
            ICategoryRepository categoryRepository,
            IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public async Task<CategoryFilterResponseDto> GetFiltersForCategoryAsync(Guid categoryId)
        {
            var category = await _categoryRepository.GetByIdWithSpecificationsAndSubCategoriesAsync(categoryId);

            if (category is null)
            {
                throw new ApiException(
                    "Category not found",
                    statusCode: 404,
                    errorCode: "CATEGORY_NOT_FOUND");
            }

            // Resolve which category Ids' products we're actually filtering on:
            // - has children -> union of all subcategory Ids (parent itself
            //   no longer holds direct products once it has been split)
            // - no children -> just itself (whether it's top-level or a
            //   subcategory doesn't matter; what matters is "no children")
            var effectiveCategoryIds = await _categoryRepository.GetEffectiveCategoryIdsAsync(categoryId);

            var hasChildren = category.SubCategories.Any();

            // Resolve the filterable CategorySpecification rows.
            List<CategorySpecification> filterableSpecs;

            if (hasChildren)
            {
                // Union of each subcategory's own filterable specs (no single
                // "parent" to inherit from in the other direction here -
                // the parent IS the thing being viewed).
                filterableSpecs = await GetUnionOfSubCategorySpecificationsAsync(category);
            }
            else
            {
                // Childless category (top-level or subcategory): its own
                // specs, falling back to parent's specs for anything it
                // doesn't define itself.
                filterableSpecs = await GetMergedCategorySpecificationsAsync(category);
            }

            filterableSpecs = filterableSpecs
                .Where(cs => cs.IsFilterable)
                .OrderBy(cs => cs.DisplayOrder)
                .ToList();

            var specValuesBySpecId = await _productRepository.GetDistinctSpecValuesByCategoryAsync(effectiveCategoryIds);

            var specificationFilters = filterableSpecs
                .Where(cs => specValuesBySpecId.ContainsKey(cs.SpecificationId))
                .Select(cs => new SpecificationFilterDto
                {
                    SpecificationId = cs.SpecificationId,
                    SpecificationName = cs.Specification.Name,
                    DisplayOrder = cs.DisplayOrder,
                    Values = specValuesBySpecId[cs.SpecificationId]
                        .OrderBy(v => v)
                        .ToList()
                })
                .ToList();

            var brands = await _productRepository.GetDistinctBrandsByCategoryAsync(effectiveCategoryIds);
            var (minPrice, maxPrice) = await _productRepository.GetPriceRangeByCategoryAsync(effectiveCategoryIds);

            return new CategoryFilterResponseDto
            {
                // Only populated for top-level categories - a subcategory page
                // has nothing deeper to link to in a 2-level tree.
                SubCategories = category.IsTopLevel
                    ? category.SubCategories.Select(sc => sc.ToSummaryDto()).ToList()
                    : new List<CategorySummaryDto>(),

                Brands = brands
                    .Select(b => new BrandFilterOptionDto { BrandId = b.BrandId, BrandName = b.BrandName })
                    .OrderBy(b => b.BrandName)
                    .ToList(),
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Specifications = specificationFilters
            };
        }

        /// <summary>
        /// Leaf/subcategory case: own CategorySpecification rows, falling back
        /// to the parent's rows for any SpecificationId the subcategory doesn't
        /// define itself. Subcategory's own row always wins on conflict.
        /// </summary>
        private async Task<List<CategorySpecification>> GetMergedCategorySpecificationsAsync(Category category)
        {
            var ownSpecs = category.CategorySpecifications.ToList();

            if (category.ParentCategoryId is null)
                return ownSpecs;

            var parent = await _categoryRepository.GetParentWithSpecificationsAsync(category.Id);

            if (parent is null)
                return ownSpecs;

            var merged = new Dictionary<Guid, CategorySpecification>();

            foreach (var parentSpec in parent.CategorySpecifications)
                merged[parentSpec.SpecificationId] = parentSpec;

            foreach (var ownSpec in ownSpecs)
                merged[ownSpec.SpecificationId] = ownSpec;

            return merged.Values.ToList();
        }

        /// <summary>
        /// Top-level case: union of all subcategories' own filterable specs.
        /// If two subcategories both define a row for the same SpecificationId
        /// (e.g. both have "Color"), the one with the lower DisplayOrder wins -
        /// an arbitrary but deterministic tiebreak, since there's no single
        /// "authoritative" subcategory to defer to here.
        /// </summary>
        private async Task<List<CategorySpecification>> GetUnionOfSubCategorySpecificationsAsync(Category parentCategory)
        {
            var merged = new Dictionary<Guid, CategorySpecification>();

            foreach (var subCategory in parentCategory.SubCategories)
            {
                var subCategoryWithSpecs = await _categoryRepository
                    .GetByIdWithSpecificationsAndSubCategoriesAsync(subCategory.Id);

                if (subCategoryWithSpecs is null)
                    continue;

                foreach (var spec in subCategoryWithSpecs.CategorySpecifications)
                {
                    if (!merged.TryGetValue(spec.SpecificationId, out var existing) ||
                        spec.DisplayOrder < existing.DisplayOrder)
                    {
                        merged[spec.SpecificationId] = spec;
                    }
                }
            }

            return merged.Values.ToList();
        }
    }
}
