using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Domain.Entities;
using Bolt.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bolt.Identity.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext _dbContext;

        public UserRepository(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<User?> GetByEmailAsync(string normalizedEmail) =>
            _dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);

        public Task<User?> GetByIdAsync(Guid userId) =>
            _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);

        public async Task AddAsync(User user) =>
            await _dbContext.Users.AddAsync(user);
    }
}
