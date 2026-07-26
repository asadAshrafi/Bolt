using Bolt.Identity.Domain.Common;

namespace Bolt.Identity.Domain.Entities
{
    public class EmailVerificationToken : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }

        public bool IsValid => UsedAt == null && DateTime.UtcNow < ExpiresAt;
    }
}
