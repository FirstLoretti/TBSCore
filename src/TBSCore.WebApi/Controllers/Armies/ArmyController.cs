using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TBSCore.Application.Campaign.ArmyCreation;
using TBSCore.Application.Campaign.ArmyMovement;
using TBSCore.Application.Campaign.DisbandUnit;
using TBSCore.Application.Campaign.UnitRecruitment.CancelRecruitment;
using TBSCore.Application.Campaign.UnitRecruitment.StartRecruitment;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Cities;
using TBSCore.WebApi.Common;

namespace TBSCore.WebApi.Controllers.Armies;

[Authorize]
[ApiController]
[Route("api/army")]
public sealed class ArmyController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateArmy(CreateArmyRequest request, CancellationToken ct)
    {
        var command = new CreateArmyCommand(new CityId(request.CityId), request.GeneralType);
        var armyId = await mediator.Send(command, ct);

        return Ok(armyId.Value);
    }

    [HttpPost("{armyId:guid}/units")]
    public async Task<IActionResult> RecruitUnit(Guid armyId, RecruitUnitRequest request, CancellationToken ct)
    {
        var command = new RecruitUnitCommand(new ArmyId(armyId), new CityId(request.CityId), request.UnitType);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPatch("{armyId:guid}/position")]
    public async Task<IActionResult> Move(Guid armyId, MoveArmyRequest request, CancellationToken ct)
    {
        var command = new MoveArmyCommand(new ArmyId(armyId), request.X, request.Y);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpDelete("{armyId:guid}/units/{unitId:guid}")]
    public async Task<IActionResult> DisbandUnit(Guid armyId, Guid unitId, CancellationToken ct)
    {
        var command = new DisbandUnitCommand(new ArmyId(armyId), new UnitId(unitId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpDelete("{armyId:guid}/units/{unitId:guid}/recruitment")]
    public async Task<IActionResult> CancelRecruitment(Guid armyId, Guid unitId, CancellationToken ct)
    {
        var command = new CancelRecruitmentCommand(new ArmyId(armyId), new UnitId(unitId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }
}