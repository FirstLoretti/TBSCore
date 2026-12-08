using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TBSCore.Application.Campaign.Diplomacy.GetInboxOffers;
using TBSCore.Application.Campaign.Diplomacy.OfferResponses;
using TBSCore.Application.Campaign.Diplomacy.PeaceNegotiation;
using TBSCore.Application.Campaign.Diplomacy.TradeProposal;
using TBSCore.Application.Campaign.Diplomacy.WarDeclaration;
using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Diplomacy;
using TBSCore.WebApi.Common;

namespace TBSCore.WebApi.Controllers.Diplomacy;

[Authorize]
[ApiController]
[Route("api/diplomacy")]
public sealed class DiplomacyController(IMediator mediator) : ControllerBase
{
    [HttpGet("{campaignId:guid}/inbox")]
    public async Task<IActionResult> GetInboxOffers(Guid campaignId, [FromQuery] FactionType faction, CancellationToken ct)
    {
        var command = new GetInboxOffersQuery(new CampaignId(campaignId), faction);
        var offers = await mediator.Send(command, ct);

        return Ok(offers);
    }

    [HttpPatch("offers/{offerId:guid}/accept")]
    public async Task<IActionResult> AcceptOffer(Guid offerId, CancellationToken ct)
    {
        var command = new AcceptOfferCommand(new DiplomacyOfferId(offerId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPatch("offers/{offerId:guid}/reject")]
    public async Task<IActionResult> RejectOffer(Guid offerId, CancellationToken ct)
    {
        var command = new RejectOfferCommand(new DiplomacyOfferId(offerId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPost("{campaignId:guid}/offers/peace")]
    public async Task<IActionResult> SendPeaceOffer(Guid campaignId, SendOfferRequest request, CancellationToken ct)
    {
        var command = new SendPeaceOfferCommand(new CampaignId(campaignId), request.Initiator, request.Target);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPost("{campaignId:guid}/offers/trade")]
    public async Task<IActionResult> SendTradeOffer(Guid campaignId, SendOfferRequest request, CancellationToken ct)
    {
        var command = new SendTradeOfferCommand(new CampaignId(campaignId), request.Initiator, request.Target);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPatch("{campaignId:guid}/war")]
    public async Task<IActionResult> DeclareWar(Guid campaignId, SendOfferRequest request, CancellationToken ct)
    {
        var command = new DeclareWarCommand(new CampaignId(campaignId), request.Initiator, request.Target);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }
}