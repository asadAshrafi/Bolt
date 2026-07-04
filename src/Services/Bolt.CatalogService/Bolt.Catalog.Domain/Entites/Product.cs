using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Domain.Entites
{
    public class Product
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public decimal Price { get; private set; }

        public Guid CategoryId { get; private set; }
        public Category Category { get; set; }

        public Guid BrandId { get; private set; }
        public Brand Brand { get; set; }
        public bool IsDeleted { get; private set; } = false;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Restore()
        {
            IsDeleted = false;
        }
        public List<ProductSpecification> Specifications { get; private set; } = new();

        public Product(string name, string description, decimal price, Guid categoryId, Guid brandId)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            CategoryId = categoryId;
            BrandId = brandId;
        }
    }
}
