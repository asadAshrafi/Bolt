using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Domain.Entities;
using Bolt.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bolt.Identity.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IdentityDbContext _dbContext;

        public RefreshTokenRepository(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash) =>
            _dbContext.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        public Task<List<RefreshToken>> GetActiveTokensForUserAsync(Guid userId) =>
            _dbContext.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > DateTime.UtcNow)
                .OrderBy(t => t.CreatedAt)
                .ToListAsync();

        public Task<List<RefreshToken>> GetStaleTokensForUserAsync(Guid userId, DateTime createdBeforeCutoff) =>
            _dbContext.RefreshTokens
                .Where(t => t.UserId == userId
                         && (t.RevokedAt != null || t.ExpiresAt < DateTime.UtcNow)
                         && t.CreatedAt < createdBeforeCutoff)
                .ToListAsync();

        public async Task AddAsync(RefreshToken token) =>
            await _dbContext.RefreshTokens.AddAsync(token);

        public void RemoveRange(IEnumerable<RefreshToken> tokens) =>
            _dbContext.RefreshTokens.RemoveRange(tokens);
    }
}
