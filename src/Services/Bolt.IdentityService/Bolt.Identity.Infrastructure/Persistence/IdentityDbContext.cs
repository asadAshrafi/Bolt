using Bolt.Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bolt.Identity.Infrastructure.Persistence
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");

            var passwordHasher = new PasswordHasher<object>();

            var admin = new User(
                "admin@bolt.com",
                passwordHasher.HashPassword(null!, "Admin@123"),
                "Admin"
            );

            typeof(User)
                .GetProperty(nameof(User.Id))!
                .SetValue(admin, adminId);

            modelBuilder.Entity<User>().HasData(admin);
        }

    }
}
