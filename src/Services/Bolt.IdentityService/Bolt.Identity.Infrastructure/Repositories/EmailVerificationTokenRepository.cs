using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Domain.Entities;
using Bolt.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bolt.Identity.Infrastructure.Repositories
{
    public class EmailVerificationTokenRepository : IEmailVerificationTokenRepository
    {
        private readonly IdentityDbContext _dbContext;

        public EmailVerificationTokenRepository(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash) =>
            _dbContext.EmailVerificationTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        public async Task AddAsync(EmailVerificationToken token) =>
            await _dbContext.EmailVerificationTokens.AddAsync(token);
    }
}
