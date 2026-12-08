using MediatR;

using TBSCore.Domain;
using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Diplomacy;

namespace TBSCore.Application.Campaign.Diplomacy.TradeProposal;

public sealed record SendTradeOfferCommand(
    CampaignId CampaignId,
    FactionType Initiator,
    FactionType Target
) : IRequest<Result<DiplomacyOfferId>>;