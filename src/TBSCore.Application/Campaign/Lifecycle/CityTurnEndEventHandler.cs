using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Common;
using TBSCore.Application.Repositories;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.Lifecycle;

public sealed class CityTurnEndEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<DomainEventNotification<CityTurnEndEvent>>
{
    public async Task Handle(DomainEventNotification<CityTurnEndEvent> notification, CancellationToken ct)
    {
        var faction = await unitOfWork.FactionRepository.GetAsync(
            notification.DomainEvent.CampaignId,
            notification.DomainEvent.Faction,
            ct
        );
        Guard.Against.NotFound(notification.DomainEvent.Faction, faction);

        faction.EarnGold(notification.DomainEvent.BuildingsIncome + notification.DomainEvent.TaxesIncome);
    }
}