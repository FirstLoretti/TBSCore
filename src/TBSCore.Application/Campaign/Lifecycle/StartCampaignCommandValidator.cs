using FluentValidation;

namespace TBSCore.Application.Campaign.Lifecycle;

public sealed class StartCampaignCommandValidator : AbstractValidator<StartCampaignCommand>
{
    public StartCampaignCommandValidator()
    {
        RuleFor(c => c.PlayersFactions).NotEmpty();
        RuleForEach(c => c.PlayersFactions).IsInEnum();
    }
}