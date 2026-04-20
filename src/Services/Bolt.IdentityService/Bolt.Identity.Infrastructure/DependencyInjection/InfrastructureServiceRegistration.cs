using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Infrastructure.Persistence;
using Bolt.Identity.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Bolt.Identity.Application.Validators;
namespace Bolt.Identity.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<IdentityDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("IdentityDb")));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPasswordService, PasswordService>();
            services.AddScoped<IJwtService, JwtService>();

            //Fluent Validation
            services.AddValidatorsFromAssemblyContaining<RegisterUserValidator>();
            return services;
        }
    }
}
