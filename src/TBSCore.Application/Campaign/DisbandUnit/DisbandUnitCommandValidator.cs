using FluentValidation;

namespace TBSCore.Application.Campaign.DisbandUnit;

public sealed class DisbandUnitCommandValidator : AbstractValidator<DisbandUnitCommand>
{
    public DisbandUnitCommandValidator()
    {
        RuleFor(u => u.UnitId.Value).NotEmpty();
        RuleFor(u => u.ArmyId.Value).NotEmpty();
    }
}