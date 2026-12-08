using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Diplomacy;

namespace TBSCore.Application.Repositories;

public interface IDiplomacyRelationRepository
{
    void Add(DiplomacyRelation relation);
    void AddRange(IEnumerable<DiplomacyRelation> relations);

    Task<DiplomacyRelation?> GetAsync(
        CampaignId campaignId,
        FactionType faction1,
        FactionType faction2,
        CancellationToken ct,
        bool isTracking = true
    );

    Task<IReadOnlyList<DiplomacyRelation>> GetAsync(
        CampaignId campaignId,
        FactionType faction,
        CancellationToken ct,
        bool isTracking = true
    );

    Task<IReadOnlyList<DiplomacyRelation>> GetAsync(
        CampaignId campaignId,
        CancellationToken ct,
        bool isTracking = true
    );
}