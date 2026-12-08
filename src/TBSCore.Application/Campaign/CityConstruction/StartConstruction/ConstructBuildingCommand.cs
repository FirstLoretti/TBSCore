using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.CityConstruction.StartConstruction;

public sealed record ConstructBuildingCommand(
    CityId CityId,
    BuildingType BuildingType
) : IRequest<Result<BuildingId>>;