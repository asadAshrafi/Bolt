using Bolt.Catalog.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bolt.Catalog.Infrastructure.Persistence
{
    public class CategorySpecificationConfiguration : IEntityTypeConfiguration<CategorySpecification>
    {
        public void Configure(EntityTypeBuilder<CategorySpecification> builder)
        {
            builder.HasKey(cs => cs.Id);

            builder.HasOne(cs => cs.Category)
                .WithMany(c => c.CategorySpecifications)
                .HasForeignKey(cs => cs.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // avoid cascade-path conflict

            builder.HasOne(cs => cs.Specification)
                .WithMany(s => s.CategorySpecifications)
                .HasForeignKey(cs => cs.SpecificationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
