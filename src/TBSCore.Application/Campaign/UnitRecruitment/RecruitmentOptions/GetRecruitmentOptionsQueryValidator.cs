using FluentValidation;

namespace TBSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;

public sealed class GetRecruitmentOptionsQueryValidator : AbstractValidator<GetRecruitmentOptionsQuery>
{
    public GetRecruitmentOptionsQueryValidator()
    {
        RuleFor(q => q.CityId).NotEmpty();
    }
}