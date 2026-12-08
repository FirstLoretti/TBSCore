using TBSCore.Domain.AI.Personality;
using TBSCore.Domain.Configurations.Armies;
using TBSCore.Domain.Configurations.Cities;

namespace TBSCore.Domain.Configurations.Factions;

public sealed record FactionTemplate(
    FactionType Type,
    string DisplayName,
    int Gold,
    IReadOnlyCollection<CityPreset> CityPresets,
    IReadOnlyCollection<ArmyPreset> ArmyPresets,
    AiPersonalityType AiPersonalityType
);