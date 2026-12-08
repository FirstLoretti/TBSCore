using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Armies;

namespace TBSCore.Application.Campaign.ArmyMovement;

public sealed record MoveArmyCommand(ArmyId Id, float X, float Y) : IRequest<Result>;