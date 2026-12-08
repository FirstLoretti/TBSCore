using TBSCore.Domain.AI.Personality;
using TBSCore.Domain.Configurations.Armies;
using TBSCore.Domain.Configurations.Armies.Combat;
using TBSCore.Domain.Configurations.Cities;
using TBSCore.Domain.Configurations.Diplomacy;
using TBSCore.Domain.Configurations.Factions;
using TBSCore.Domain.Configurations.World;

namespace TBSCore.Domain.Configurations;

public sealed class GameConfigurations
{
    public required IReadOnlyCollection<UnitTemplate> Units { get; init; }
    public required IReadOnlyCollection<FactionTemplate> Factions { get; init; }
    public required IReadOnlyCollection<BuildingTemplate> Buildings { get; init; }
    public required IReadOnlyCollection<CityTemplate> Cities { get; init; }
    public required IReadOnlyCollection<AiPersonality> AiPersonalities { get; init; }

    public required WorldConfiguration WorldConfiguration { get; init; }
    public required MovementConfiguration Movement { get; init; }
    public required DiplomacyConfiguration Diplomacy { get; init; }
    public required AutoBattleConfiguration AutoBattle { get; init; }
    public required UnitConfiguration UnitConfiguration { get; init; }
    public required CityConfiguration CityConfiguration { get; init; }
}