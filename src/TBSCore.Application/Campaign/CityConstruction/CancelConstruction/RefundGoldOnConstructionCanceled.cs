using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Common;
using TBSCore.Application.Repositories;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.CityConstruction.CancelConstruction;

public sealed class RefundGoldOnConstructionCanceled(
    IUnitOfWork unitOfWork
) : INotificationHandler<DomainEventNotification<ConstructionCanceledEvent>>
{
    public async Task Handle(
        DomainEventNotification<ConstructionCanceledEvent> notification,
        CancellationToken ct
    )
    {
        var (campaignId, factionType, cost) = notification.DomainEvent;

        var faction = await unitOfWork.FactionRepository.GetAsync(campaignId, factionType, ct);
        Guard.Against.NotFound(factionType, faction);

        faction.RefundGold(cost);
    }
}