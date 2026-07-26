using Bolt.Identity.Domain.Common;

namespace Bolt.Identity.Domain.Entities
{
    public class ExternalLogin : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string Provider { get; set; } = string.Empty;       // "Google", "Facebook"
        public string ProviderUserId { get; set; } = string.Empty; // stable subject ID from provider
    }
}
