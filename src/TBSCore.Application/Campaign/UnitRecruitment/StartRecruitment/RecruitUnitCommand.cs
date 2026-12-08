using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.UnitRecruitment.StartRecruitment;

public sealed record RecruitUnitCommand(
    ArmyId ArmyId,
    CityId CityId,
    UnitType UnitType
) : IRequest<Result<UnitId>>;
