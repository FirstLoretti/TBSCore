using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Repositories;

public interface ICityRepository
{
    void Add(City city);
    void AddRange(IEnumerable<City> cities);

    Task<City?> GetAsync(CityId id, CancellationToken ct, bool isTracking = true);
    Task<IReadOnlyList<City>> GetAsync(
        CampaignId campaignId,
        FactionType faction,
        CancellationToken ct,
        bool isTracking = true
    );
    Task<IReadOnlyList<City>> GetAsync(CampaignId campaignId, CancellationToken ct, bool isTracking = true);
}