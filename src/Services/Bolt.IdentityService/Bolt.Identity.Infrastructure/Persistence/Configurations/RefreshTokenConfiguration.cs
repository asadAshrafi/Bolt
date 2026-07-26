using Bolt.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bolt.Identity.Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TokenHash)
                .IsRequired()
                .HasMaxLength(512);

            // Looked up on every refresh request — needs an index
            builder.HasIndex(t => t.TokenHash);

            // Looked up on every login (session cap check) — needs an index
            builder.HasIndex(t => t.UserId);

            builder.Property(t => t.DeviceInfo)
                .HasMaxLength(512);

            builder.Property(t => t.IpAddress)
                .HasMaxLength(45); // covers IPv6

            builder.Ignore(t => t.IsActive); // computed property, not a column
        }
    }
}
