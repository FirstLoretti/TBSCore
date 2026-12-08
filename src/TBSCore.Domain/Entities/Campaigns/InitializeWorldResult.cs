using TBSCore.Domain.AI;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Cities;
using TBSCore.Domain.Entities.Diplomacy;
using TBSCore.Domain.Entities.Factions;

namespace TBSCore.Domain.Entities.Campaigns;

public readonly record struct InitializeWorldResult(
    Campaign Campaign,
    IReadOnlyList<Faction> Factions,
    IReadOnlyList<City> Cities,
    IReadOnlyList<Army> Armies,
    IReadOnlyList<DiplomacyRelation> DiplomacyRelations,
    IReadOnlyList<AiFactionAgent> AiAgents
);
