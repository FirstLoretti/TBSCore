using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TBSCore.Application.Campaign.CityConstruction.CancelConstruction;
using TBSCore.Application.Campaign.CityConstruction.ConstructionOptions;
using TBSCore.Application.Campaign.CityConstruction.StartConstruction;
using TBSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;
using TBSCore.Domain.Entities.Cities;
using TBSCore.WebApi.Common;

namespace TBSCore.WebApi.Controllers.Cities;

[Authorize]
[ApiController]
[Route("api/city")]
public sealed class CityController(IMediator mediator) : ControllerBase
{
    [HttpPost("{cityId:guid}/buildings")]
    public async Task<IActionResult> ConstructBuilding(Guid cityId, ConstructBuildingRequest request, CancellationToken ct)
    {
        var command = new ConstructBuildingCommand(new CityId(cityId), request.BuildingType);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpGet("{cityId:guid}/construction-options")]
    public async Task<IActionResult> GetConstructionOptions(Guid cityId, CancellationToken ct)
    {
        var query = new GetConstructionOptionsQuery(new CityId(cityId));
        var options = await mediator.Send(query, ct);

        return Ok(options);
    }

    [HttpGet("{cityId:guid}/recruitment-options")]
    public async Task<IActionResult> GetRecruitmentOptions(Guid cityId, CancellationToken ct)
    {
        var query = new GetRecruitmentOptionsQuery(new CityId(cityId));
        var options = await mediator.Send(query, ct);

        return Ok(options);
    }

    [HttpDelete("{cityId:guid}/buildings/{buildingId:guid}/construction")]
    public async Task<IActionResult> CancelConstruction(Guid cityId, Guid buildingId, CancellationToken ct)
    {
        var command = new CancelConstructBuildingCommand(new BuildingId(buildingId), new CityId(cityId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }
}