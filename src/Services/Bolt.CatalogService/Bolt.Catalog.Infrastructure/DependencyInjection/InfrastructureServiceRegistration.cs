using Bolt.Catalog.Application.Interfaces;
using Bolt.Catalog.Application.Services;
using Bolt.Catalog.Application.Validators;
using Bolt.Catalog.Infrastructure.Persistence;
using Bolt.Catalog.Infrastructure.Repositories;
using FluentValidation; 
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bolt.Catalog.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<CatalogDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("CatalogDb")));
            //Fluent Validation
            services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();


            //Service
            services.AddScoped<ProductService>();
            services.AddScoped<CategoryService>();
            services.AddScoped<CategoryFilterService>();    
            return services;
        }
    }
}
