using FluentValidation;

namespace TBSCore.Application.Campaign.Lifecycle;

public sealed class EndTurnCommandValidator : AbstractValidator<EndTurnCommand>
{
    public EndTurnCommandValidator()
    {
        RuleFor(c => c.Faction).IsInEnum();
    }
}