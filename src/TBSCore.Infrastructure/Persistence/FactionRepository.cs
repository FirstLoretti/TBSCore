using Microsoft.EntityFrameworkCore;

using TBSCore.Application.Repositories;
using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Factions;
using TBSCore.Infrastructure.Common;

namespace TBSCore.Infrastructure.Persistence;

public sealed class FactionRepository(AppDbContext context) : IFactionRepository
{
    public void AddRange(IEnumerable<Faction> factions) => context.Factions.AddRange(factions);

    public async Task<Faction?> GetAsync(
        CampaignId campaignId,
        FactionType type,
        CancellationToken ct,
        bool isTracking = true
    ) => await context.Factions
            .WithTracking(isTracking)
            .FirstOrDefaultAsync(f => f.CampaignId == campaignId && f.Type == type, ct);

    public async Task<IReadOnlyList<Faction>> GetAsync(
        CampaignId campaignId,
        CancellationToken ct,
        bool isTracking = true
    ) => await context.Factions
            .WithTracking(isTracking)
            .Where(f => f.CampaignId == campaignId)
            .ToListAsync(ct);
}