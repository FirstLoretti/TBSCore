using MediatR;

using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Campaign.Diplomacy.GetInboxOffers;

public sealed record GetInboxOffersQuery(
    CampaignId CampaignId,
    FactionType FactionType
) : IRequest<IReadOnlyList<DiplomacyOfferDto>>;