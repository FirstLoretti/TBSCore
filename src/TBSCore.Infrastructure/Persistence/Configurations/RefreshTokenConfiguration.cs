using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TBSCore.Application;
using TBSCore.Application.Authentication;
using TBSCore.Domain.Entities.Users;

namespace TBSCore.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.Property(f => f.Id).HasConversion(
            id => id.Value,
            value => new RefreshTokenId(value)
        );

        builder.Property(f => f.UserId).HasConversion(
            id => id.Value,
            value => new UserId(value)
        );

        builder.HasIndex(t => t.Token).IsUnique();
        builder.HasIndex(t => t.UserId);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}