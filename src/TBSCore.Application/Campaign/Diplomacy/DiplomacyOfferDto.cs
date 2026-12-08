using TBSCore.Domain;
using TBSCore.Domain.Entities.Diplomacy;

namespace TBSCore.Application.Campaign.Diplomacy;

public readonly record struct DiplomacyOfferDto(DiplomacyOfferId OfferId, FactionType Initiator, OfferType OfferType);