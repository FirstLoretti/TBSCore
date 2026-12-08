using System.Numerics;

using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Domain.Configurations.Cities;

public sealed record CityPreset(
    CityType Type,
    string DisplayName,
    Vector2 Coordinates,
    IReadOnlyCollection<BuildingType> InitialBuildings
);