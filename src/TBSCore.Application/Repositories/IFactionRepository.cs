using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Factions;

namespace TBSCore.Application.Repositories;

public interface IFactionRepository
{
    void AddRange(IEnumerable<Faction> factions);

    Task<Faction?> GetAsync(CampaignId campaignId, FactionType faction, CancellationToken ct, bool isTracking = true);
    Task<IReadOnlyList<Faction>> GetAsync(CampaignId campaignId, CancellationToken ct, bool isTracking = true);
}