using System.Collections.Immutable;

using MediatR;

using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.CityConstruction.ConstructionOptions;

public sealed record GetConstructionOptionsQuery(
    CityId CityId
) : IRequest<ImmutableArray<ProductionOption<BuildingType>>>;