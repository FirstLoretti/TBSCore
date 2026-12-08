using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Domain.Entities.Cities;

public sealed record ConstructionCanceledEvent(
    CampaignId CampaignId,
    FactionType Faction,
    int Cost
) : IDomainEvent;