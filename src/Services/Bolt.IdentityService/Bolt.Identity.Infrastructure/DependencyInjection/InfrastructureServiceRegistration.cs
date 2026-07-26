using Bolt.Identity.Application.Email;
using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Application.Security;
using Bolt.Identity.Application.Services;
using Bolt.Identity.Infrastructure.Email;
using Bolt.Identity.Infrastructure.Persistence;
using Bolt.Identity.Infrastructure.Repositories;
using Bolt.Identity.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Bolt.Identity.Application.Validators;
using FluentValidation;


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
            //Fluent Validation
            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IEmailVerificationTokenRepository, EmailVerificationTokenRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<AuthService>();


            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IEmailSender, ConsoleEmailSender>();

            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
