using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Domain.Entities.Armies;

public sealed record GeneralDiedEvent(CampaignId CampaignId, UnitId GeneralId) : IDomainEvent;