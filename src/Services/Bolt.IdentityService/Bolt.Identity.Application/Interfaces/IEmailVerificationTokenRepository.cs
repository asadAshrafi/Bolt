using Bolt.Identity.Domain.Entities;

namespace Bolt.Identity.Application.Interfaces
{
    public interface IEmailVerificationTokenRepository
    {
        Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash);
        Task AddAsync(EmailVerificationToken token);
    }
}
