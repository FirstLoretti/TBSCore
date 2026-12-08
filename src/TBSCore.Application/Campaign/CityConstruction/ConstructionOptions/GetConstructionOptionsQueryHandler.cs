using System.Collections.Immutable;

using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Configurations.Cities;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.CityConstruction.ConstructionOptions;

public sealed class GetConstructionOptionsQueryHandler(
    ICityRepository repository,
    BuildingCatalog catalog
) : IRequestHandler<GetConstructionOptionsQuery, ImmutableArray<ProductionOption<BuildingType>>>
{
    public async Task<ImmutableArray<ProductionOption<BuildingType>>> Handle(
        GetConstructionOptionsQuery request,
        CancellationToken ct
    )
    {
        var city = await repository.GetAsync(request.CityId, ct, isTracking: false);
        Guard.Against.NotFound(request.CityId, city);

        return city.GetConstructableBuildings(catalog.AllTemplates);
    }
}