using TBSCore.Domain;

namespace TBSCore.WebApi.Controllers.Lifecycle;

public sealed record StartCampaignRequest(IReadOnlyCollection<FactionType> PlayersFactions);

public sealed record EndTurnRequest(FactionType Faction);