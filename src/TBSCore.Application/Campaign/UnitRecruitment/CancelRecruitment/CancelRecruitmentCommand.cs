using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Armies;

namespace TBSCore.Application.Campaign.UnitRecruitment.CancelRecruitment;

public sealed record CancelRecruitmentCommand(ArmyId ArmyId, UnitId UnitId) : IRequest<Result>;