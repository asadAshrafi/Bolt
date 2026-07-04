using Bolt.Catalog.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Infrastructure.Persistence
{
    internal class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
    {
        public void Configure(EntityTypeBuilder<ProductSpecification> builder)
        {
            builder.HasKey(ps => ps.Id);

            builder.HasOne(ps => ps.Product)
                .WithMany(p => p.Specifications)
                .HasForeignKey(ps => ps.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ps => ps.Specification)
                .WithMany(s => s.ProductSpecifications)
                .HasForeignKey(ps => ps.SpecificationId)
                .OnDelete(DeleteBehavior.Restrict); // don't cascade-delete specs if a product is deleted
        }
    }
}
