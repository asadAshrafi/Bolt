using Bolt.Identity.Domain.Entities;

namespace Bolt.Identity.Application.Security
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        DateTime GetAccessTokenExpiry();

        /// Returns the raw token (sent to client) — caller is responsible
        /// for hashing it before persisting.
        string GenerateRawRefreshToken();

        string HashToken(string rawToken);
    }
}
