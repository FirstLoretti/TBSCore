using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Armies;

namespace TBSCore.Application.Campaign.DisbandUnit;

public sealed record DisbandUnitCommand(ArmyId ArmyId, UnitId UnitId) : IRequest<Result>;