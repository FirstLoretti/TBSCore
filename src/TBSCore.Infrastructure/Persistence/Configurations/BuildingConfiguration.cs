using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Infrastructure.Persistence.Configurations;

public sealed class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.Property(b => b.CampaignId).HasConversion(
            id => id.Value,
            dbValue => new CampaignId(dbValue)
        );

        builder.Property(b => b.Id).HasConversion(
            id => id.Value,
            dbValue => new BuildingId(dbValue)
        );

        builder.Property(b => b.CityId).HasConversion(
            id => id.Value,
            dbValue => new CityId(dbValue)
        );

        builder.HasIndex(b => b.CityId);
    }
}