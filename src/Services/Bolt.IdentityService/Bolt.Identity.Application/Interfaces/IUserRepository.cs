using Bolt.Identity.Domain.Entities;

namespace Bolt.Identity.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> ExistsAsync(string email);
        Task AddAsync(User user);
    }
}
