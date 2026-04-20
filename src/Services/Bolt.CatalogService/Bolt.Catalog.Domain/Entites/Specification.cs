using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Domain.Entites
{
    public class Specification
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public Specification(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }
    }
}
