using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Domain.Entities;
using Bolt.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bolt.Identity.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext _db;

        public UserRepository(IdentityDbContext db)
        {
            _db = db;
        }

        public async Task<User?> GetByEmailAsync(string email)
            => await _db.Users.FirstOrDefaultAsync(x => x.Email == email);

        public async Task<bool> ExistsAsync(string email)
            => await _db.Users.AnyAsync(x => x.Email == email);

        public async Task AddAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
    }
}
