using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Domain.Entites
{
    public class ProductSpecification
    {
        public Guid Id { get; private set; }

        public Guid ProductId { get; private set; }

        public Guid SpecificationId { get; private set; }

        public string Value { get; private set; }

        public ProductSpecification(Guid productId, Guid specificationId, string value)
        {
            Id = Guid.NewGuid();
            ProductId = productId;
            SpecificationId = specificationId;
            Value = value;
        }
    }
}