using System.Numerics;

using TBSCore.Domain.Entities.Armies;

namespace TBSCore.Domain.Configurations.Armies;

public sealed record ArmyPreset(
    FactionType Faction,
    UnitType General,
    IReadOnlyCollection<UnitType> Units,
    Vector2 Coordinates
);