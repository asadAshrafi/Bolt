using Bolt.Catalog.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bolt.Catalog.Infrastructure.Persistence
{
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Brand> Brands => Set<Brand>();

        public DbSet<Specification> Specifications => Set<Specification>();

        public DbSet<CategorySpecification> CategorySpecifications => Set<CategorySpecification>();

        public DbSet<ProductSpecification> ProductSpecifications => Set<ProductSpecification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategorySpecification>(entity =>
            {
                entity.Property(e => e.IsFilterable).IsRequired();
                entity.Property(e => e.DisplayOrder).IsRequired();

                entity.HasIndex(e => e.CategoryId).HasDatabaseName("IX_CategorySpecifications_CategoryId");
                entity.HasIndex(e => new { e.CategoryId, e.SpecificationId }).IsUnique()
                      .HasDatabaseName("IX_CategorySpecifications_CategoryId_SpecificationId");
            });

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
        }
    }
}