using System.Numerics;

using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Common;
using TBSCore.Domain.Configurations.Armies;
using TBSCore.Domain.Entities.Armies;

namespace TBSCore.Application.Campaign.ArmyMovement;

public sealed class MoveArmyCommandHandler(
    IUnitOfWork unitOfWork,
    MovementConfiguration movementConfig
) : IRequestHandler<MoveArmyCommand, Result>
{
    public async Task<Result> Handle(MoveArmyCommand request, CancellationToken ct)
    {
        var army = await unitOfWork.ArmyRepository.GetAsync(request.Id, ct);
        Guard.Against.NotFound(request.Id, army);

        var destination = new Vector2(request.X, request.Y);
        var movementCost = ArmyMovementCalculator.CalculateCost(
            army.Coordinates,
            destination,
            movementConfig.BaseUnitDistanceCost
        );

        var result = army.MoveTo(destination, movementCost);
        if (result.IsFailure) return result;

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}