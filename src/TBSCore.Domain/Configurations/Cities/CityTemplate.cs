using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Domain.Configurations.Cities;

public sealed record CityTemplate(
    CityType Type,
    string DisplayName,
    int StartingPopulation,
    int PopulationForUpgrade,
    IReadOnlyCollection<BuildingType> ConstructableBuildings
);