using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Repositories;

public interface ICampaignRepository
{
    void Add(Domain.Entities.Campaigns.Campaign campaign);

    Task<Domain.Entities.Campaigns.Campaign?> GetAsync(CampaignId id, CancellationToken ct, bool isTracking = true);
}