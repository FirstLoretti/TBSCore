using TBSCore.Domain;

namespace TBSCore.WebApi.Controllers.Diplomacy;

public sealed record SendOfferRequest(FactionType Initiator, FactionType Target);