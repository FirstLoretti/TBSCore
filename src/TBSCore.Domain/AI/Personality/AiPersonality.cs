using TBSCore.Domain.AI.Construction;
using TBSCore.Domain.AI.Diplomacy;
using TBSCore.Domain.AI.Recruitment;

namespace TBSCore.Domain.AI.Personality;

public sealed record AiPersonality(
    AiPersonalityType Type,
    AiBudgetWeights BudgetWeights,
    AiUnitWeights UnitWeights,
    AiBuildingWeights BuildingWeights,
    AiDiplomacyWeights DiplomacyWeights
);