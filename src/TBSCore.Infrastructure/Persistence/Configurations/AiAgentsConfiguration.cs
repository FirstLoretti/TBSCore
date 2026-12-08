using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TBSCore.Domain.AI;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Infrastructure.Persistence.Configurations;

public sealed class AiAgentsConfiguration : IEntityTypeConfiguration<AiFactionAgent>
{
    public void Configure(EntityTypeBuilder<AiFactionAgent> builder)
    {
        builder.HasKey(a => new { a.CampaignId, a.FactionType });

        builder.Property(a => a.CampaignId).HasConversion(
            campaignId => campaignId.Value,
            dbValue => new CampaignId(dbValue)
        );
    }
}