using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Domain.Entites
{
    public class Brand
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public List<Product> Products { get; private set; } = new();

        public Brand(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }
    }
}
