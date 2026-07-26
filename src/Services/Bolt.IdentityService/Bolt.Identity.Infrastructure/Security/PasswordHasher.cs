using Bolt.Identity.Application.Security;
using Microsoft.AspNetCore.Identity;

namespace Bolt.Identity.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<object> _hasher = new();

        public string Hash(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool Verify(string hashedPassword, string providedPassword, out bool needsRehash)
        {
            var result = _hasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);

            needsRehash = result == PasswordVerificationResult.SuccessRehashNeeded;
            return result != PasswordVerificationResult.Failed;
        }
    }
}
