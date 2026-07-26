using Bolt.Identity.Domain.Entities;

namespace Bolt.Identity.Application.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
        Task<List<RefreshToken>> GetActiveTokensForUserAsync(Guid userId);
        Task<List<RefreshToken>> GetStaleTokensForUserAsync(Guid userId, DateTime createdBeforeCutoff);
        Task AddAsync(RefreshToken token);
        void RemoveRange(IEnumerable<RefreshToken> tokens);
    }
}
