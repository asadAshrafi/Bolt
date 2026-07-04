using System;
using System.Collections.Generic;

namespace Bolt.Catalog.Domain.Entites
{
    public class Category
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string Slug { get; private set; }

        public Guid? ParentCategoryId { get; private set; }
        public Category ParentCategory { get; set; }
        public List<Category> SubCategories { get; private set; } = new();

        public List<Product> Products { get; private set; } = new();
        public List<CategorySpecification> CategorySpecifications { get; private set; } = new();
        public bool IsDeleted { get; private set; } = false;

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Restore()
        {
            IsDeleted = false;
        }
        public Category(string name, string slug, Guid? parentCategoryId = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Slug = slug;
            ParentCategoryId = parentCategoryId;
        }

        public bool IsTopLevel => ParentCategoryId == null;

        public void Rename(string name, string slug)
        {
            Name = name;
            Slug = slug;
        }
    }
}