using System.Collections.Immutable;

using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Configurations.Armies;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;

public sealed class GetRecruitmentOptionsQueryHandler(
    ICityRepository repository,
    UnitCatalog catalog
) : IRequestHandler<GetRecruitmentOptionsQuery, ImmutableArray<ProductionOption<UnitType>>>
{
    public async Task<ImmutableArray<ProductionOption<UnitType>>> Handle(
        GetRecruitmentOptionsQuery request,
        CancellationToken ct
    )
    {
        var city = await repository.GetAsync(request.CityId, ct, false);
        Guard.Against.NotFound(request.CityId, city);

        return city.GetRecruitableUnits(catalog.AllTemplates);
    }
}