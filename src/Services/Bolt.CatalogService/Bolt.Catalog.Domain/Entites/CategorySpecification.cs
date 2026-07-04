using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Domain.Entites
{
    public class CategorySpecification
    {
        public Guid Id { get; private set; }

        public Guid CategoryId { get; private set; }
        public Category Category { get; set; }

        public Guid SpecificationId { get; private set; }
        
        public Specification Specification { get; set; }

        public bool IsFilterable { get; private set; }

        public int DisplayOrder { get; private set; }

        public CategorySpecification(Guid categoryId, Guid specificationId, bool isFilterable = false, int displayOrder = 0)
        {
            Id = Guid.NewGuid();
            CategoryId = categoryId;
            SpecificationId = specificationId;
            IsFilterable = isFilterable;
            DisplayOrder = displayOrder;
        }
    }
}