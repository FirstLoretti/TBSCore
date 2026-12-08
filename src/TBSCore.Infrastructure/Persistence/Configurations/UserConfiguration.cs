using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TBSCore.Application;
using TBSCore.Domain.Entities.Users;

namespace TBSCore.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Id).HasConversion(
            id => id.Value,
            dbValue => new UserId(dbValue)
        );

        builder.HasIndex(u => u.Name).IsUnique();
    }
}