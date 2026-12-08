using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Diplomacy;

namespace TBSCore.Application.Campaign.Diplomacy.OfferResponses;

public sealed record AcceptOfferCommand(DiplomacyOfferId OfferId) : IRequest<Result>;