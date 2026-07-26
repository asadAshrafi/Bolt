using Bolt.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bolt.Identity.Infrastructure.Persistence.Configurations
{
    public class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
    {
        public void Configure(EntityTypeBuilder<ExternalLogin> builder)
        {
            builder.ToTable("ExternalLogins");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Provider)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.ProviderUserId)
                .IsRequired()
                .HasMaxLength(256);

            // The actual lookup key for "find user by Google/Facebook ID" —
            // must be unique so one provider account can't link to multiple users
            builder.HasIndex(e => new { e.Provider, e.ProviderUserId })
                .IsUnique();
        }
    }
}
