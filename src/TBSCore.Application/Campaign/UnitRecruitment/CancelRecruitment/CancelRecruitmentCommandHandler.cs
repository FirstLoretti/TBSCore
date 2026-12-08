using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Common;

namespace TBSCore.Application.Campaign.UnitRecruitment.CancelRecruitment;

public sealed class CancelRecruitmentCommandHandler(
    IUnitOfWork unitOfWork
) : IRequestHandler<CancelRecruitmentCommand, Result>
{
    public async Task<Result> Handle(CancelRecruitmentCommand request, CancellationToken ct)
    {
        var army = await unitOfWork.ArmyRepository.GetAsync(request.ArmyId, ct);
        Guard.Against.NotFound(request.ArmyId, army);

        var result = army.CancelRecruitment(request.UnitId);
        if (result.IsFailure) return result;

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}