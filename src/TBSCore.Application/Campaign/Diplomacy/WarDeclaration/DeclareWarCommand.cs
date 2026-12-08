using MediatR;

using TBSCore.Domain;
using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Campaign.Diplomacy.WarDeclaration;

public sealed record DeclareWarCommand(
    CampaignId CampaignId,
    FactionType Initiator,
    FactionType Target
) : IRequest<Result>;