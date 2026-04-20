using Bolt.Identity.Application.Services;

namespace Bolt.Identity.API.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<AuthService>();
            //Fluent Validation
            //services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

            return services;
        }
    }
}
