using MediatR;

using TBSCore.Domain;
using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Diplomacy;

namespace TBSCore.Application.Campaign.Diplomacy.PeaceNegotiation;

public sealed record SendPeaceOfferCommand(
    CampaignId CampaignId,
    FactionType Initiator,
    FactionType Target
) : IRequest<Result<DiplomacyOfferId>>;