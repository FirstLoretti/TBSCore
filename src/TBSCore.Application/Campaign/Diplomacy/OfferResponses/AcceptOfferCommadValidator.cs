using FluentValidation;

namespace TBSCore.Application.Campaign.Diplomacy.OfferResponses;

public sealed class AcceptOfferCommandValidator : AbstractValidator<AcceptOfferCommand>
{
    public AcceptOfferCommandValidator()
    {
        RuleFor(c => c.OfferId).NotEmpty();
    }
}