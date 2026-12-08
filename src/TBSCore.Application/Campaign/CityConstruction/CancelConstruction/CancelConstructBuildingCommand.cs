using MediatR;

using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.CityConstruction.CancelConstruction;

public sealed record CancelConstructBuildingCommand(
    BuildingId BuildingId,
    CityId CityId
) : IRequest<Result>;