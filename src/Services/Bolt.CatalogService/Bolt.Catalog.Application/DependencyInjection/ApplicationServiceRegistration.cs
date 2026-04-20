using Bolt.Catalog.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bolt.Catalog.Application.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ProductService>();
            //Fluent Validation
            //services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

            return services;
        }
    }
}
