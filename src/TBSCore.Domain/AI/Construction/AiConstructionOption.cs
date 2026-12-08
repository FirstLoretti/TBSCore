using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Domain.AI.Construction;

public readonly record struct AiConstructionOption(
    CityId CityId,
    BuildingType BuildingType,
    int Cost,
    int Utility
);