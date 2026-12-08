using MediatR;

using TBSCore.Domain;
using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Campaign.Lifecycle;

public sealed record EndTurnCommand(CampaignId CampaignId, FactionType Faction) : IRequest<Result>;