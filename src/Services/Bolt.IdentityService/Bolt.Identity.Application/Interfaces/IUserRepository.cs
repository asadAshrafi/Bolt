using Bolt.Identity.Domain.Entities;

namespace Bolt.Identity.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string normalizedEmail);
        Task<User?> GetByIdAsync(Guid userId);
        Task AddAsync(User user);
    }
}
