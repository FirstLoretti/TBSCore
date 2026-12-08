using TBSCore.Domain.AI.Personality;
using TBSCore.Domain.Entities.Diplomacy;
using TBSCore.Domain.Entities.Factions;

namespace TBSCore.Domain.AI.Diplomacy;

public sealed record AiDiplomacyContext(
    FactionContext FactionContext,
    AiPersonality AiPersonality,
    IReadOnlyCollection<FactionContext> AnotherFactions,
    IReadOnlyCollection<DiplomacyRelation> FactionRelations,
    IReadOnlyCollection<DiplomacyOffer> IncomingOffers
)
{
    public DiplomacyRelation GetRelation(FactionType faction) =>
        FactionRelations.First(r => r.FactionA == faction || r.FactionB == faction);

    public FactionContext GetOpponent(FactionType opponent) =>
        AnotherFactions.First(f => f.FactionType == opponent);
}