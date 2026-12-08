using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Factions;

namespace TBSCore.Infrastructure.Persistence.Configurations;

public sealed class FactionConfiguration : IEntityTypeConfiguration<Faction>
{
    public void Configure(EntityTypeBuilder<Faction> builder)
    {
        builder.Property(f => f.CampaignId).HasConversion(
            id => id.Value,
            value => new CampaignId(value)
        );

        builder.Property(f => f.Type).HasConversion<string>();

        builder.HasKey(f => new { f.CampaignId, f.Type });
    }
}