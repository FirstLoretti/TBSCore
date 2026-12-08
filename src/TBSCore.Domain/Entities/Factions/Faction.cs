using TBSCore.Domain.Common;
using TBSCore.Domain.Configurations.Factions;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Errors;

namespace TBSCore.Domain.Entities.Factions;

public sealed class Faction : AggregateRoot
{
    public CampaignId CampaignId { get; }
    public FactionType Type { get; }

    public int Gold { get; private set; }

    public Faction(CampaignId campaignId, FactionTemplate template)
    {
        CampaignId = campaignId;
        Type = template.Type;
        Gold = template.Gold;
    }

    private Faction() { }

    public Result SpendGold(int amount)
    {
        if (Gold < amount) return GameErrors.NotEnoughGold;

        Gold -= amount;

        return Result.Success();
    }

    public void EarnGold(int amount) => Gold += amount;

    public void RefundGold(int amount) => Gold += amount;
}