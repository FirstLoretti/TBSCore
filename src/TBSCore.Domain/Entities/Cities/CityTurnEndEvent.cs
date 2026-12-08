using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Domain.Entities.Cities;

public sealed record CityTurnEndEvent(
    CampaignId CampaignId,
    FactionType Faction,
    int BuildingsIncome,
    int TaxesIncome
) : IDomainEvent;