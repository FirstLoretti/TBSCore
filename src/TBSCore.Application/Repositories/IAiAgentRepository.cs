using TBSCore.Domain;
using TBSCore.Domain.AI;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Repositories;

public interface IAiAgentRepository
{
    void AddRange(IEnumerable<AiFactionAgent> aiAgents);

    Task<AiFactionAgent?> GetAsync(
        CampaignId campaignId,
        FactionType factionType,
        CancellationToken ct,
        bool isTracking = true
    );
    Task<IReadOnlyList<AiFactionAgent>> GetAsync(CampaignId campaignId, CancellationToken ct, bool isTracking = true);
}