using System.Collections.Immutable;

using MediatR;

using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;

public sealed record GetRecruitmentOptionsQuery(
    CityId CityId
) : IRequest<ImmutableArray<ProductionOption<UnitType>>>;